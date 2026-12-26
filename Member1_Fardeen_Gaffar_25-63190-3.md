# Member 1: FARDEEN GAFFAR (`25-63190-3`)

**Role:** Group Leader — Database Layer, Authentication, Runtime Theming, Core Navigation & Automated Verification  
**Contribution Share:** 25%  

## Assigned Files (12 Files)
- `Program.cs` — Application entry point & startup wiring
- `App.cs` — Shared navigation, formatting, filtering & order grid helpers
- `Database.cs` — Dual-engine parameterized database layer (Windows SQLite & SQL Server)
- `SQLite.sql` & `SQLServer.sql` — 3NF relational schema definitions, constraints & indexes
- `App.config` — Runtime framework & optional SQL Server connection configuration
- `Theme.cs` & `Theme.ini` — Runtime branding & recursive WinForms styling
- `Forms/LoginForm.cs` & `Forms/RegisterForm.cs` — Role-based authentication & customer registration
- `Tests/Workflow.cs` & `Tests/AdminWorkflow.cs` — End-to-end automated verification suites

---

## `Program.cs`
```csharp
using System;
using System.Configuration;
using System.IO;
using System.Windows.Forms;

namespace KhabarBari
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.ThreadException += (sender, e) => MessageBox.Show(e.Exception.Message, "Khabar Bari", MessageBoxButtons.OK, MessageBoxIcon.Information);
            try
            {
                string file = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "KhabarBari", "KhabarBari.db");
                using (var db = new Database(file, ConfigurationManager.AppSettings["SqlServer"]))
                {
                    App.Store = new Store(db);
                    App.Store.Initialize();
                    App.Context = new ApplicationContext(new LoginForm());
                    Application.Run(App.Context);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Khabar Bari startup", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
```

## `App.cs`
```csharp
using System;
using System.Linq;
using System.Windows.Forms;
using System.Collections.Generic;

namespace KhabarBari
{
    internal static class App
    {
        internal static Store Store;
        internal static ApplicationContext Context;
        internal static int ShopId, OrderId;
        internal static bool Switching;
        internal static string Address = "";

        internal static void Open(Form next)
        {
            Form current = Context.MainForm;
            next.StartPosition = FormStartPosition.Manual;
            next.Location = current.Location;
            if (current.WindowState == FormWindowState.Maximized)
                next.WindowState = FormWindowState.Maximized;
            Context.MainForm = next;
            next.Show();
            current.Close();
        }

        internal static void SignOut(bool switchKitchen = false)
        {
            Store.Logout();
            Address = "";
            ShopId = OrderId = 0;
            Switching = switchKitchen;
            Open(new LoginForm());
        }

        internal static bool Confirm(string message)
        {
            return MessageBox.Show(Context.MainForm, message, Theme.Name, MessageBoxButtons.YesNo,
                MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == DialogResult.Yes;
        }

        internal static string Money(long amount) { return "Tk " + amount.ToString("N0"); }

        internal static Row Current(DataGridView grid)
        {
            return grid.CurrentRow == null ? null : grid.CurrentRow.Tag as Row;
        }

        internal static Row Selected(DataGridView grid)
        {
            Row value = Current(grid);
            if (value == null) throw new InvalidOperationException("Select a row first.");
            return value;
        }

        internal static void RestoreRow(DataGridView grid, string key, int id)
        {
            foreach (DataGridViewRow row in grid.Rows)
            {
                var data = row.Tag as Row;
                if (data != null && data.Num(key) == id)
                {
                    grid.CurrentCell = row.Cells[0];
                    return;
                }
            }
        }

        internal static long CartSubtotal(List<Row> rows)
        {
            return rows.Sum(d => (long)d.Num("Price") * Store.Cart[d.Num("MenuItemID")]);
        }

        internal static long Total(Row order, List<Row> lines)
        {
            return order.Num("DeliveryFee") + lines.Sum(l => (long)l.Num("UnitPrice") * l.Num("Quantity"));
        }

        internal static string Summary(Row order)
        {
            var lines = Store.Lines(order.Num("OrderID"));
            return string.Join(Environment.NewLine, lines.Select(l =>
                l["Quantity"] + " × " + l["DishName"] + "     " + Money(l.Num("UnitPrice") * l.Num("Quantity"))));
        }

        internal static string Rider(Row order)
        {
            return order["Rider"] == "" ? "Unassigned" : order["Rider"];
        }

        internal static bool Matches(Row o, string search, string status)
        {
            if (status == "Active" && o["Status"] == "Delivered") return false;
            if (!string.IsNullOrEmpty(status) && status != "Active" && status != "All statuses" && o["Status"] != status)
                return false;
            string term = search.Trim().TrimStart('#');
            return term == "" || o["OrderID"].StartsWith(term) ||
                o["Name"].IndexOf(term, StringComparison.OrdinalIgnoreCase) >= 0;
        }

        internal static void FillOrders(DataGridView grid, bool available, string search, string status)
        {
            Row old = Current(grid);
            grid.Rows.Clear();
            foreach (var order in Store.Orders(available))
            {
                if (!Matches(order, search, status)) continue;
                int index = grid.Rows.Add("#" + order["OrderID"], order["Name"], order["Status"],
                    order["Progress"] + "%", Money(long.Parse(order["OrderTotal"])));
                grid.Rows[index].Tag = order;
            }
            if (old != null) RestoreRow(grid, "OrderID", old.Num("OrderID"));
        }
    }
}
```

## `Database.cs`
```csharp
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
```

## `SQLite.sql`
```sql
CREATE TABLE Restaurants (
 RestaurantID INTEGER PRIMARY KEY, Name nvarchar(100) NOT NULL UNIQUE,
 Area nvarchar(60) NOT NULL DEFAULT 'Dhaka',
 Cuisine nvarchar(60) NOT NULL, Minutes int NOT NULL CHECK (Minutes BETWEEN 1 AND 300)
);
CREATE TABLE Customers (
 CustomerID INTEGER PRIMARY KEY, FullName nvarchar(100) NOT NULL, Address nvarchar(250) NOT NULL
);
CREATE TABLE Riders (
 RiderID INTEGER PRIMARY KEY, FullName nvarchar(100) NOT NULL
);
CREATE TABLE Accounts (
 Disabled int NOT NULL DEFAULT 0, LoginVersion int NOT NULL DEFAULT 0,
 AccountID INTEGER PRIMARY KEY, Email nvarchar(150) NOT NULL UNIQUE,
 Salt varchar(64) NOT NULL, PasswordHash varchar(100) NOT NULL,
 UserRole varchar(20) NOT NULL, CustomerID int REFERENCES Customers(CustomerID),
 RestaurantID int REFERENCES Restaurants(RestaurantID), RiderID int REFERENCES Riders(RiderID),
 CHECK ((UserRole='Customer' AND CustomerID IS NOT NULL AND RestaurantID IS NULL AND RiderID IS NULL)
 OR (UserRole='Restaurant' AND RestaurantID IS NOT NULL AND CustomerID IS NULL AND RiderID IS NULL)
 OR (UserRole='Rider' AND RiderID IS NOT NULL AND RestaurantID IS NULL AND CustomerID IS NULL)
 OR (UserRole='Admin' AND RiderID IS NULL AND CustomerID IS NULL AND RestaurantID IS NULL))
);
CREATE TABLE MenuItems (
 MenuItemID INTEGER PRIMARY KEY, RestaurantID int NOT NULL REFERENCES Restaurants(RestaurantID),
 DishName nvarchar(100) NOT NULL, Price int NOT NULL CHECK (Price BETWEEN 1 AND 100000),
 Available int NOT NULL DEFAULT 1 CHECK (Available IN (0,1)), UNIQUE(RestaurantID,DishName)
);
CREATE TABLE Orders (
 Archived int NOT NULL DEFAULT 0,
 OrderID INTEGER PRIMARY KEY, CustomerID int NOT NULL REFERENCES Customers(CustomerID),
 RestaurantID int NOT NULL REFERENCES Restaurants(RestaurantID), RiderID int REFERENCES Riders(RiderID),
 DeliveryAddress nvarchar(250) NOT NULL, DeliveryFee int NOT NULL DEFAULT 50 CHECK(DeliveryFee>=0),
 Progress int NOT NULL DEFAULT 0 CHECK(Progress BETWEEN 0 AND 100),
 Status varchar(20) NOT NULL DEFAULT 'Received' CHECK(Status IN ('Received','Preparing','Ready','On the way','Delivered')),
 LastLocation nvarchar(200), OrderedAt varchar(25) NOT NULL, PickupAt varchar(25),
 CHECK ((Status='Received' AND Progress=0) OR (Status='Preparing' AND Progress BETWEEN 1 AND 99)
 OR (Status='Ready' AND Progress=100) OR (Status IN ('On the way','Delivered') AND Progress=100 AND RiderID IS NOT NULL))
);
CREATE TABLE OrderItems (
 OrderID int NOT NULL REFERENCES Orders(OrderID), MenuItemID int NOT NULL REFERENCES MenuItems(MenuItemID),
 Quantity int NOT NULL CHECK(Quantity BETWEEN 1 AND 99), UnitPrice int NOT NULL CHECK(UnitPrice>0),
 PRIMARY KEY(OrderID,MenuItemID)
);
CREATE TABLE AppState (StateID int PRIMARY KEY, Revision int NOT NULL);
INSERT INTO AppState VALUES (1,0);
CREATE INDEX IXCustomer ON Orders(CustomerID);
CREATE INDEX IXRestaurant ON Orders(RestaurantID);
CREATE INDEX IXRider ON Orders(RiderID);
```

## `SQLServer.sql`
```sql
CREATE TABLE Restaurants (
 RestaurantID int IDENTITY(1,1) PRIMARY KEY, Name nvarchar(100) NOT NULL UNIQUE,
 Area nvarchar(60) NOT NULL DEFAULT 'Dhaka',
 Cuisine nvarchar(60) NOT NULL, Minutes int NOT NULL CHECK (Minutes BETWEEN 1 AND 300)
);
CREATE TABLE Customers (
 CustomerID int IDENTITY(1,1) PRIMARY KEY, FullName nvarchar(100) NOT NULL, Address nvarchar(250) NOT NULL
);
CREATE TABLE Riders (
 RiderID int IDENTITY(1,1) PRIMARY KEY, FullName nvarchar(100) NOT NULL
);
CREATE TABLE Accounts (
 Disabled int NOT NULL DEFAULT 0, LoginVersion int NOT NULL DEFAULT 0,
 AccountID int IDENTITY(1,1) PRIMARY KEY, Email nvarchar(150) NOT NULL UNIQUE,
 Salt varchar(64) NOT NULL, PasswordHash varchar(100) NOT NULL,
 UserRole varchar(20) NOT NULL, CustomerID int REFERENCES Customers(CustomerID),
 RestaurantID int REFERENCES Restaurants(RestaurantID), RiderID int REFERENCES Riders(RiderID),
 CHECK ((UserRole='Customer' AND CustomerID IS NOT NULL AND RestaurantID IS NULL AND RiderID IS NULL)
 OR (UserRole='Restaurant' AND RestaurantID IS NOT NULL AND CustomerID IS NULL AND RiderID IS NULL)
 OR (UserRole='Rider' AND RiderID IS NOT NULL AND RestaurantID IS NULL AND CustomerID IS NULL)
 OR (UserRole='Admin' AND RiderID IS NULL AND CustomerID IS NULL AND RestaurantID IS NULL))
);
CREATE TABLE MenuItems (
 MenuItemID int IDENTITY(1,1) PRIMARY KEY, RestaurantID int NOT NULL REFERENCES Restaurants(RestaurantID),
 DishName nvarchar(100) NOT NULL, Price int NOT NULL CHECK (Price BETWEEN 1 AND 100000),
 Available int NOT NULL DEFAULT 1 CHECK (Available IN (0,1)), UNIQUE(RestaurantID,DishName)
);
CREATE TABLE Orders (
 Archived int NOT NULL DEFAULT 0,
 OrderID int IDENTITY(1,1) PRIMARY KEY, CustomerID int NOT NULL REFERENCES Customers(CustomerID),
 RestaurantID int NOT NULL REFERENCES Restaurants(RestaurantID), RiderID int REFERENCES Riders(RiderID),
 DeliveryAddress nvarchar(250) NOT NULL, DeliveryFee int NOT NULL DEFAULT 50 CHECK(DeliveryFee>=0),
 Progress int NOT NULL DEFAULT 0 CHECK(Progress BETWEEN 0 AND 100),
 Status varchar(20) NOT NULL DEFAULT 'Received' CHECK(Status IN ('Received','Preparing','Ready','On the way','Delivered')),
 LastLocation nvarchar(200), OrderedAt varchar(25) NOT NULL, PickupAt varchar(25),
 CHECK ((Status='Received' AND Progress=0) OR (Status='Preparing' AND Progress BETWEEN 1 AND 99)
 OR (Status='Ready' AND Progress=100) OR (Status IN ('On the way','Delivered') AND Progress=100 AND RiderID IS NOT NULL))
);
CREATE TABLE OrderItems (
 OrderID int NOT NULL REFERENCES Orders(OrderID), MenuItemID int NOT NULL REFERENCES MenuItems(MenuItemID),
 Quantity int NOT NULL CHECK(Quantity BETWEEN 1 AND 99), UnitPrice int NOT NULL CHECK(UnitPrice>0),
 PRIMARY KEY(OrderID,MenuItemID)
);
CREATE TABLE AppState (StateID int PRIMARY KEY, Revision int NOT NULL);
INSERT INTO AppState VALUES (1,0);
CREATE INDEX IXCustomer ON Orders(CustomerID);
CREATE INDEX IXRestaurant ON Orders(RestaurantID);
CREATE INDEX IXRider ON Orders(RiderID);
```

## `App.config`
```xml
<?xml version="1.0" encoding="utf-8"?>
<configuration>
  <startup>
    <supportedRuntime version="v4.0" sku=".NETFramework,Version=v4.8" />
  </startup>
  <appSettings>
    <add key="SqlServer" value="" />
  </appSettings>
</configuration>
```

## `Theme.cs`
```csharp
using System;
using System.IO;
using System.Drawing;
using System.Collections.Generic;
using System.Windows.Forms;
using System.Drawing.Drawing2D;

namespace KhabarBari
{
    internal static class Theme
    {
        static readonly Dictionary<string,string> settings=Read();
        static Dictionary<string,string> Read()
        {
            var result=new Dictionary<string,string>(StringComparer.OrdinalIgnoreCase);
            string file=Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"Theme.ini");
            if(File.Exists(file))
                foreach(string raw in File.ReadAllLines(file))
                {
                    string line=raw.Trim();
                    int i=line.IndexOf('=');
                    if(i<=0 || line.StartsWith(";"))continue;
                    string value=line.Substring(i+1).Trim();
                    if(value.Length>0)result[line.Substring(0,i).Trim()]=value;
                }
            return result;
        }
        public static string Name {get {return settings.ContainsKey("Name")?settings["Name"]:"KhabarBari";}}
        static Color Get(string key,string fallback)
        {
            string s;
            if(!settings.TryGetValue(key,out s) || !System.Text.RegularExpressions.Regex.IsMatch(s,"^#[0-9a-fA-F]{6}$"))s=fallback;
            return ColorTranslator.FromHtml(s);
        }
        public static readonly Color Sidebar=Get("Sidebar","#B7323D"),Primary=Get("Primary","#AE2935"),
            Text=Get("Text","#282626"),Muted=Get("Muted","#675C58"),Background=Get("Background","#FBF5EE"),
            Secondary=Get("Secondary","#F9EBDD"),Highlight=Get("Highlight","#E7A180"),Success=Get("Success","#36644D");

        static Color Map(Color color)
        {
            switch (color.ToArgb() & 0xffffff)
            {
                case 0xB7323D: return Sidebar;
                case 0xAE2935: return Primary;
                case 0x282626: return Text;
                case 0x675C58: return Muted;
                case 0xFBF5EE: return Background;
                case 0xF9EBDD: return Secondary;
                case 0x36644D: return Success;
                case 0xE7A180: return Highlight;
                default: return color;
            }
        }

        public static void Apply(Control control)
        {
            if (control.BackColor.A == 255) control.BackColor = Map(control.BackColor);
            control.ForeColor = Map(control.ForeColor);
            if (control.Name == "lblBrand" && control.Text == "KhabarBari")
                control.Text = Name;
            if ((control is Form || control is Label) && control.Text.Contains("Khabar Bari"))
                control.Text = control.Text.Replace("Khabar Bari", Name);
            var button = control as Button;
            if (button != null)
            {
                bool dark = button.ForeColor.ToArgb() == Color.White.ToArgb();
                button.FlatAppearance.MouseOverBackColor = dark ? Color.FromArgb(134, 35, 44) : Highlight;
                button.FlatAppearance.MouseDownBackColor = dark ? Text : Color.FromArgb(238, 186, 158);
            }
            var grid = control as System.Windows.Forms.DataGridView;
            if (grid != null)
            {
                grid.EnableHeadersVisualStyles = false;
                grid.DefaultCellStyle.Font = grid.Font;
                grid.ColumnHeadersDefaultCellStyle.Font = grid.Font;
                grid.ColumnHeadersDefaultCellStyle.BackColor = Text;
                grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
                grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = Text;
                grid.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.White;
                grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(249, 235, 221);
                grid.DefaultCellStyle.SelectionForeColor = Text;
                grid.AlternatingRowsDefaultCellStyle.BackColor = Background;
                grid.GridColor = Color.FromArgb(231, 224, 219);
                grid.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            }
            if (control is Form) ((Form)control).Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath);
            foreach (Control child in control.Controls) Apply(child);
        }
    }
}
```

## `Theme.ini`
```ini
; Save this file, then restart the app. Use #RRGGBB colors.
Name=KhabarBari
Sidebar=#B7323D
Primary=#AE2935
Background=#FBF5EE
Secondary=#F9EBDD
Text=#282626
Muted=#675C58
Success=#36644D
Highlight=#E7A180
```

## `Forms/LoginForm.cs`
```csharp
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.IO;
using System.Windows.Forms;

namespace KhabarBari
{
    public partial class LoginForm : Form
    {
        public LoginForm() { InitializeComponent(); }
        private List<Row> shops;
        private string DemoEmail()
        {
            if (cmbRole.Text == "Rider") return "rider1@khabarbari.test";
            return cmbRole.Text.ToLowerInvariant() + "@khabarbari.test";
        }
        private void chkShow_CheckedChanged(object sender, EventArgs e) { txtPassword.UseSystemPasswordChar = !chkShow.Checked; }
        private void ChooseRole()
        {
            chkShow.Checked = false;
            bool kitchen = cmbRole.Text == "Restaurant";
            cmbRestaurant.Visible = lblRestaurant.Visible = kitchen;
            txtEmail.Clear();
            txtPassword.Clear();
            if (kitchen)
            {
                if (shops.Count > 0) cmbRestaurant.SelectedIndex = 0;
                LoadRestaurant();
                return;
            }
            btnDemo.Visible = App.Store.DemoActive(DemoEmail(), cmbRole.Text);
            lblHint.Text = btnDemo.Visible ? "Enter your login or load a demo account." : "Enter your current email and password.";
        }
        private void LoadRestaurant()
        {
            int i = cmbRestaurant.SelectedIndex;
            chkShow.Checked = false;
            txtEmail.Text = i < 0 ? "" : shops[i]["DemoEmail"];
            btnDemo.Visible = txtEmail.Text != "";
            txtPassword.Text = btnDemo.Visible ? "Bari1234" : "";
            lblHint.Text = i < 0 ? "No active restaurants." :
                (btnDemo.Visible ? "Demo login loaded for " + cmbRestaurant.Text : "Use the credentials supplied by your admin.");
        }
        private void cmbRole_SelectedIndexChanged(object sender, EventArgs e) { ChooseRole(); }
        private void cmbRestaurant_SelectedIndexChanged(object sender, EventArgs e) { LoadRestaurant(); }
        private void btnSignIn_Click(object sender, EventArgs e)
        {
            string role = cmbRole.Text;
            int shop = role == "Restaurant" && cmbRestaurant.SelectedIndex >= 0
                ? shops[cmbRestaurant.SelectedIndex].Num("RestaurantID") : 0;
            App.Store.Login(role, txtEmail.Text, txtPassword.Text, shop);
            App.ShopId = App.Store.User.Num("RestaurantID");
            App.Address = App.Store.User["Address"];
            switch (role)
            {
                case "Customer": App.Open(new BrowseForm()); break;
                case "Restaurant": App.Open(new KitchenForm()); break;
                case "Rider": App.Open(new AvailableForm()); break;
                case "Admin": App.Open(new OverviewForm()); break;
            }
        }
        private void btnRegister_Click(object sender, EventArgs e) { App.Open(new RegisterForm()); }
        private void btnDemo_Click(object sender, EventArgs e)
        {
            chkShow.Checked = false;
            if (cmbRole.Text == "Restaurant") LoadRestaurant();
            else { txtEmail.Text = DemoEmail(); txtPassword.Text = "Bari1234"; }
        }
        private void LoginForm_Load(object sender, EventArgs e)
        {
            Theme.Apply(this);
            shops = App.Store.RestaurantChoices();
            foreach (Row shop in shops) cmbRestaurant.Items.Add(shop["Name"]);
            cmbRole.SelectedIndex = App.Switching ? 1 : 0;
            App.Switching = false;
        }
    }
}
```

## `Forms/RegisterForm.cs`
```csharp
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.IO;
using System.Windows.Forms;

namespace KhabarBari
{
    public partial class RegisterForm : Form
    {
        public RegisterForm() { InitializeComponent(); }
        private void btnCreate_Click(object sender, EventArgs e)
        {
            App.Store.Create("Customer",txtName.Text,txtEmail.Text,txtPassword.Text);
            App.Store.Login("Customer",txtEmail.Text,txtPassword.Text);
            App.Address = "";
            App.Open(new BrowseForm());
        }
        private void btnBack_Click(object sender, EventArgs e) { App.Open(new LoginForm()); }
        private void RegisterForm_Load(object sender, EventArgs e) { Theme.Apply(this); }
    }
}
```

## `Tests/Workflow.cs`
```csharp
using System;
using System.Linq;
using System.IO;
using KhabarBari;
class Workflow
{
    static void Assert(bool ok) {if(!ok)throw new Exception("Test failed");}
    static void Deny(Action a) {try{a();}catch(InvalidOperationException){return;}throw new Exception("Action should have failed");}
    static void Main()
    {
        string p=Path.Combine(Path.GetTempPath(),Guid.NewGuid()+".db");
        const string pass="Bari1234";
        using(var db=new Database(p,""))
        {
            var s=new Store(db);s.Initialize();
            Deny(()=>s.Login("Admin","admin@khabarbari.test","bad"));
            s.Login("Admin","admin@khabarbari.test",pass);
            s.Create("Rider","Test","r@test.local",pass);
            s.Create("Restaurant","Cafe","c@test.local",pass,"Snacks",12,"Badda");
            Assert(s.Shops().Single(o=>o["Name"]=="Cafe")["Area"]=="Badda");
            Assert(s.Shops().Select(o=>o["Area"]).Distinct().Count()==7);
            s.Dish(7,"Cake",190);
            Deny(()=>s.Create("Rider","Again","r@test.local",pass));
            Assert(s.Riders().Count==4);
            s.Create("Customer","বাংলা","u@test.local",pass);
            s.Login("Customer","u@test.local",pass);
            Assert(s.User["CustomerName"]=="বাংলা");
            s.Adjust(1,2);s.Adjust(4,1);
            Deny(()=>s.Checkout(" "));
            s.Checkout("House 2, ঢাকা");
            Assert(s.Orders().Count==2 && s.Lines(1)[0].Num("Quantity")==2);
            Assert(Billing.Create(s,1).Contains("Tk 730"));
            Assert(s.Orders().Single(o=>o.Num("OrderID")==2)["OrderTotal"]=="440");
            Deny(()=>s.Accept(1));
            s.Login("Customer","customer@khabarbari.test",pass);
            Assert(s.Orders().Count==0);
            Assert(s.Lines(1).Count==0);
            Deny(()=>Billing.Create(s,1));
            s.Login("Rider","rider1@khabarbari.test",pass);
            Assert(s.Orders(true).Count==2);
            s.Accept(1);
            Deny(()=>s.Pickup(1));
            using(var other=new Database(p,""))
            {
                var second=new Store(other);second.Login("Rider","rider2@khabarbari.test",pass);
                Deny(()=>second.Accept(1));
                Assert(second.Orders(true).Count==1);
                second.Login("Restaurant","shop1@khabarbari.test",pass);
                Deny(()=>second.Cook(2,0));
                for(int i=0;i<100;i+=20)second.Cook(1,i);
                Deny(()=>second.Cook(1,80));
            }
            s.Pickup(1);s.Location(1,"Uttara");s.Deliver(1);
            Deny(()=>s.Deliver(1));
        }
        using(var db=new Database(p,""))
        {
            var s=new Store(db);s.Initialize();s.Login("Customer","u@test.local",pass);
            Assert(s.Orders().Last()["Status"]=="Delivered" && s.Orders().Last()["DeliveryAddress"]=="House 2, ঢাকা");
        }
        File.Delete(p);Console.WriteLine("Workflow passed");
    }
}
```

## `Tests/AdminWorkflow.cs`
```csharp
using System;
using System.IO;
using System.Linq;
using KhabarBari;
class AdminWorkflow
{
    static void Check(bool ok){if(!ok)throw new Exception("Assertion failed");}
    static void Reject(Action action){try{action();}catch(InvalidOperationException){return;}throw new Exception("Should have been rejected");}
    static void Main()
    {
        string path=Path.Combine(Path.GetTempPath(),Guid.NewGuid()+".db");
        string pw="Bari1234";
        using(var db=new Database(path,""))
        {
            var a=new Store(db);a.Initialize();a.Login("Admin","admin@khabarbari.test",pw);
            var c=new Store(db);c.Login("Customer","customer@khabarbari.test",pw);
            c.Adjust(1,1);c.Checkout("Dhaka");
            var k=new Store(db);k.Login("Restaurant","shop1@khabarbari.test",pw);
            var r=new Store(db);r.Login("Rider","rider1@khabarbari.test",pw);
            r.Accept(1);
            Reject(()=>a.ArchiveOrder(1,true));Reject(()=>a.Disable("Restaurant",1,true));Reject(()=>a.Disable("Rider",1,true));
            Reject(()=>c.Disable("Restaurant",2,true));Reject(()=>r.ArchiveOrder(1,true));
            for(int n=0;n<100;n+=20)k.Cook(1,n);
            r.Pickup(1);r.Deliver(1);
            a.ArchiveOrder(1,true);Check(a.Orders().Count==0 && a.Orders(false,true).Count==1 && c.Orders().Count==1);
            a.ArchiveOrder(1,false);Check(a.Orders().Count==1);
            c.Adjust(1,1);
            a.Disable("Restaurant",1,true);a.Disable("Rider",1,true);
            Check(!r.SessionValid() && !k.SessionValid() && a.Shops().Count==5 && a.Riders().Count==2 && a.RestaurantChoices().Count==5);
            Reject(()=>c.Checkout("Dhaka"));Reject(()=>r.Login("Rider","rider1@khabarbari.test",pw));
            Check(c.Orders()[0]["Name"]=="Bun & Bite");
            a.Disable("Restaurant",1,false);a.Disable("Rider",1,false);
            Check(a.Riders().Count==3 && a.Shops().Count==6);
            Row u=a.Accounts().Single(x=>x["UserRole"]=="Customer");
            Reject(()=>a.UpdateLogin(u,"admin@khabarbari.test","","Bari1234"));
            Reject(()=>a.UpdateLogin(u,"changed@example.com","","wrong"));
            a.UpdateLogin(u,"changed@example.com","",pw);Check(!c.SessionValid());
            c.Login("Customer","changed@example.com",pw);Check(c.Orders().Count==1);
            a.UpdateLogin(a.Accounts().Single(x=>x["UserRole"]=="Customer"),"changed@example.com","Stronger-1234",pw);
            Reject(()=>c.Login("Customer","changed@example.com",pw));
            c.Login("Customer","changed@example.com","Stronger-1234");
            var t=AccountForm.ReadTemplate(new[]{"# text","CurrentEmail=admin@khabarbari.test","NewEmail=admin@example.org","NewPassword=My=NewSecret!"});
            a.UpdateLogin(a.Accounts().Single(x=>x["UserRole"]=="Admin"),t["NewEmail"],t["NewPassword"],pw);
            Check(a.Role=="");
        }
        using(var db=new Database(path,"")){
            var a=new Store(db);a.Initialize();a.Login("Admin","admin@example.org","My=NewSecret!");Check(a.Orders().Count==1);
        }
        File.Delete(path);
        Console.WriteLine("Admin checks passed");
    }
}
```
