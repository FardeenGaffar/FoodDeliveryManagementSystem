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
