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
        public MenuForm()
        {
            InitializeComponent();
        }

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

        private void btnNavBrowse_Click(object sender, EventArgs e)
        {
            App.Open(new BrowseForm());
        }

        private void btnNavMyOrders_Click(object sender, EventArgs e)
        {
            App.Open(new MyOrdersForm());
        }

        private void btnNavCart_Click(object sender, EventArgs e)
        {
            App.Open(new CartForm());
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            App.SignOut();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            RenderData();
        }

        private void refreshTimer_Tick(object sender, EventArgs e)
        {
            if (!Visible || !Enabled) return;
            if (!App.Store.SessionValid())
            {
                refreshTimer.Stop();
                App.SignOut();
                return;
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            var item = App.Selected(gridMenu);
            App.Store.Adjust(item.Num("MenuItemID"), (int)numQuantity.Value);
            ShowCart();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            App.Open(new BrowseForm());
        }

        private void btnReview_Click(object sender, EventArgs e)
        {
            App.Open(new CartForm());
        }

        private void MenuForm_Load(object sender, EventArgs e)
        {
            Theme.Apply(this);
            lblIdentity.Text = App.Store.User["Email"];
            lblIdentity.Text = App.Store.User["CustomerName"] + "    /    " + App.Store.User["Address"];
            refreshTimer.Start();
            RenderData();
        }
    }
}
