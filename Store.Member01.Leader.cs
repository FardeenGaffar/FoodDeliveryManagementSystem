using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Net.Mail;

namespace KhabarBari
{
    public sealed partial class Store
    {
        readonly Database db;
        public Row User { get; private set; }
        public string Role { get { return User==null ? "" : User["UserRole"]; } }

        public Store(Database database) { db=database; }
        public int Revision { get {return db.Query("SELECT Revision FROM AppState")[0].Num("Revision");} }
        public void Initialize()
        {
            if(db.Empty()) db.Atomic(delegate { db.Schema(); Seed(); });
            db.UpgradeAdmin();
        }
        static void Require(bool ok,string message)
        {
            if(!ok) throw new InvalidOperationException(message);
        }
        void Only(string role) { Require(Role==role && SessionValid(),"Sign in as "+role+" first."); }
        static string Hash(string password,byte[] salt)
        {
            using(var derive=new Rfc2898DeriveBytes(password,salt,100000,HashAlgorithmName.SHA256))
                return Convert.ToBase64String(derive.GetBytes(32));
        }
        static string Email(string value)
        {
            value=value.Trim().ToLowerInvariant();
            try { Require(value.Length<=150 && new MailAddress(value).Address==value,"Enter a valid email."); }
            catch(FormatException) {throw new InvalidOperationException("Enter a valid email.");}
            return value;
        }
        void Account(string role,int id,string email,string password)
        {
            email=Email(email);
            Require(password.Trim().Length>=8 && password.Length<=128,"Use an 8–128 character password.");
            Require(db.Query("SELECT AccountID FROM Accounts WHERE Email=@p0",email).Count==0,"Email already registered.");
            byte[] salt=new byte[16];
            using(var rng=RandomNumberGenerator.Create()) rng.GetBytes(salt);
            db.Query("INSERT INTO Accounts (Email,Salt,PasswordHash,UserRole,CustomerID,RestaurantID,RiderID) VALUES (@p0,@p1,@p2,@p3,@p4,@p5,@p6)",
                email,Convert.ToBase64String(salt),Hash(password,salt),role,role=="Customer"?(object)id:null,
                role=="Restaurant"?(object)id:null,role=="Rider"?(object)id:null);
        }
        public void Login(string role,string email,string password,int expectedShop=0)
        {
            var u=db.Query(@"SELECT a.*,c.FullName AS CustomerName,c.Address,r.FullName AS RiderName,s.Name AS ShopName
                FROM Accounts a LEFT JOIN Customers c ON a.CustomerID=c.CustomerID LEFT JOIN Riders r ON r.RiderID=a.RiderID
                LEFT JOIN Restaurants s ON a.RestaurantID=s.RestaurantID WHERE a.Email=@p0 AND a.UserRole=@p1 AND a.Disabled=0",Email(email),role).FirstOrDefault();
            Require(u!=null && Hash(password,Convert.FromBase64String(u["Salt"]))==u["PasswordHash"],"Check your role, email and password.");
            if(role=="Restaurant" && expectedShop!=0)
                Require(u.Num("RestaurantID")==expectedShop,"The selected restaurant does not match this account.");
            u.Remove("Salt");u.Remove("PasswordHash");User=u;Cart.Clear();
        }
        public void Logout() {User=null;Cart.Clear();}
        public void Create(string role,string name,string email,string password,string cuisine="",int minutes=25,string area="Dhaka")
        {
            Require(role=="Restaurant" || role=="Rider" || role=="Customer","Invalid account type.");
            if(role!="Customer") Only("Admin");
            name=name.Trim();cuisine=cuisine.Trim();
            Require(name.Length>0 && name.Length<=100,"Enter a name (up to 100 characters).");
            db.Atomic(delegate {
                int id;
                if(role=="Restaurant")
                {
                    area = (area ?? "").Trim();
                    Require(area.Length > 0 && area.Length <= 60, "Enter a Dhaka area (up to 60 characters).");
                    Require(cuisine.Length>0 && cuisine.Length<=60 && minutes>=1 && minutes<=300,"Enter cuisine and 1–300 minutes.");
                    Require(db.Query("SELECT Name FROM Restaurants WHERE LOWER(Name)=LOWER(@p0)",name).Count==0,"Restaurant already exists.");
                    id=db.Insert("INSERT INTO Restaurants (Name,Cuisine,Minutes,Area) VALUES (@p0,@p1,@p2,@p3)",name,cuisine,minutes,area);
                }
                else if(role=="Rider") id=db.Insert("INSERT INTO Riders (FullName) VALUES (@p0)",name);
                else id=db.Insert("INSERT INTO Customers (FullName,Address) VALUES (@p0,'')",name);
                Account(role,id,email,password);
            });
        }

        public bool SessionValid()
        {
            return User!=null && db.Query("SELECT AccountID FROM Accounts WHERE AccountID=@p0 AND Disabled=0 AND LoginVersion=@p1",User.Num("AccountID"),User.Num("LoginVersion")).Count==1;
        }
        public bool DemoActive(string email,string role)
        {
            return db.Query("SELECT AccountID FROM Accounts WHERE Email=@p0 AND UserRole=@p1 AND Disabled=0 AND LoginVersion=0",email,role).Count>0;
        }
        public List<Row> Accounts(bool disabled=false)
        {
            Only("Admin");
            return db.Query(@"SELECT a.AccountID,a.Email,a.UserRole,a.LoginVersion,a.RiderID,a.RestaurantID,
                COALESCE(s.Name,r.FullName,c.FullName,'System admin') AS DisplayName FROM Accounts a
                LEFT JOIN Restaurants s ON s.RestaurantID=a.RestaurantID LEFT JOIN Riders r ON r.RiderID=a.RiderID
                LEFT JOIN Customers c ON c.CustomerID=a.CustomerID WHERE a.Disabled=@p0 ORDER BY a.AccountID",disabled?1:0);
        }

        public void UpdateLogin(Row target,string newEmail,string password,string adminPassword)
        {
            Only("Admin");
            newEmail=Email(newEmail);
            int id=target.Num("AccountID");
            Require(newEmail!=target["Email"] || password!="","Enter a new email or a new password.");
            Require(password=="" || (password.Trim().Length>=8 && password.Length<=128),"Use 8–128 characters for the new password.");
            var me=db.Query("SELECT Salt,PasswordHash FROM Accounts WHERE AccountID=@p0",User.Num("AccountID"))[0];
            Require(Hash(adminPassword,Convert.FromBase64String(me["Salt"]))==me["PasswordHash"],"Current admin password is incorrect.");
            db.Atomic(delegate {
                Only("Admin");
                Require(db.Query("SELECT AccountID FROM Accounts WHERE Email=@p0 AND AccountID<>@p1",newEmail,id).Count==0,"Email already in use.");
                if(password=="")
                    db.Change("UPDATE Accounts SET Email=@p0,LoginVersion=LoginVersion+1 WHERE AccountID=@p1 AND LoginVersion=@p2 AND Disabled=0",newEmail,id,target.Num("LoginVersion"));
                else
                {
                    byte[] salt=new byte[16];
                    using(var rng=RandomNumberGenerator.Create()) rng.GetBytes(salt);
                    db.Change(@"UPDATE Accounts SET Email=@p0,PasswordHash=@p1,Salt=@p2,LoginVersion=LoginVersion+1
                      WHERE AccountID=@p3 AND LoginVersion=@p4 AND Disabled=0",newEmail,Hash(password,salt),Convert.ToBase64String(salt),id,target.Num("LoginVersion"));
                }
            });
            if(User.Num("AccountID")==id)Logout();
        }

        void Seed()
        {
            const string pass="Bari1234";
            Account("Admin",0,"admin@khabarbari.test",pass);
            int c=db.Insert("INSERT INTO Customers (FullName,Address) VALUES ('Nusrat Ahmed','Road 7, Dhanmondi, Dhaka')");
            Account("Customer",c,"customer@khabarbari.test",pass);
            string[] names={"Bun & Bite","Kacchi House","Slice Society","Noodle Lab","Green Bowl","Sweet Spot"};
            string[] types={"Burgers","Bangla","Pizza","Asian","Healthy","Desserts"};
            string[] areas={"Dhanmondi","Old Dhaka","Gulshan","Mirpur","Banani","Uttara"};
            int[] mins={25,35,30,20,22,18};
            string[] dishes={"Double cheese burger:340|Crispy chicken burger:260|French fries:110","Mutton kacchi:390|Chicken biryani:250|Borhani:70","Pepperoni pizza:490|Chicken supreme:550|Garlic bread:140","Chicken ramen:320|Beef chow mein:290","Chicken salad:290|Garden salad:190","Strawberry cake:220|Brownie:150"};
            for(int i=0;i<names.Length;i++)
            {
                int s=db.Insert("INSERT INTO Restaurants (Name,Cuisine,Minutes,Area) VALUES (@p0,@p1,@p2,@p3)",names[i],types[i],mins[i],areas[i]);
                Account("Restaurant",s,"shop"+(i+1)+"@khabarbari.test",pass);
                foreach(string dish in dishes[i].Split('|'))
                {
                    string[] parts=dish.Split(':');
                    db.Query("INSERT INTO MenuItems (RestaurantID,DishName,Price) VALUES (@p0,@p1,@p2)",s,parts[0],int.Parse(parts[1]));
                }
            }
            int k=0;
            foreach(string name in new[]{"Arif Hasan","Nabil Ahmed","Sadia Islam"})
            {
                int r=db.Insert("INSERT INTO Riders (FullName) VALUES (@p0)",name);
                Account("Rider",r,"rider"+(++k)+"@khabarbari.test",pass);
            }
        }
    }
}
