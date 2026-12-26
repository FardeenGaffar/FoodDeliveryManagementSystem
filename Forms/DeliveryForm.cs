using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.IO;
using System.Windows.Forms;

namespace KhabarBari
{
    public partial class DeliveryForm : Form
    {
        public DeliveryForm()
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
            bool moving = o["Status"] == "On the way";
            txtArea.Enabled = btnShare.Enabled = moving;
            txtArea.Clear();
            lblRider.Text = moving ? "Last update: " + o["LastLocation"] : "Rider: " + App.Rider(o);
            btnAction.Enabled = moving || o["Status"] == "Ready";
            btnAction.Text = moving ? "Mark delivered" : o["Status"] == "Ready" ? "Confirm pickup" :
                o["Status"] == "Delivered" ? "Delivered" : "Waiting for kitchen";
        }

        private void btnNavAvailable_Click(object sender, EventArgs e)
        {
            App.Open(new AvailableForm());
        }

        private void btnNavDelivery_Click(object sender, EventArgs e)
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
            if (txtArea.Focused || txtArea.TextLength > 0) return;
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

        private void btnShare_Click(object sender, EventArgs e)
        {
            App.Store.Location(App.Selected(gridOrders).Num("OrderID"), txtArea.Text);
            txtArea.Clear();
            RenderData();
        }

        private void btnAction_Click(object sender, EventArgs e)
        {
            var order = App.Selected(gridOrders);
            if (order["Status"] == "Ready") App.Store.Pickup(order.Num("OrderID"));
            else if (order["Status"] == "On the way") App.Store.Deliver(order.Num("OrderID"));
            RenderData();
        }

        private void DeliveryForm_Load(object sender, EventArgs e)
        {
            Theme.Apply(this);
            cmbStatus.SelectedIndex = 0;
            lblIdentity.Text = App.Store.User["Email"];
            lblIdentity.Text = App.Store.User["RiderName"] + "    /    " + App.Store.User["Email"];
            lastRevision = App.Store.Revision;
            refreshTimer.Start();
            RenderData();
        }
    }
}
