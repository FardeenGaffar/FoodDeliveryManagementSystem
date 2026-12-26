using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.IO;
using System.Windows.Forms;

namespace KhabarBari
{
    public partial class KitchenForm : Form
    {
        public KitchenForm()
        {
            InitializeComponent();
        }

        private int lastRevision;

        private void FilterChanged(object sender, EventArgs e)
        {
            if (Visible) RenderData();
        }
        private bool refreshing;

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
            int stage = o.Num("Progress");
            btnAction.Enabled = stage < 100;
            btnAction.Text = stage == 100 ? "Kitchen complete" : "Update to " + (stage+20) + "%";
        }

        private void btnNavKitchen_Click(object sender, EventArgs e)
        {
            RenderData();
        }

        private void btnNavMenuManager_Click(object sender, EventArgs e)
        {
            App.Open(new MenuManagerForm());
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
            int version = App.Store.Revision;
            if (lastRevision != version)
            {
                lastRevision = version;
                RenderData();
            }
        }

        private void gridOrders_SelectionChanged(object sender, EventArgs e)
        {
            if (!refreshing && !Disposing && !IsDisposed && App.Store.User != null && App.Context.MainForm == this) ShowTicket();
        }

        private void btnAction_Click(object sender, EventArgs e)
        {
            var order = App.Selected(gridOrders);
            App.Store.Cook(order.Num("OrderID"), order.Num("Progress"));
            RenderData();
        }

        private void KitchenForm_Load(object sender, EventArgs e)
        {
            Theme.Apply(this);
            cmbStatus.SelectedIndex = 0;
            lblIdentity.Text = App.Store.User["Email"];
            lblIdentity.Text = App.Store.User["ShopName"] + "    /    " + App.Store.User["Email"];
            lastRevision = App.Store.Revision;
            refreshTimer.Start();
            RenderData();
        }
    }
}
