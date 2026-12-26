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
        public MyOrdersForm()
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

        }

        private void btnNavBrowse_Click(object sender, EventArgs e)
        {
            App.Open(new BrowseForm());
        }

        private void btnNavMyOrders_Click(object sender, EventArgs e)
        {
            RenderData();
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
            lblIdentity.Text = App.Store.User["Email"];
            lblIdentity.Text = App.Store.User["CustomerName"] + "    /    " + App.Store.User["Address"];
            lastRevision = App.Store.Revision;
            refreshTimer.Start();
            RenderData();
        }
    }
}
