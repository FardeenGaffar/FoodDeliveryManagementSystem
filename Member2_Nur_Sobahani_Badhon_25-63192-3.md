# Member 2: NUR SOBAHANI BADHON (`25-63192-3`)

**Role:** Customer Workspace — Restaurant Discovery, Menu Selection, Multi-Restaurant Split Checkout, Order History & Billing  
**Contribution Share:** 25%  

## Assigned Files (6 Files)
- `Forms/BrowseForm.cs` — Dhaka restaurant browsing, area/cuisine/dish filtering & pagination
- `Forms/MenuForm.cs` — Restaurant menu view, quantity selector & live cart subtotal
- `Forms/CartForm.cs` — Multi-restaurant cart calculations, Dhaka area picker & atomic split checkout
- `Forms/MyOrdersForm.cs` — Split order history, live polling & itemized bill export
- `Billing.cs` — Plain-text itemized receipt generator
- `DhakaAreas.cs` — Dhaka delivery area autocomplete directory

---

## `Forms/BrowseForm.cs`
```csharp
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.IO;
using System.Windows.Forms;

namespace KhabarBari
{
    public partial class BrowseForm : Form
    {
        public BrowseForm() { InitializeComponent(); }
        private int page;
        private List<Row> restaurants = new List<Row>();
        private List<Row> displayed = new List<Row>();
        private Dictionary<int,string> searchIndex = new Dictionary<int,string>();
        private Image[] food;

        private void ReadShops()
        {
            if (food == null)
                food = new Image[] {picShop1.Image,picShop2.Image,picShop3.Image,picShop4.Image,picShop5.Image,picShop6.Image};
            restaurants = App.Store.Shops();
            searchIndex.Clear();
            foreach (var r in restaurants)
            {
                int id = r.Num("RestaurantID");
                searchIndex[id] = r["Area"] + " Dhaka " + r["Name"] + " " + r["Cuisine"] + " " +
                    string.Join(" ", App.Store.Menu(id).Select(d => d["DishName"]));
            }
            page = 0;
            cmbFilter.Items.Clear();
            cmbFilter.Items.Add("All Dhaka");
            foreach (var area in restaurants.Select(r => r["Area"]).Distinct(StringComparer.OrdinalIgnoreCase).OrderBy(a=>a))
                cmbFilter.Items.Add(area);
            cmbFilter.SelectedIndex = 0;
            cmbCuisine.Items.Clear();
            cmbCuisine.Items.Add("All cuisines");
            foreach (var cuisine in restaurants.Select(r => r["Cuisine"]).Distinct())
                cmbCuisine.Items.Add(cuisine);
            cmbCuisine.SelectedIndex = 0;
        }

        private void RenderData()
        {
            var result = restaurants.Where(r => (cmbFilter.SelectedIndex <= 0 || string.Equals(r["Area"], cmbFilter.Text, StringComparison.OrdinalIgnoreCase)) && (cmbCuisine.SelectedIndex <= 0 || r["Cuisine"] == cmbCuisine.Text) &&
                searchIndex[r.Num("RestaurantID")].IndexOf(txtSearch.Text.Trim(), StringComparison.OrdinalIgnoreCase) >= 0).ToList();
            int pages = Math.Max(1, (result.Count + 5) / 6);
            page = Math.Min(page, pages - 1);
            displayed = result.Skip(page * 6).Take(6).ToList();
            btnPrevious.Enabled = page > 0;
            btnNext.Enabled = page + 1 < pages;
            lblPage.Text = result.Count == 0 ? "No matches. Try another search." :
                "Page " + (page+1) + " of " + pages + "     /     Cart: " + App.Store.Cart.Values.Sum() + " items";
            ShowShop(0,pnlShop1,picShop1,lblShop1,lblInfo1);
            ShowShop(1,pnlShop2,picShop2,lblShop2,lblInfo2);
            ShowShop(2,pnlShop3,picShop3,lblShop3,lblInfo3);
            ShowShop(3,pnlShop4,picShop4,lblShop4,lblInfo4);
            ShowShop(4,pnlShop5,picShop5,lblShop5,lblInfo5);
            ShowShop(5,pnlShop6,picShop6,lblShop6,lblInfo6);
        }

        private void ShowShop(int index,Panel card,PictureBox photo,Label name,Label info)
        {
            card.Visible = index < displayed.Count;
            if (index >= displayed.Count) return;
            var r = displayed[index];
            int id = r.Num("RestaurantID");
            name.Text = r["Name"];
            info.Text = r["Area"] + "  •  " + r["Cuisine"] + "  •  " + r["Minutes"] + "–" + (r.Num("Minutes")+10) + " min";
            string cuisine = r["Cuisine"].ToLowerInvariant();
            int picture = cuisine.Contains("burger") ? 0 : cuisine.Contains("pizza") ? 2 :
                cuisine.Contains("asian") || cuisine.Contains("noodle") ? 3 :
                cuisine.Contains("salad") ? 4 : cuisine.Contains("dessert") ? 5 : 1;
            photo.Image = food[id <= 6 ? id-1 : picture];
            if (id > 6) photo.BackColor = Theme.Secondary;
        }

        private void btnNavBrowse_Click(object sender, EventArgs e) { ReadShops(); }
        private void btnNavMyOrders_Click(object sender, EventArgs e) { App.Open(new MyOrdersForm()); }
        private void btnNavCart_Click(object sender, EventArgs e) { App.Open(new CartForm()); }
        private void btnLogout_Click(object sender, EventArgs e) { App.SignOut(); }
        private void btnRefresh_Click(object sender, EventArgs e) { ReadShops(); }
        private void refreshTimer_Tick(object sender, EventArgs e)
        {
            if (!Visible || !Enabled) return;
            if (!App.Store.SessionValid()) { refreshTimer.Stop(); App.SignOut(); return; }
        }
        private void txtSearch_TextChanged(object sender, EventArgs e) { page = 0; RenderData(); }
        private void cmbCuisine_SelectedIndexChanged(object sender, EventArgs e) { page = 0; RenderData(); }
        private void btnPrevious_Click(object sender, EventArgs e) { if (page > 0) page--; RenderData(); }
        private void btnNext_Click(object sender, EventArgs e) { page++; RenderData(); }
        private void btnMenu1_Click(object sender, EventArgs e) { App.ShopId = displayed[0].Num("RestaurantID"); App.Open(new MenuForm()); }
        private void btnMenu2_Click(object sender, EventArgs e) { App.ShopId = displayed[1].Num("RestaurantID"); App.Open(new MenuForm()); }
        private void btnMenu3_Click(object sender, EventArgs e) { App.ShopId = displayed[2].Num("RestaurantID"); App.Open(new MenuForm()); }
        private void btnMenu4_Click(object sender, EventArgs e) { App.ShopId = displayed[3].Num("RestaurantID"); App.Open(new MenuForm()); }
        private void btnMenu5_Click(object sender, EventArgs e) { App.ShopId = displayed[4].Num("RestaurantID"); App.Open(new MenuForm()); }
        private void btnMenu6_Click(object sender, EventArgs e) { App.ShopId = displayed[5].Num("RestaurantID"); App.Open(new MenuForm()); }
        private void BrowseForm_Load(object sender, EventArgs e)
        {
            Theme.Apply(this);
            lblIdentity.Text = App.Store.User["CustomerName"] + "    /    " + App.Store.User["Address"];
            refreshTimer.Start();
            ReadShops();
        }
    }
}
```

## `Forms/MenuForm.cs`
```csharp
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.IO;
using System.Windows.Forms;

namespace KhabarBari
{
    public partial class MenuForm : Form
    {
        public MenuForm() { InitializeComponent(); }
        private void RenderData()
        {
            var s = App.Store.Shops().FirstOrDefault(x => x.Num("RestaurantID") == App.ShopId);
            gridMenu.Rows.Clear();
            if (s == null) { lblTitle.Text = "Restaurant unavailable"; return; }
            lblTitle.Text = s["Name"];
            lblSubtitle.Text = s["Area"] + "   /   " + s["Cuisine"] + "   /   " + s["Minutes"] + " min   /   Tk 50 delivery";
            foreach (var d in App.Store.Menu(App.ShopId))
                gridMenu.Rows[gridMenu.Rows.Add(d["DishName"],d["Price"])].Tag = d;
            btnAdd.Enabled = gridMenu.Rows.Count > 0;
            lblList.Text = btnAdd.Enabled ? "Menu" : "No dishes available";
            ShowCart();
        }
        private void ShowCart()
        {
            var items = App.Store.Basket();
            txtCart.Text = items.Count == 0 ? "Your cart is empty." :
                string.Join(Environment.NewLine + Environment.NewLine, items.Select(d =>
                App.Store.Cart[d.Num("MenuItemID")] + " × " + d["DishName"] + "   /   " + d["Name"]));
            lblSubtotal.Text = "Subtotal     " + App.Money(App.CartSubtotal(items));
        }
        private void btnNavBrowse_Click(object sender, EventArgs e) { App.Open(new BrowseForm()); }
        private void btnNavMyOrders_Click(object sender, EventArgs e) { App.Open(new MyOrdersForm()); }
        private void btnNavCart_Click(object sender, EventArgs e) { App.Open(new CartForm()); }
        private void btnLogout_Click(object sender, EventArgs e) { App.SignOut(); }
        private void btnRefresh_Click(object sender, EventArgs e) { RenderData(); }
        private void refreshTimer_Tick(object sender, EventArgs e)
        {
            if (!Visible || !Enabled) return;
            if (!App.Store.SessionValid()) { refreshTimer.Stop(); App.SignOut(); return; }
        }
        private void btnAdd_Click(object sender, EventArgs e)
        {
            var item = App.Selected(gridMenu);
            App.Store.Adjust(item.Num("MenuItemID"), (int)numQuantity.Value);
            ShowCart();
        }
        private void btnBack_Click(object sender, EventArgs e) { App.Open(new BrowseForm()); }
        private void btnReview_Click(object sender, EventArgs e) { App.Open(new CartForm()); }
        private void MenuForm_Load(object sender, EventArgs e)
        {
            Theme.Apply(this);
            lblIdentity.Text = App.Store.User["CustomerName"] + "    /    " + App.Store.User["Address"];
            refreshTimer.Start();
            RenderData();
        }
    }
}
```

## `Forms/CartForm.cs`
```csharp
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.IO;
using System.Windows.Forms;

namespace KhabarBari
{
    public partial class CartForm : Form
    {
        public CartForm() { InitializeComponent(); }
        private void RenderData()
        {
            Row old = App.Current(gridCart);
            var rows = App.Store.Basket();
            gridCart.Rows.Clear();
            foreach (var d in rows)
            {
                int quantity = App.Store.Cart[d.Num("MenuItemID")];
                string dish = d.Num("Available")==1 ? d["DishName"] : "Unavailable • remove";
                gridCart.Rows[gridCart.Rows.Add(d["Name"],dish,quantity,quantity*d.Num("Price"))].Tag=d;
            }
            if (old != null) App.RestoreRow(gridCart,"MenuItemID",old.Num("MenuItemID"));
            int count = rows.Select(x=>x.Num("RestaurantID")).Distinct().Count();
            long subtotal = App.CartSubtotal(rows);
            int fee = count * Store.Fee;
            lblSubtotal.Text = "Subtotal    " + App.Money(subtotal);
            lblDelivery.Text = "Delivery × " + count + "    " + App.Money(fee);
            lblTotal.Text = "Total    " + App.Money(subtotal + fee);
            btnPlace.Enabled = rows.Count > 0 && rows.All(x=>x.Num("Available")==1);
            lblList.Text = rows.Count==0 ? "Your cart is empty" : "Items in your cart";
        }
        private void btnNavBrowse_Click(object sender, EventArgs e) { App.Open(new BrowseForm()); }
        private void btnNavMyOrders_Click(object sender, EventArgs e) { App.Open(new MyOrdersForm()); }
        private void btnNavCart_Click(object sender, EventArgs e) { RenderData(); }
        private void btnLogout_Click(object sender, EventArgs e) { App.SignOut(); }
        private void btnRefresh_Click(object sender, EventArgs e) { RenderData(); }
        private void refreshTimer_Tick(object sender, EventArgs e)
        {
            if (!Visible || !Enabled) return;
            if (!App.Store.SessionValid()) { refreshTimer.Stop(); App.SignOut(); return; }
        }
        private void btnLess_Click(object sender, EventArgs e) { App.Store.Adjust(App.Selected(gridCart).Num("MenuItemID"), -1); RenderData(); }
        private void btnMore_Click(object sender, EventArgs e) { App.Store.Adjust(App.Selected(gridCart).Num("MenuItemID"), 1); RenderData(); }
        private void btnRemove_Click(object sender, EventArgs e) { App.Store.Adjust(App.Selected(gridCart).Num("MenuItemID"), -99); RenderData(); }
        private void btnBrowse_Click(object sender, EventArgs e) { App.Open(new BrowseForm()); }
        private void btnPlace_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtAddress.Text) || string.IsNullOrWhiteSpace(cmbZone.Text))
            {
                MessageBox.Show("Enter a street address and a delivery area in Dhaka.", Theme.Name);
                return;
            }
            App.Address = AddressText();
            App.Store.Checkout(App.Address);
            App.Open(new MyOrdersForm());
        }
        private void txtAddress_TextChanged(object sender, EventArgs e) { App.Address = AddressText(); }
        private string AddressText()
        {
            string street = txtAddress.Text.Trim();
            string area = cmbZone.Text.Trim();
            return area.Length == 0 ? street : street + ", " + area + ", Dhaka";
        }
        private void AddressChanged(object sender, EventArgs e) { App.Address = AddressText(); }
        private void CartForm_Load(object sender, EventArgs e)
        {
            Theme.Apply(this);
            lblIdentity.Text = App.Store.User["CustomerName"] + "    /    " + App.Store.User["Address"];
            refreshTimer.Start();
            string original = App.Address ?? "";
            DhakaAreas.Prepare(cmbZone);
            string[] parts = original.Split(',');
            if (parts.Length >= 3 && parts.Last().Trim().Equals("Dhaka",StringComparison.OrdinalIgnoreCase))
            {
                txtAddress.Text = string.Join(",", parts.Take(parts.Length - 2)).Trim();
                cmbZone.Text = parts[parts.Length - 2].Trim();
            }
            else txtAddress.Text = original;
            RenderData();
        }
    }
}
```

## `Forms/MyOrdersForm.cs`
```csharp
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.IO;
using System.Windows.Forms;

namespace KhabarBari
{
    public partial class MyOrdersForm : Form
    {
        public MyOrdersForm() { InitializeComponent(); }
        private int lastRevision;
        private bool refreshing;
        private void FilterChanged(object sender, EventArgs e) { if (Visible) RenderData(); }
        private void RenderData()
        {
            refreshing = true;
            try { App.FillOrders(gridOrders, false, txtFind.Text, cmbStatus.Text); }
            finally { refreshing = false; }
            ShowTicket();
        }
        private void ShowTicket()
        {
            Row o = App.Current(gridOrders);
            pnlDetails.Visible = o != null;
            lblList.Text = o == null ? "No orders found" : "Orders (" + gridOrders.Rows.Count + ")";
            if (o == null) return;
            lblDetails.Text = "Order #" + o["OrderID"];
            lblStatus.ForeColor = o.Num("Progress") == 100 ? Theme.Success : Theme.Primary;
            lblStatus.Text = o["Status"] + "    /    " + o["Progress"] + "%";
            progressKitchen.Value = o.Num("Progress");
            txtItems.Text = App.Summary(o);
            lblAddress.Text = o["DeliveryAddress"];
            lblRider.Text = "Rider: " + App.Rider(o);
        }
        private void btnNavBrowse_Click(object sender, EventArgs e) { App.Open(new BrowseForm()); }
        private void btnNavMyOrders_Click(object sender, EventArgs e) { RenderData(); }
        private void btnNavCart_Click(object sender, EventArgs e) { App.Open(new CartForm()); }
        private void btnLogout_Click(object sender, EventArgs e) { App.SignOut(); }
        private void btnRefresh_Click(object sender, EventArgs e) { RenderData(); }
        private void refreshTimer_Tick(object sender, EventArgs e)
        {
            if (!Visible || !Enabled) return;
            if (!App.Store.SessionValid()) { refreshTimer.Stop(); App.SignOut(); return; }
            int version = App.Store.Revision;
            if (lastRevision != version) { lastRevision = version; RenderData(); }
        }
        private void gridOrders_SelectionChanged(object sender, EventArgs e)
        {
            if (!refreshing && !Disposing && !IsDisposed && App.Store.User != null && App.Context.MainForm == this) ShowTicket();
        }
        private void btnBill_Click(object sender, EventArgs e)
        {
            var id = App.Selected(gridOrders).Num("OrderID");
            string bill = Billing.Create(App.Store, id);
            saveBill.FileName = "KhabarBari-Order-" + id + ".txt";
            if (saveBill.ShowDialog(this) == DialogResult.OK)
                File.WriteAllText(saveBill.FileName, bill, System.Text.Encoding.UTF8);
        }
        private void btnAction_Click(object sender, EventArgs e)
        {
            App.OrderId = App.Selected(gridOrders).Num("OrderID");
            App.Open(new TrackingForm());
        }
        private void MyOrdersForm_Load(object sender, EventArgs e)
        {
            Theme.Apply(this);
            cmbStatus.SelectedIndex = 0;
            lblIdentity.Text = App.Store.User["CustomerName"] + "    /    " + App.Store.User["Address"];
            lastRevision = App.Store.Revision;
            refreshTimer.Start();
            RenderData();
        }
    }
}
```

## `Billing.cs`
```csharp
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
```

## `DhakaAreas.cs`
```csharp
using System;
using System.Windows.Forms;

namespace KhabarBari
{
    internal static class DhakaAreas
    {
        internal static readonly string[] Names = {
            "Adabor", "Aftabnagar", "Agargaon", "Airport", "Arambagh",
            "Azampur", "Azimpur", "Badda", "Banani", "Banani DOHS",
            "Banasree", "Banglamotor", "Bangshal", "Baridhara", "Baridhara DOHS",
            "Basabo", "Bashundhara R/A", "Bijoy Sarani", "Cantonment", "Chankharpul",
            "Chawkbazar", "Dakshinkhan", "Dania", "Demra", "Dhanmondi",
            "Dholairpar", "Diabari", "Elephant Road", "Eskaton", "Farmgate",
            "Gabtoli", "Gandaria", "Gopibag", "Green Road", "Gulistan",
            "Gulshan", "Gulshan 1", "Gulshan 2", "Hazaribagh", "Ibrahimpur",
            "Jatrabari", "Jhigatola", "Jurain", "Kafrul", "Kakrail",
            "Kalabagan", "Kallyanpur", "Kamalapur", "Kamrangirchar", "Karwan Bazar",
            "Kathalbagan", "Khilgaon", "Khilkhet", "Kotwali", "Kuril",
            "Lalbagh", "Lalmatia", "Malibagh", "Manda", "Manik Mia Avenue",
            "Matuail", "Merul Badda", "Mirpur", "Mirpur 1", "Mirpur 10",
            "Mirpur 11", "Mirpur 12", "Mirpur 13", "Mirpur 14", "Mirpur 2",
            "Mirpur 6", "Mirpur 7", "Mirpur DOHS", "Moghbazar", "Mohakhali",
            "Mohakhali DOHS", "Mohammadpur", "Motijheel", "Mugda", "Nakhalpara",
            "Nawabpur", "New Market", "Niketan", "Nikunja", "Nilkhet",
            "Old Dhaka", "Pallabi", "Paltan", "Panthapath", "Paribagh",
            "Postogola", "Purana Paltan", "Ramna", "Rampura", "Rayer Bazar",
            "Rupnagar", "Sabujbagh", "Sadarghat", "Satarkul", "Science Lab",
            "Segunbagicha", "Shahbagh", "Shahjadpur", "Shahjahanpur", "Shantibagh",
            "Shantinagar", "Shekhertek", "Sher-e-Bangla Nagar", "Shewrapara", "Shyamoli",
            "Shyampur", "Siddheswari", "Sutrapur", "Taltola", "Tejgaon",
            "Tejkunipara", "Tikatuli", "Turag", "Uttar Khan", "Uttara",
            "Wari",
        };

        internal static void Prepare(ComboBox box)
        {
            box.Items.AddRange(Names);
            box.AutoCompleteSource = AutoCompleteSource.ListItems;
            box.AutoCompleteMode = AutoCompleteMode.Suggest;
            box.MaxDropDownItems = 10;
        }
    }
}
```
