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
