using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;

namespace KhabarBari
{
    public class Row : Dictionary<string,string>
    {
        public Row() : base(StringComparer.OrdinalIgnoreCase) {}
        public int Num(string key) { return string.IsNullOrEmpty(this[key]) ? 0 : int.Parse(this[key]); }
    }

    // All values are bound parameters. Database files belong to the signed-in Windows user.
    public sealed class Database : IDisposable
    {
        IntPtr db;
        SqlConnection server;
        SqlTransaction tx;
        public readonly string PathInfo;
        public Database(string file, string connection)
        {
            if (!string.IsNullOrWhiteSpace(connection))
            {
                server = new SqlConnection(connection);
                server.Open();
                PathInfo = "SQL Server / " + server.Database;
            }
            else
            {
                PathInfo = file;
                Directory.CreateDirectory(Path.GetDirectoryName(file));
                Check(sqlite3_open16(file,out db));
                sqlite3_busy_timeout(db,5000);
                Query("PRAGMA foreign_keys=ON");
            }
        }
        public bool Empty()
        {
            string sql = server == null ? "SELECT name FROM sqlite_master WHERE type='table' AND name='AppState'" :
                "SELECT name FROM sys.tables WHERE name='AppState'";
            return Query(sql).Count==0;
        }
        public void UpgradeAdmin()
        {
            // Older Khabar Bari databases keep all records and identities.
            bool sqlite=server==null;
            Func<string,string,bool> has=(table,column)=>sqlite
                ? Query("PRAGMA table_info("+table+")").Exists(x=>x["name"]==column)
                : Query("SELECT name FROM sys.columns WHERE object_id=OBJECT_ID(@p0) AND name=@p1",table,column).Count>0;
            if (!has("Restaurants","Area"))
            {
                Atomic(delegate {
                    Query("ALTER TABLE Restaurants ADD Area nvarchar(60) NOT NULL DEFAULT 'Dhaka'");
                    string[] demos = {"Bun & Bite","Kacchi House","Slice Society","Noodle Lab","Green Bowl","Sweet Spot"};
                    string[] areas = {"Dhanmondi","Old Dhaka","Gulshan","Mirpur","Banani","Uttara"};
                    for (int i=0; i<demos.Length; i++)
                        Query("UPDATE Restaurants SET Area=@p0 WHERE Name=@p1 AND RestaurantID=@p2",areas[i],demos[i],i+1);
                });
            }
            if(has("Accounts","Disabled") && has("Accounts","LoginVersion") && has("Orders","Archived")) return;
            Atomic(delegate {
                if(!has("Accounts","Disabled"))Query("ALTER TABLE Accounts ADD Disabled int NOT NULL DEFAULT 0");
                if(!has("Accounts","LoginVersion"))Query("ALTER TABLE Accounts ADD LoginVersion int NOT NULL DEFAULT 0");
                if(!has("Orders","Archived"))Query("ALTER TABLE Orders ADD Archived int NOT NULL DEFAULT 0");
            });
        }
        public void Schema()
        {
            string name = server == null ? "SQLite.sql" : "SQLServer.sql";
            string script=File.ReadAllText(Path.Combine(AppDomain.CurrentDomain.BaseDirectory,name));
            foreach(string statement in script.Split(';'))
                if(statement.Trim().Length>0) Query(statement);
        }
        public void Atomic(Action work)
        {
            if(server==null) Query("BEGIN IMMEDIATE");
            else tx=server.BeginTransaction(System.Data.IsolationLevel.Serializable);
            try
            {
                work();
                Query("UPDATE AppState SET Revision=Revision+1 WHERE StateID=1");
                if(server==null) Query("COMMIT"); else tx.Commit();
            }
            catch
            {
                if(server==null) Query("ROLLBACK"); else tx.Rollback();
                throw;
            }
            finally { if(tx!=null) { tx.Dispose(); tx=null; } }
        }
        public int Insert(string sql,params object[] args)
        {
            if(server!=null) return Query(sql+"; SELECT CAST(SCOPE_IDENTITY() AS int) AS NewID",args)[0].Num("NewID");
            Query(sql,args);
            return Query("SELECT last_insert_rowid() AS NewID")[0].Num("NewID");
        }
        public void Change(string sql,params object[] args)
        {
            int count;
            if(server!=null) count=Query(sql+"; SELECT @@ROWCOUNT AS N",args)[0].Num("N");
            else { Query(sql,args); count=Query("SELECT changes() AS N")[0].Num("N"); }
            if(count!=1) throw new InvalidOperationException("This action is no longer available. Refresh and try again.");
        }
        public List<Row> Query(string sql,params object[] args)
        {
            var rows=new List<Row>();
            if(server!=null)
            {
                using(var cmd=new SqlCommand(sql,server,tx))
                {
                    for(int i=0;i<args.Length;i++) cmd.Parameters.AddWithValue("@p"+i,args[i]??DBNull.Value);
                    using(var reader=cmd.ExecuteReader())
                    {
                        while(reader.Read())
                        {
                            var r=new Row();
                            for(int i=0;i<reader.FieldCount;i++) r[reader.GetName(i)]=Convert.ToString(reader[i],CultureInfo.InvariantCulture);
                            rows.Add(r);
                        }
                    }
                }
                return rows;
            }
            IntPtr stmt;
            Check(sqlite3_prepare16_v2(db,sql,-1,out stmt,IntPtr.Zero));
            try
            {
                for(int i=0;i<args.Length;i++)
                {
                    int n=sqlite3_bind_parameter_index(stmt,"@p"+i);
                    object a=args[i];
                    if(a==null) Check(sqlite3_bind_null(stmt,n));
                    else if(a is int) Check(sqlite3_bind_int(stmt,n,(int)a));
                    else Check(sqlite3_bind_text16(stmt,n,a.ToString(),-1,new IntPtr(-1)));
                }
                int code;
                while((code=sqlite3_step(stmt))==100)
                {
                    var r=new Row();
                    for(int j=0;j<sqlite3_column_count(stmt);j++)
                        r[Marshal.PtrToStringUni(sqlite3_column_name16(stmt,j))]=Marshal.PtrToStringUni(sqlite3_column_text16(stmt,j))??"";
                    rows.Add(r);
                }
                if(code!=101) Check(code);
                return rows;
            }
            finally { sqlite3_finalize(stmt); }
        }
        void Check(int code)
        {
            if(code!=0) throw new InvalidOperationException("SQLite: "+Marshal.PtrToStringUni(sqlite3_errmsg16(db)));
        }
        public void Dispose()
        {
            if(server!=null) server.Dispose();
            if(db!=IntPtr.Zero) {sqlite3_close(db);db=IntPtr.Zero;}
        }
        // Windows 10/11 built-in SQLite engine. No NuGet packages needed.
        const string Lib="winsqlite3.dll";
        [DllImport(Lib,CallingConvention=CallingConvention.Cdecl,ExactSpelling=true,CharSet=CharSet.Unicode)]
        static extern int sqlite3_open16(string file, out IntPtr db);
        [DllImport(Lib,CallingConvention=CallingConvention.Cdecl,ExactSpelling=true,CharSet=CharSet.Unicode)]
        static extern int sqlite3_close(IntPtr db);
        [DllImport(Lib,CallingConvention=CallingConvention.Cdecl,ExactSpelling=true,CharSet=CharSet.Unicode)]
        static extern int sqlite3_busy_timeout(IntPtr db, int ms);
        [DllImport(Lib,CallingConvention=CallingConvention.Cdecl,ExactSpelling=true,CharSet=CharSet.Unicode)]
        static extern int sqlite3_prepare16_v2(IntPtr db, string sql, int len, out IntPtr stmt, IntPtr tail);
        [DllImport(Lib,CallingConvention=CallingConvention.Cdecl,ExactSpelling=true,CharSet=CharSet.Ansi)]
        static extern int sqlite3_bind_parameter_index(IntPtr s, string name);
        [DllImport(Lib,CallingConvention=CallingConvention.Cdecl,ExactSpelling=true,CharSet=CharSet.Unicode)]
        static extern int sqlite3_bind_null(IntPtr s, int i);
        [DllImport(Lib,CallingConvention=CallingConvention.Cdecl,ExactSpelling=true,CharSet=CharSet.Unicode)]
        static extern int sqlite3_bind_int(IntPtr s, int i, int v);
        [DllImport(Lib,CallingConvention=CallingConvention.Cdecl,ExactSpelling=true,CharSet=CharSet.Unicode)]
        static extern int sqlite3_bind_text16(IntPtr s, int i, string t, int n, IntPtr destroy);
        [DllImport(Lib,CallingConvention=CallingConvention.Cdecl,ExactSpelling=true,CharSet=CharSet.Unicode)]
        static extern int sqlite3_step(IntPtr s);
        [DllImport(Lib,CallingConvention=CallingConvention.Cdecl,ExactSpelling=true,CharSet=CharSet.Unicode)]
        static extern int sqlite3_finalize(IntPtr s);
        [DllImport(Lib,CallingConvention=CallingConvention.Cdecl,ExactSpelling=true,CharSet=CharSet.Unicode)]
        static extern int sqlite3_column_count(IntPtr s);
        [DllImport(Lib,CallingConvention=CallingConvention.Cdecl,ExactSpelling=true,CharSet=CharSet.Unicode)]
        static extern IntPtr sqlite3_column_name16(IntPtr s, int i);
        [DllImport(Lib,CallingConvention=CallingConvention.Cdecl,ExactSpelling=true,CharSet=CharSet.Unicode)]
        static extern IntPtr sqlite3_column_text16(IntPtr s, int i);
        [DllImport(Lib,CallingConvention=CallingConvention.Cdecl,ExactSpelling=true,CharSet=CharSet.Unicode)]
        static extern IntPtr sqlite3_errmsg16(IntPtr db);
    }
}
