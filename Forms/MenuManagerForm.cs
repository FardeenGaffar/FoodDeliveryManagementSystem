using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.IO;
using System.Windows.Forms;

namespace KhabarBari
{
    public partial class MenuManagerForm : Form
    {
        public MenuManagerForm()
        {
            InitializeComponent();
        }

        private void RenderData()
        {
            var shop = App.Store.Shops().First(x => x.Num("RestaurantID")==App.ShopId);
            lblTitle.Text = shop["Name"];
            var previous = App.Current(gridMenu);
            gridMenu.Rows.Clear();
            foreach (Row item in App.Store.Menu(App.ShopId))
                gridMenu.Rows[gridMenu.Rows.Add(item["DishName"],item["Price"],item.Num("Available")==1 ? "Available":"Hidden")].Tag=item;
            if (previous!=null) App.RestoreRow(gridMenu,"MenuItemID",previous.Num("MenuItemID"));
            ShowSelection();
        }
        private void ShowSelection()
        {
            var row=App.Current(gridMenu);
            btnToggle.Enabled = row!=null;
            btnToggle.Text = row!=null && row.Num("Available")==1 ? "Hide dish" : "Make available";
        }

        private void btnNavKitchen_Click(object sender, EventArgs e)
        {
            App.Open(new KitchenForm());
        }

        private void btnNavMenuManager_Click(object sender, EventArgs e)
        {
            RenderData();
        }

        private void btnSwitch_Click(object sender, EventArgs e)
        {
            App.SignOut(true);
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

        private void gridMenu_SelectionChanged(object sender, EventArgs e)
        {
            ShowSelection();
        }

        private void btnToggle_Click(object sender, EventArgs e)
        {
            App.Store.Toggle(App.ShopId,App.Selected(gridMenu).Num("MenuItemID"));
            RenderData();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            App.Open(new KitchenForm());
        }

        private void btnAddDish_Click(object sender, EventArgs e)
        {
            App.Store.Dish(App.ShopId,txtDish.Text,(int)numPrice.Value);
            txtDish.Clear();
            RenderData();
        }

        private void MenuManagerForm_Load(object sender, EventArgs e)
        {
            Theme.Apply(this);
            lblIdentity.Text = App.Store.User["Email"];
            lblIdentity.Text = App.Store.User["ShopName"] + "    /    " + App.Store.User["Email"];
            refreshTimer.Start();
            RenderData();
        }
    }
}
