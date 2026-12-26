using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Net.Mail;

namespace KhabarBari
{
    public sealed partial class Store
    {
        // Only the original six classroom accounts offer a public demo login.
        public List<Row> RestaurantChoices()
        {
            return db.Query(@"SELECT s.RestaurantID,s.Name,
                CASE WHEN a.LoginVersion=0 AND a.Email IN ('shop1@khabarbari.test','shop2@khabarbari.test','shop3@khabarbari.test',
                    'shop4@khabarbari.test','shop5@khabarbari.test','shop6@khabarbari.test')
                THEN a.Email ELSE '' END AS DemoEmail
                FROM Restaurants s JOIN Accounts a ON a.RestaurantID=s.RestaurantID
                WHERE a.UserRole='Restaurant' AND a.Disabled=0 ORDER BY s.RestaurantID");
        }
        public List<Row> Shops() {return db.Query("SELECT s.* FROM Restaurants s JOIN Accounts a ON s.RestaurantID=a.RestaurantID WHERE a.Disabled=0 ORDER BY s.RestaurantID");}
        public List<Row> Riders() {Only("Admin");return db.Query("SELECT r.*,a.Email FROM Riders r JOIN Accounts a ON r.RiderID=a.RiderID WHERE a.Disabled=0 ORDER BY r.RiderID");}
        public List<Row> Menu(int id)
        {
            bool manage=Role=="Admin" || (Role=="Restaurant" && User.Num("RestaurantID")==id);
            return db.Query("SELECT * FROM MenuItems WHERE RestaurantID=@p0 AND EXISTS (SELECT 1 FROM Accounts WHERE RestaurantID=@p0 AND Disabled=0)"+(manage?"":" AND Available=1")+" ORDER BY MenuItemID",id);
        }
        void Manage(int shop)
        {
            Require(SessionValid() && (Role=="Admin" || (Role=="Restaurant" && User.Num("RestaurantID")==shop)) && Shops().Any(x=>x.Num("RestaurantID")==shop),"Not your restaurant.");
        }
        public void Dish(int shop,string name,int price)
        {
            Manage(shop);name=name.Trim();
            Require(name.Length>0 && name.Length<=100 && price>0 && price<=100000,"Enter a dish name and a valid price.");
            db.Atomic(delegate {
                Require(db.Query("SELECT MenuItemID FROM MenuItems WHERE RestaurantID=@p0 AND LOWER(DishName)=LOWER(@p1)",shop,name).Count==0,"Dish already exists.");
                db.Query("INSERT INTO MenuItems (RestaurantID,DishName,Price) VALUES (@p0,@p1,@p2)",shop,name,price);
            });
        }
        public void Toggle(int shop,int item)
        {
            Manage(shop);
            db.Atomic(()=>db.Change("UPDATE MenuItems SET Available=1-Available WHERE RestaurantID=@p0 AND MenuItemID=@p1",shop,item));
        }

        public void Cook(int id,int old)
        {
            Only("Restaurant");
            int n=Math.Min(100,old+20);
            db.Atomic(()=>db.Change(@"UPDATE Orders SET Progress=@p0,Status=@p1 WHERE OrderID=@p2 AND RestaurantID=@p3 AND Progress=@p4 AND Progress<100",
                n,n==100?"Ready":"Preparing",id,User.Num("RestaurantID"),old));
        }

        public void Disable(string role,int id,bool remove)
        {
            Only("Admin");
            Require(role=="Restaurant" || role=="Rider","Select a restaurant or rider.");
            string field=role=="Restaurant"?"RestaurantID":"RiderID";
            db.Atomic(delegate {
                if(remove)Require(db.Query("SELECT OrderID FROM Orders WHERE "+field+"=@p0 AND Status<>'Delivered'",id).Count==0,
                    "Finish all active orders before removing this "+role.ToLowerInvariant()+".");
                db.Change("UPDATE Accounts SET Disabled=@p0, LoginVersion=LoginVersion+1 WHERE "+field+"=@p1 AND UserRole=@p2 AND Disabled=@p3",
                    remove?1:0,id,role,remove?0:1);
            });
        }
    }
}
