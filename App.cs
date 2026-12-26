using System;
using System.Linq;
using System.Windows.Forms;
using System.Collections.Generic;

namespace KhabarBari
{
    // Navigation and shared state. Each screen owns its designer and event handlers.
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
