using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.IO;
using System.Windows.Forms;

namespace KhabarBari
{
    public partial class RestaurantsForm : Form
    {
        public RestaurantsForm()
        {
            InitializeComponent();
        }

        private void RenderData()
        {
            gridList.Rows.Clear();
            foreach (var row in App.Store.Shops())
                gridList.Rows[gridList.Rows.Add(row["RestaurantID"], row["Name"] + " / " + row["Area"], row["Cuisine"], row["Minutes"])].Tag=row;
        }

        private void btnNavOverview_Click(object sender, EventArgs e)
        {
            App.Open(new OverviewForm());
        }

        private void btnNavRestaurants_Click(object sender, EventArgs e)
        {
            RenderData();
        }

        private void btnNavRiders_Click(object sender, EventArgs e)
        {
            App.Open(new RidersForm());
        }

        private void btnNavAccount_Click(object sender, EventArgs e)
        {
            App.Open(new AccountForm());
        }

        private void btnNavArchive_Click(object sender, EventArgs e)
        {
            App.Open(new ArchiveForm());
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

        private void btnEdit_Click(object sender, EventArgs e)
        {
            App.ShopId = App.Selected(gridList).Num("RestaurantID");
            App.Open(new EditMenuForm());
        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            var row = App.Selected(gridList);
            if (!App.Confirm("Remove " + row["Name"] + "? Restore access from Archive.")) return;
            App.Store.Disable("Restaurant",row.Num("RestaurantID"),true);
            RenderData();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            App.Store.Create("Restaurant", txtName.Text, txtEmail.Text, txtPassword.Text, txtCuisine.Text, (int)numMinutes.Value, txtArea.Text);
            txtArea.Text = "Dhaka";
            txtName.Clear();
            txtEmail.Clear();
            txtPassword.Clear();
            txtCuisine.Clear();
            RenderData();
        }

        private void RestaurantsForm_Load(object sender, EventArgs e)
        {
            Theme.Apply(this);
            DhakaAreas.Prepare(txtArea);
            lblIdentity.Text = App.Store.User["Email"];
            refreshTimer.Start();
            RenderData();
        }
    }
}
