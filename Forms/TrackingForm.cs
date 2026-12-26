using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.IO;
using System.Windows.Forms;

namespace KhabarBari
{
    public partial class TrackingForm : Form
    {
        public TrackingForm()
        {
            InitializeComponent();
        }

        private int lastRevision;

        private Row order;

        private void RenderData()
        {
            order = App.Store.Orders().First(o => o.Num("OrderID") == App.OrderId);
            var lines = App.Store.Lines(App.OrderId);
            lblTitle.Text = "Order #" + order["OrderID"];
            lblSubtitle.Text = order["Name"] + "    /    " + order["DeliveryAddress"];
            lblRider.Text = "Rider: " + App.Rider(order);
            lblLocation.Text = order["LastLocation"] == "" ? "Awaiting pickup" : "Last update: " + order["LastLocation"];
            lblStatus.Text = order["Status"] + "    /    Kitchen " + order["Progress"] + "%";
            progressKitchen.Value = order.Num("Progress");
            txtItems.Text = App.Summary(order);
            lblFee.Text = "Delivery fee     " + App.Money(order.Num("DeliveryFee"));
            lblDue.Text = "Cash on delivery     " + App.Money(App.Total(order,lines));
            MoveMarker();
        }

        private void MoveMarker()
        {
            if (order == null) return;
            lblMarker.Visible = order["Rider"] != "";
            Point[] path = { new Point(64,212), new Point(185,187), new Point(163,99), new Point(411,48) };
            double phase = order["Status"] == "Delivered" ? 3 : 0;
            if (order["Status"] == "On the way")
            {
                var pickup = DateTimeOffset.Parse(order["PickupAt"],System.Globalization.CultureInfo.InvariantCulture);
                phase = Math.Max(0, Math.Min(2.88, (DateTimeOffset.UtcNow - pickup).TotalSeconds/40));
            }
            int i = Math.Min(2, (int)phase);
            double x = path[i].X + (phase-i)*(path[i+1].X-path[i].X);
            double y = path[i].Y + (phase-i)*(path[i+1].Y-path[i].Y);
            lblMarker.Left = (int)(x * pnlMap.Width / 490) - lblMarker.Width/2;
            lblMarker.Top = (int)(y * pnlMap.Height / 290) - lblMarker.Height/2;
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
            int version = App.Store.Revision;
            if (lastRevision != version)
            {
                lastRevision = version;
                RenderData();
            }
            MoveMarker();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            App.Open(new MyOrdersForm());
        }

        private void TrackingForm_Load(object sender, EventArgs e)
        {
            Theme.Apply(this);
            lblIdentity.Text = App.Store.User["Email"];
            lblIdentity.Text = App.Store.User["CustomerName"] + "    /    " + App.Store.User["Address"];
            lastRevision = App.Store.Revision;
            refreshTimer.Start();
            RenderData();
        }
    }
}
