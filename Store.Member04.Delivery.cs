using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Net.Mail;

namespace KhabarBari
{
    public sealed partial class Store
    {
        public void Accept(int id)
        {
            Only("Rider");
            db.Atomic(()=>db.Change("UPDATE Orders SET RiderID=@p0 WHERE OrderID=@p1 AND RiderID IS NULL AND EXISTS (SELECT 1 FROM Accounts WHERE RiderID=@p0 AND Disabled=0)",User.Num("RiderID"),id));
        }
        public void Pickup(int id)
        {
            Only("Rider");
            db.Atomic(()=>db.Change("UPDATE Orders SET Status='On the way',PickupAt=@p0,LastLocation='Picked up' WHERE OrderID=@p1 AND RiderID=@p2 AND Status='Ready'",Stamp(),id,User.Num("RiderID")));
        }
        public void Location(int id,string location)
        {
            Only("Rider");location=location.Trim();
            Require(location.Length>0 && location.Length<=200,"Enter your current area.");
            db.Atomic(()=>db.Change("UPDATE Orders SET LastLocation=@p0 WHERE OrderID=@p1 AND RiderID=@p2 AND Status='On the way'",location,id,User.Num("RiderID")));
        }
        public void Deliver(int id)
        {
            Only("Rider");
            db.Atomic(()=>db.Change("UPDATE Orders SET Status='Delivered',LastLocation='Delivered' WHERE OrderID=@p0 AND RiderID=@p1 AND Status='On the way'",id,User.Num("RiderID")));
        }

        public void ArchiveOrder(int id,bool archive)
        {
            Only("Admin");
            db.Atomic(()=>db.Change("UPDATE Orders SET Archived=@p0 WHERE OrderID=@p1 AND Status='Delivered' AND Archived=@p2",archive?1:0,id,archive?0:1));
        }
    }
}
