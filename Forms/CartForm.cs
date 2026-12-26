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
        public CartForm()
        {
            InitializeComponent();
        }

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
            RenderData();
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

        private void btnLess_Click(object sender, EventArgs e)
        {
            App.Store.Adjust(App.Selected(gridCart).Num("MenuItemID"), -1);
            RenderData();
        }

        private void btnMore_Click(object sender, EventArgs e)
        {
            App.Store.Adjust(App.Selected(gridCart).Num("MenuItemID"), 1);
            RenderData();
        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            App.Store.Adjust(App.Selected(gridCart).Num("MenuItemID"), -99);
            RenderData();
        }

        private void btnBrowse_Click(object sender, EventArgs e)
        {
            App.Open(new BrowseForm());
        }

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

        private void txtAddress_TextChanged(object sender, EventArgs e)
        {
            App.Address = AddressText();
        }

        private string AddressText()
        {
            string street = txtAddress.Text.Trim();
            string area = cmbZone.Text.Trim();
            return area.Length == 0 ? street : street + ", " + area + ", Dhaka";
        }

        private void AddressChanged(object sender, EventArgs e)
        {
            App.Address = AddressText();
        }

        private void CartForm_Load(object sender, EventArgs e)
        {
            Theme.Apply(this);
            lblIdentity.Text = App.Store.User["Email"];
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
