using System;
using System.Linq;
using System.Text;

namespace KhabarBari
{
    public static class Billing
    {
        public static string Create(Store store, int id)
        {
            if (store.Role != "Customer")
                throw new InvalidOperationException("Please sign in as a customer.");
            var order = store.Orders().SingleOrDefault(x => x.Num("OrderID") == id);
            if (order == null) throw new InvalidOperationException("Order not found.");
            var items = store.Lines(id);
            var bill = new StringBuilder();
            bill.AppendLine(Theme.Name + "  |  Order #" + id);
            bill.AppendLine(order["Name"]);
            bill.AppendLine("Ordered (UTC): " + order["OrderedAt"]);
            bill.AppendLine("Status: " + order["Status"]);
            bill.AppendLine("------------------------------------------------");
            long subtotal = 0;
            foreach (var row in items)
            {
                int qty = row.Num("Quantity"), price = row.Num("UnitPrice");
                long amount = (long)qty * price;
                subtotal += amount;
                bill.AppendLine(row["DishName"] + "  " + qty + " x " + App.Money(price) + " = " + App.Money(amount));
            }
            bill.AppendLine("------------------------------------------------");
            bill.AppendLine("Subtotal: " + App.Money(subtotal));
            bill.AppendLine("Delivery fee: " + App.Money(order.Num("DeliveryFee")));
            bill.AppendLine("Total: " + App.Money(subtotal + order.Num("DeliveryFee")));
            bill.AppendLine("Cash on delivery | Order summary only");
            return bill.ToString();
        }
    }
}
