using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.IO;
using System.Windows.Forms;

namespace KhabarBari
{
    public partial class RidersForm : Form
    {
        public RidersForm()
        {
            InitializeComponent();
        }

        private void RenderData()
        {
            gridList.Rows.Clear();
            foreach (var row in App.Store.Riders())
                gridList.Rows[gridList.Rows.Add(row["RiderID"],row["FullName"],row["Email"])].Tag=row;
        }

        private void btnNavOverview_Click(object sender, EventArgs e)
        {
            App.Open(new OverviewForm());
        }

        private void btnNavRestaurants_Click(object sender, EventArgs e)
        {
            App.Open(new RestaurantsForm());
        }

        private void btnNavRiders_Click(object sender, EventArgs e)
        {
            RenderData();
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

        private void btnRemove_Click(object sender, EventArgs e)
        {
            var row = App.Selected(gridList);
            if (!App.Confirm("Remove " + row["FullName"] + "? Restore access from Archive.")) return;
            App.Store.Disable("Rider",row.Num("RiderID"),true);
            RenderData();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            App.Store.Create("Rider", txtName.Text, txtEmail.Text, txtPassword.Text);
            txtName.Clear();
            txtEmail.Clear();
            txtPassword.Clear();
            RenderData();
        }

        private void RidersForm_Load(object sender, EventArgs e)
        {
            Theme.Apply(this);
            lblIdentity.Text = App.Store.User["Email"];
            refreshTimer.Start();
            RenderData();
        }
    }
}
