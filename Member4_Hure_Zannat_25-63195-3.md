# Member 4: HURE ZANNAT (`25-63195-3`)

**Role:** Rider Fulfillment & Customer Live Tracking — Order Claiming, Pickup Guards, Location Updates, Delivery Confirmation & Map Tracking  
**Contribution Share:** 25%  

## Assigned Files (3 Files)
- `Forms/AvailableForm.cs` — Unassigned order queue & atomic rider claim
- `Forms/DeliveryForm.cs` — Active deliveries, Ready-status pickup guard, location sharing & delivery confirmation
- `Forms/TrackingForm.cs` — Live customer tracking with `AppState.Revision` polling & elapsed-time route animation

---

## `Forms/AvailableForm.cs`
```csharp
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.IO;
using System.Windows.Forms;

namespace KhabarBari
{
    public partial class AvailableForm : Form
    {
        public AvailableForm() { InitializeComponent(); }
        private int lastRevision;
        private bool refreshing;
        private void FilterChanged(object sender, EventArgs e) { if (Visible) RenderData(); }
        private void RenderData()
        {
            refreshing = true;
            try { App.FillOrders(gridOrders, true, txtFind.Text, cmbStatus.Text); }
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
        private void btnNavAvailable_Click(object sender, EventArgs e) { RenderData(); }
        private void btnNavDelivery_Click(object sender, EventArgs e) { App.Open(new DeliveryForm()); }
        private void btnLogout_Click(object sender, EventArgs e) { App.SignOut(); }
        private void btnRefresh_Click(object sender, EventArgs e) { RenderData(); }
        private void refreshTimer_Tick(object sender, EventArgs e)
        {
            if (!Visible || !Enabled) return;
            if (!App.Store.SessionValid()) { refreshTimer.Stop(); App.SignOut(); return; }
            int version = App.Store.Revision;
            if (lastRevision != version) { lastRevision = version; RenderData(); }
        }
        private void gridOrders_SelectionChanged(object sender, EventArgs e)
        {
            if (!refreshing && !Disposing && !IsDisposed && App.Store.User != null && App.Context.MainForm == this) ShowTicket();
        }
        private void btnAction_Click(object sender, EventArgs e)
        {
            App.Store.Accept(App.Selected(gridOrders).Num("OrderID"));
            App.Open(new DeliveryForm());
        }
        private void AvailableForm_Load(object sender, EventArgs e)
        {
            Theme.Apply(this);
            cmbStatus.SelectedIndex = 0;
            lblIdentity.Text = App.Store.User["RiderName"] + "    /    " + App.Store.User["Email"];
            lastRevision = App.Store.Revision;
            refreshTimer.Start();
            RenderData();
        }
    }
}
```

## `Forms/DeliveryForm.cs`
```csharp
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
        public DeliveryForm() { InitializeComponent(); }
        private int lastRevision;
        private bool refreshing;
        private void FilterChanged(object sender, EventArgs e) { if (Visible) RenderData(); }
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
            bool moving = o["Status"] == "On the way";
            txtArea.Enabled = btnShare.Enabled = moving;
            txtArea.Clear();
            lblRider.Text = moving ? "Last update: " + o["LastLocation"] : "Rider: " + App.Rider(o);
            btnAction.Enabled = moving || o["Status"] == "Ready";
            btnAction.Text = moving ? "Mark delivered" : o["Status"] == "Ready" ? "Confirm pickup" :
                o["Status"] == "Delivered" ? "Delivered" : "Waiting for kitchen";
        }
        private void btnNavAvailable_Click(object sender, EventArgs e) { App.Open(new AvailableForm()); }
        private void btnNavDelivery_Click(object sender, EventArgs e) { RenderData(); }
        private void btnLogout_Click(object sender, EventArgs e) { App.SignOut(); }
        private void btnRefresh_Click(object sender, EventArgs e) { RenderData(); }
        private void refreshTimer_Tick(object sender, EventArgs e)
        {
            if (!Visible || !Enabled) return;
            if (!App.Store.SessionValid()) { refreshTimer.Stop(); App.SignOut(); return; }
            if (txtArea.Focused || txtArea.TextLength > 0) return;
            int version = App.Store.Revision;
            if (lastRevision != version) { lastRevision = version; RenderData(); }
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
            lblIdentity.Text = App.Store.User["RiderName"] + "    /    " + App.Store.User["Email"];
            lastRevision = App.Store.Revision;
            refreshTimer.Start();
            RenderData();
        }
    }
}
```

## `Forms/TrackingForm.cs`
```csharp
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
        public TrackingForm() { InitializeComponent(); }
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
        private void btnNavBrowse_Click(object sender, EventArgs e) { App.Open(new BrowseForm()); }
        private void btnNavMyOrders_Click(object sender, EventArgs e) { App.Open(new MyOrdersForm()); }
        private void btnNavCart_Click(object sender, EventArgs e) { App.Open(new CartForm()); }
        private void btnLogout_Click(object sender, EventArgs e) { App.SignOut(); }
        private void btnRefresh_Click(object sender, EventArgs e) { RenderData(); }
        private void refreshTimer_Tick(object sender, EventArgs e)
        {
            if (!Visible || !Enabled) return;
            if (!App.Store.SessionValid()) { refreshTimer.Stop(); App.SignOut(); return; }
            int version = App.Store.Revision;
            if (lastRevision != version) { lastRevision = version; RenderData(); }
            MoveMarker();
        }
        private void btnBack_Click(object sender, EventArgs e) { App.Open(new MyOrdersForm()); }
        private void TrackingForm_Load(object sender, EventArgs e)
        {
            Theme.Apply(this);
            lblIdentity.Text = App.Store.User["CustomerName"] + "    /    " + App.Store.User["Address"];
            lastRevision = App.Store.Revision;
            refreshTimer.Start();
            RenderData();
        }
    }
}
```
