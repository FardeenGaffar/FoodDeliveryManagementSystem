using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.IO;
using System.Windows.Forms;

namespace KhabarBari
{
    public partial class OverviewForm : Form
    {
        public OverviewForm()
        {
            InitializeComponent();
        }

        private int lastRevision;

        private void FilterChanged(object sender, EventArgs e)
        {
            if (Visible) RenderData();
        }

        private void RenderData()
        {
            var orders = App.Store.Orders();
            lblCount0.Text = App.Store.Shops().Count.ToString();
            lblCount1.Text = App.Store.Riders().Count.ToString();
            lblCount2.Text = orders.Count(o=>o["Status"]!="Delivered").ToString();
            var old = App.Current(gridOrders);
            gridOrders.Rows.Clear();
            var shown = orders.Where(x => App.Matches(x, txtFind.Text, cmbStatus.Text)).ToList();
            foreach (var o in shown)
            {
                long amount = long.Parse(o["OrderTotal"]);
                gridOrders.Rows[gridOrders.Rows.Add("#"+o["OrderID"],o["Name"],o["Customer"],App.Rider(o),o["Status"],App.Money(amount))].Tag=o;
            }
            if (old!=null) App.RestoreRow(gridOrders,"OrderID",old.Num("OrderID"));
            lblRecent.Text = "Orders (" + gridOrders.Rows.Count + ")";
            lblHint.Text = "Total shown incl. fees: " + App.Money(shown.Sum(row => long.Parse(row["OrderTotal"])));
            ShowSelection();
        }
        private void ShowSelection()
        {
            var o=App.Current(gridOrders);
            btnRemove.Enabled=o!=null && o["Status"]=="Delivered";
        }

        private void btnNavOverview_Click(object sender, EventArgs e)
        {
            RenderData();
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
            int version = App.Store.Revision;
            if (lastRevision != version)
            {
                lastRevision = version;
                RenderData();
            }
        }

        private void gridOrders_SelectionChanged(object sender, EventArgs e)
        {
            ShowSelection();
        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            Row order = App.Selected(gridOrders);
            if (!App.Confirm("Archive order #" + order["OrderID"] + "? Customer history will remain.")) return;
            App.Store.ArchiveOrder(order.Num("OrderID"),true);
            RenderData();
        }

        private void OverviewForm_Load(object sender, EventArgs e)
        {
            Theme.Apply(this);
            cmbStatus.SelectedIndex = 0;
            lblIdentity.Text = App.Store.User["Email"];
            lastRevision = App.Store.Revision;
            refreshTimer.Start();
            RenderData();
        }
    }
}
