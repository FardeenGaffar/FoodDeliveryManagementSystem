using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.IO;
using System.Windows.Forms;

namespace KhabarBari
{
    public partial class ArchiveForm : Form
    {
        public ArchiveForm()
        {
            InitializeComponent();
        }

        private void RenderData()
        {
            gridArchive.Rows.Clear();
            foreach (var o in App.Store.Orders(false,true))
                gridArchive.Rows[gridArchive.Rows.Add("Order","#"+o["OrderID"]+"  /  "+o["Name"],o["Customer"])].Tag=o;
            foreach (var a in App.Store.Accounts(true))
                gridArchive.Rows[gridArchive.Rows.Add(a["UserRole"],a["DisplayName"],a["Email"])].Tag=a;
            btnRestore.Enabled=gridArchive.Rows.Count>0;
            lblHint.Text=btnRestore.Enabled ? "Restored accounts keep their existing password." : "Nothing archived yet.";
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
            App.Open(new RidersForm());
        }

        private void btnNavAccount_Click(object sender, EventArgs e)
        {
            App.Open(new AccountForm());
        }

        private void btnNavArchive_Click(object sender, EventArgs e)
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

        private void btnRestore_Click(object sender, EventArgs e)
        {
            var record=App.Selected(gridArchive);
            if (record.ContainsKey("OrderID"))
                App.Store.ArchiveOrder(record.Num("OrderID"),false);
            else
                App.Store.Disable(record["UserRole"],record.Num(record["UserRole"]+"ID"),false);
            RenderData();
        }

        private void ArchiveForm_Load(object sender, EventArgs e)
        {
            Theme.Apply(this);
            lblIdentity.Text = App.Store.User["Email"];
            refreshTimer.Start();
            RenderData();
        }
    }
}
