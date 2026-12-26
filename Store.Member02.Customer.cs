using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Net.Mail;

namespace KhabarBari
{
    public sealed partial class Store
    {
        public readonly Dictionary<int,int> Cart=new Dictionary<int,int>();
        public const int Fee=50;

        public void Adjust(int item,int amount)
        {
            Only("Customer");
            int n=(Cart.ContainsKey(item)?Cart[item]:0)+amount;
            Require(n<=99,"Maximum 99 per dish.");
            if(n<=0) Cart.Remove(item);else Cart[item]=n;
        }
        public List<Row> Basket()
        {
            Only("Customer");
            if(Cart.Count==0) return new List<Row>();
            return db.Query("SELECT m.*,r.Name,a.Disabled FROM MenuItems m JOIN Restaurants r ON r.RestaurantID=m.RestaurantID JOIN Accounts a ON r.RestaurantID=a.RestaurantID ORDER BY m.RestaurantID,m.MenuItemID")
                .Where(r=>Cart.ContainsKey(r.Num("MenuItemID"))).Select(r=>{if(r.Num("Disabled")==1)r["Available"]="0";return r;}).ToList();
        }
        public void Checkout(string address)
        {
            Only("Customer");address=address.Trim();
            Require(address.Length>0 && address.Length<=250,"Enter a delivery address.");
            Require(Cart.Count>0,"Your cart is empty.");
            int customer=User.Num("CustomerID");
            db.Atomic(delegate {
                var rows=Basket();
                Require(rows.Count==Cart.Count && rows.All(r=>r.Num("Available")==1),"Remove unavailable dishes before checkout.");
                foreach(var group in rows.GroupBy(r=>r.Num("RestaurantID")))
                {
                    int id=db.Insert(@"INSERT INTO Orders (CustomerID,RestaurantID,DeliveryAddress,DeliveryFee,OrderedAt)
                        VALUES (@p0,@p1,@p2,@p3,@p4)",customer,group.Key,address,Fee,Stamp());
                    foreach(var dish in group)
                    {
                        int item=dish.Num("MenuItemID");
                        db.Query("INSERT INTO OrderItems (OrderID,MenuItemID,Quantity,UnitPrice) VALUES (@p0,@p1,@p2,@p3)",id,item,Cart[item],dish.Num("Price"));
                    }
                }
                db.Change("UPDATE Customers SET Address=@p0 WHERE CustomerID=@p1",address,customer);
            });
            User["Address"]=address;Cart.Clear();
        }
        public static string Stamp() { return DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ssZ",System.Globalization.CultureInfo.InvariantCulture); }
        public List<Row> Orders(bool available=false,bool archived=false)
        {
            Require(SessionValid(),"Please sign in.");
            string where="";object[] args=new object[0];
            if(Role=="Admin") where=archived?" WHERE o.Archived=1":" WHERE o.Archived=0";
            else if(Role=="Rider" && available) where=" WHERE o.RiderID IS NULL";
            else if(Role!="Admin")
            {
                string key=Role=="Customer"?"CustomerID":Role=="Restaurant"?"RestaurantID":"RiderID";
                where=" WHERE o."+key+"=@p0";args=new object[]{User.Num(key)};
            }
            return db.Query(@"SELECT o.*,s.Name,
                o.DeliveryFee + COALESCE((SELECT SUM(CAST(q.Quantity AS BIGINT)*q.UnitPrice)
                FROM OrderItems q WHERE q.OrderID=o.OrderID),0) AS OrderTotal,
                r.FullName AS Rider,c.FullName AS Customer FROM Orders o
               JOIN Restaurants s ON s.RestaurantID=o.RestaurantID JOIN Customers c ON c.CustomerID=o.CustomerID
               LEFT JOIN Riders r ON r.RiderID=o.RiderID"+where+" ORDER BY o.OrderID DESC",args);
        }
        public List<Row> Lines(int id)
        {
            Require(SessionValid(), "Please sign in.");
            string check = Role == "Admin" ? "" : Role == "Customer" ? " AND o.CustomerID=@p1" :
                Role == "Restaurant" ? " AND o.RestaurantID=@p1" : " AND (o.RiderID=@p1 OR o.RiderID IS NULL)";
            string key = Role == "Customer" ? "CustomerID" : Role == "Restaurant" ? "RestaurantID" : "RiderID";
            object[] values = Role == "Admin" ? new object[] {id} : new object[] {id,User.Num(key)};
            return db.Query(@"SELECT m.DishName,l.Quantity,l.UnitPrice FROM OrderItems l JOIN MenuItems m ON m.MenuItemID=l.MenuItemID
                JOIN Orders o ON o.OrderID=l.OrderID WHERE l.OrderID=@p0"+check+" ORDER BY m.MenuItemID",values);
        }
    }
}
