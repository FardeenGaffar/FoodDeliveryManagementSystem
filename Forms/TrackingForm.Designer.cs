namespace KhabarBari
{
    partial class TrackingForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(TrackingForm));
            this.pnlSidebar = new System.Windows.Forms.Panel();
            this.lblBrand = new System.Windows.Forms.Label();
            this.pnlAccent = new System.Windows.Forms.Panel();
            this.lblWorkspace = new System.Windows.Forms.Label();
            this.lblRole = new System.Windows.Forms.Label();
            this.btnNavBrowse = new System.Windows.Forms.Button();
            this.btnNavMyOrders = new System.Windows.Forms.Button();
            this.btnNavCart = new System.Windows.Forms.Button();
            this.btnLogout = new System.Windows.Forms.Button();
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblHeader = new System.Windows.Forms.Label();
            this.lblIdentity = new System.Windows.Forms.Label();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblSubtitle = new System.Windows.Forms.Label();
            this.refreshTimer = new System.Windows.Forms.Timer(this.components);
            this.pnlList = new System.Windows.Forms.Panel();
            this.pnlDetails = new System.Windows.Forms.Panel();
            this.lblList = new System.Windows.Forms.Label();
            this.lblDetails = new System.Windows.Forms.Label();
            this.lblGps = new System.Windows.Forms.Label();
            this.pnlMap = new System.Windows.Forms.Panel();
            this.lblMarker = new System.Windows.Forms.Label();
            this.lblRider = new System.Windows.Forms.Label();
            this.lblLocation = new System.Windows.Forms.Label();
            this.lblStatus = new System.Windows.Forms.Label();
            this.progressKitchen = new System.Windows.Forms.ProgressBar();
            this.txtItems = new System.Windows.Forms.TextBox();
            this.lblFee = new System.Windows.Forms.Label();
            this.lblDue = new System.Windows.Forms.Label();
            this.btnBack = new System.Windows.Forms.Button();
            this.pnlSidebar.SuspendLayout();
            this.pnlAccent.SuspendLayout();
            this.pnlHeader.SuspendLayout();
            this.pnlList.SuspendLayout();
            this.pnlDetails.SuspendLayout();
            this.pnlMap.SuspendLayout();
            this.picLogo = new System.Windows.Forms.PictureBox();
            this.SuspendLayout();
            //
            // pnlSidebar
            //
            this.pnlSidebar.Location = new System.Drawing.Point(0, 0);
            this.pnlSidebar.Size = new System.Drawing.Size(192, 690);
            this.pnlSidebar.TabIndex = 0;
            this.pnlSidebar.BackColor = System.Drawing.Color.FromArgb(183, 50, 61);
            this.pnlSidebar.Name = "pnlSidebar";
            this.pnlSidebar.Controls.Add(this.lblBrand);
            this.pnlSidebar.Controls.Add(this.pnlAccent);
            this.pnlSidebar.Controls.Add(this.lblWorkspace);
            this.pnlSidebar.Controls.Add(this.lblRole);
            this.pnlSidebar.Controls.Add(this.btnNavBrowse);
            this.pnlSidebar.Controls.Add(this.btnNavMyOrders);
            this.pnlSidebar.Controls.Add(this.btnNavCart);
            this.pnlSidebar.Controls.Add(this.btnLogout);
            //
            // lblBrand
            //
            this.lblBrand.Location = new System.Drawing.Point(58, 15);
            this.lblBrand.Size = new System.Drawing.Size(132, 52);
            this.lblBrand.TabIndex = 1;
            this.lblBrand.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.lblBrand.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.lblBrand.Text = "KhabarBari";
            this.lblBrand.Name = "lblBrand";
            this.lblBrand.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblBrand.AutoEllipsis = true;
            this.lblBrand.UseMnemonic = false;
            //
            // pnlAccent
            //
            this.pnlAccent.Location = new System.Drawing.Point(17, 79);
            this.pnlAccent.Size = new System.Drawing.Size(158, 2);
            this.pnlAccent.TabIndex = 2;
            this.pnlAccent.BackColor = System.Drawing.Color.FromArgb(231, 161, 128);
            this.pnlAccent.Name = "pnlAccent";
            //
            // lblWorkspace
            //
            this.lblWorkspace.Location = new System.Drawing.Point(19, 106);
            this.lblWorkspace.Size = new System.Drawing.Size(161, 22);
            this.lblWorkspace.TabIndex = 3;
            this.lblWorkspace.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.lblWorkspace.ForeColor = System.Drawing.Color.FromArgb(249, 235, 221);
            this.lblWorkspace.Text = "WORKSPACE";
            this.lblWorkspace.Name = "lblWorkspace";
            this.lblWorkspace.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblWorkspace.AutoEllipsis = true;
            this.lblWorkspace.UseMnemonic = false;
            //
            // lblRole
            //
            this.lblRole.Location = new System.Drawing.Point(19, 133);
            this.lblRole.Size = new System.Drawing.Size(161, 39);
            this.lblRole.TabIndex = 4;
            this.lblRole.Font = new System.Drawing.Font("Segoe UI", 21F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.lblRole.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.lblRole.Text = "Customer";
            this.lblRole.Name = "lblRole";
            this.lblRole.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblRole.AutoEllipsis = true;
            this.lblRole.UseMnemonic = false;
            //
            // btnNavBrowse
            //
            this.btnNavBrowse.Location = new System.Drawing.Point(13, 201);
            this.btnNavBrowse.Size = new System.Drawing.Size(166, 43);
            this.btnNavBrowse.TabIndex = 5;
            this.btnNavBrowse.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.btnNavBrowse.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.btnNavBrowse.BackColor = System.Drawing.Color.FromArgb(183, 50, 61);
            this.btnNavBrowse.Text = "Restaurants";
            this.btnNavBrowse.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavBrowse.Padding = new System.Windows.Forms.Padding(12, 0, 0, 0);
            this.btnNavBrowse.Name = "btnNavBrowse";
            this.btnNavBrowse.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavBrowse.FlatAppearance.BorderSize = 0;
            this.btnNavBrowse.UseVisualStyleBackColor = false;
            this.btnNavBrowse.UseMnemonic = false;
            this.btnNavBrowse.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNavBrowse.Click += new System.EventHandler(this.btnNavBrowse_Click);
            //
            // btnNavMyOrders
            //
            this.btnNavMyOrders.Location = new System.Drawing.Point(13, 255);
            this.btnNavMyOrders.Size = new System.Drawing.Size(166, 43);
            this.btnNavMyOrders.TabIndex = 6;
            this.btnNavMyOrders.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.btnNavMyOrders.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.btnNavMyOrders.BackColor = System.Drawing.Color.FromArgb(183, 50, 61);
            this.btnNavMyOrders.Text = "My orders";
            this.btnNavMyOrders.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavMyOrders.Padding = new System.Windows.Forms.Padding(12, 0, 0, 0);
            this.btnNavMyOrders.Name = "btnNavMyOrders";
            this.btnNavMyOrders.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavMyOrders.FlatAppearance.BorderSize = 0;
            this.btnNavMyOrders.UseVisualStyleBackColor = false;
            this.btnNavMyOrders.UseMnemonic = false;
            this.btnNavMyOrders.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNavMyOrders.Click += new System.EventHandler(this.btnNavMyOrders_Click);
            //
            // btnNavCart
            //
            this.btnNavCart.Location = new System.Drawing.Point(13, 309);
            this.btnNavCart.Size = new System.Drawing.Size(166, 43);
            this.btnNavCart.TabIndex = 7;
            this.btnNavCart.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.btnNavCart.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.btnNavCart.BackColor = System.Drawing.Color.FromArgb(183, 50, 61);
            this.btnNavCart.Text = "Cart";
            this.btnNavCart.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavCart.Padding = new System.Windows.Forms.Padding(12, 0, 0, 0);
            this.btnNavCart.Name = "btnNavCart";
            this.btnNavCart.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavCart.FlatAppearance.BorderSize = 0;
            this.btnNavCart.UseVisualStyleBackColor = false;
            this.btnNavCart.UseMnemonic = false;
            this.btnNavCart.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNavCart.Click += new System.EventHandler(this.btnNavCart_Click);
            //
            // btnLogout
            //
            this.btnLogout.Location = new System.Drawing.Point(13, 631);
            this.btnLogout.Size = new System.Drawing.Size(166, 40);
            this.btnLogout.TabIndex = 8;
            this.btnLogout.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.btnLogout.ForeColor = System.Drawing.Color.FromArgb(40, 38, 38);
            this.btnLogout.BackColor = System.Drawing.Color.FromArgb(249, 235, 221);
            this.btnLogout.Text = "Sign out";
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogout.FlatAppearance.BorderSize = 0;
            this.btnLogout.UseVisualStyleBackColor = false;
            this.btnLogout.UseMnemonic = false;
            this.btnLogout.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);
            //
            // pnlHeader
            //
            this.pnlHeader.Location = new System.Drawing.Point(192, 0);
            this.pnlHeader.Size = new System.Drawing.Size(968, 64);
            this.pnlHeader.TabIndex = 9;
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Controls.Add(this.lblHeader);
            this.pnlHeader.Controls.Add(this.lblIdentity);
            this.pnlHeader.Controls.Add(this.btnRefresh);
            //
            // lblHeader
            //
            this.lblHeader.Location = new System.Drawing.Point(25, 7);
            this.lblHeader.Size = new System.Drawing.Size(760, 20);
            this.lblHeader.TabIndex = 10;
            this.lblHeader.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.lblHeader.ForeColor = System.Drawing.Color.FromArgb(103, 92, 88);
            this.lblHeader.Text = "SIGNED IN AS";
            this.lblHeader.Name = "lblHeader";
            this.lblHeader.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblHeader.AutoEllipsis = true;
            this.lblHeader.UseMnemonic = false;
            //
            // lblIdentity
            //
            this.lblIdentity.Location = new System.Drawing.Point(25, 27);
            this.lblIdentity.Size = new System.Drawing.Size(780, 29);
            this.lblIdentity.TabIndex = 11;
            this.lblIdentity.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.lblIdentity.ForeColor = System.Drawing.Color.FromArgb(40, 38, 38);
            this.lblIdentity.Text = "Account name";
            this.lblIdentity.Name = "lblIdentity";
            this.lblIdentity.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblIdentity.AutoEllipsis = true;
            this.lblIdentity.UseMnemonic = false;
            //
            // btnRefresh
            //
            this.btnRefresh.Location = new System.Drawing.Point(829, 13);
            this.btnRefresh.Size = new System.Drawing.Size(113, 37);
            this.btnRefresh.TabIndex = 12;
            this.btnRefresh.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.btnRefresh.ForeColor = System.Drawing.Color.FromArgb(40, 38, 38);
            this.btnRefresh.BackColor = System.Drawing.Color.FromArgb(249, 235, 221);
            this.btnRefresh.Text = "Refresh";
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefresh.FlatAppearance.BorderSize = 0;
            this.btnRefresh.UseVisualStyleBackColor = false;
            this.btnRefresh.UseMnemonic = false;
            this.btnRefresh.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            //
            // lblTitle
            //
            this.lblTitle.Location = new System.Drawing.Point(219, 78);
            this.lblTitle.Size = new System.Drawing.Size(640, 44);
            this.lblTitle.TabIndex = 13;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 27F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(40, 38, 38);
            this.lblTitle.Text = "Track order";
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblTitle.AutoEllipsis = true;
            this.lblTitle.UseMnemonic = false;
            //
            // lblSubtitle
            //
            this.lblSubtitle.Location = new System.Drawing.Point(220, 125);
            this.lblSubtitle.Size = new System.Drawing.Size(905, 26);
            this.lblSubtitle.TabIndex = 14;
            this.lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(103, 92, 88);
            this.lblSubtitle.Text = "Kitchen progress and delivery updates";
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblSubtitle.AutoEllipsis = true;
            this.lblSubtitle.UseMnemonic = false;
            //
            // refreshTimer
            //
            this.refreshTimer.Interval = 1500;
            this.refreshTimer.Tick += new System.EventHandler(this.refreshTimer_Tick);
            //
            // pnlList
            //
            this.pnlList.Location = new System.Drawing.Point(220, 165);
            this.pnlList.Size = new System.Drawing.Size(530, 500);
            this.pnlList.TabIndex = 16;
            this.pnlList.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.pnlList.Name = "pnlList";
            this.pnlList.Controls.Add(this.lblList);
            this.pnlList.Controls.Add(this.lblGps);
            this.pnlList.Controls.Add(this.pnlMap);
            this.pnlList.Controls.Add(this.lblRider);
            this.pnlList.Controls.Add(this.lblLocation);
            //
            // pnlDetails
            //
            this.pnlDetails.Location = new System.Drawing.Point(768, 165);
            this.pnlDetails.Size = new System.Drawing.Size(361, 500);
            this.pnlDetails.TabIndex = 17;
            this.pnlDetails.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.pnlDetails.Name = "pnlDetails";
            this.pnlDetails.Controls.Add(this.lblDetails);
            this.pnlDetails.Controls.Add(this.lblStatus);
            this.pnlDetails.Controls.Add(this.progressKitchen);
            this.pnlDetails.Controls.Add(this.txtItems);
            this.pnlDetails.Controls.Add(this.lblFee);
            this.pnlDetails.Controls.Add(this.lblDue);
            this.pnlDetails.Controls.Add(this.btnBack);
            //
            // lblList
            //
            this.lblList.Location = new System.Drawing.Point(17, 11);
            this.lblList.Size = new System.Drawing.Size(280, 40);
            this.lblList.TabIndex = 18;
            this.lblList.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.lblList.ForeColor = System.Drawing.Color.FromArgb(40, 38, 38);
            this.lblList.Text = "Rider location";
            this.lblList.Name = "lblList";
            this.lblList.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblList.AutoEllipsis = true;
            this.lblList.UseMnemonic = false;
            //
            // lblDetails
            //
            this.lblDetails.Location = new System.Drawing.Point(17, 11);
            this.lblDetails.Size = new System.Drawing.Size(329, 40);
            this.lblDetails.TabIndex = 19;
            this.lblDetails.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.lblDetails.ForeColor = System.Drawing.Color.FromArgb(40, 38, 38);
            this.lblDetails.Text = "Order details";
            this.lblDetails.Name = "lblDetails";
            this.lblDetails.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblDetails.AutoEllipsis = true;
            this.lblDetails.UseMnemonic = false;
            //
            // lblGps
            //
            this.lblGps.Location = new System.Drawing.Point(314, 14);
            this.lblGps.Size = new System.Drawing.Size(195, 33);
            this.lblGps.TabIndex = 20;
            this.lblGps.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.lblGps.ForeColor = System.Drawing.Color.FromArgb(54, 100, 77);
            this.lblGps.Text = "SIMULATED GPS";
            this.lblGps.Name = "lblGps";
            this.lblGps.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblGps.AutoEllipsis = true;
            this.lblGps.UseMnemonic = false;
            //
            // pnlMap
            //
            this.pnlMap.Location = new System.Drawing.Point(20, 61);
            this.pnlMap.Size = new System.Drawing.Size(490, 290);
            this.pnlMap.TabIndex = 21;
            this.pnlMap.BackColor = System.Drawing.Color.FromArgb(251, 245, 238);
            this.pnlMap.Name = "pnlMap";
            this.pnlMap.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("pnlMap.BackgroundImage")));
            this.pnlMap.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pnlMap.Controls.Add(this.lblMarker);
            //
            // lblMarker
            //
            this.lblMarker.Location = new System.Drawing.Point(48, 196);
            this.lblMarker.Size = new System.Drawing.Size(32, 32);
            this.lblMarker.TabIndex = 22;
            this.lblMarker.Font = new System.Drawing.Font("Segoe UI", 17F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.lblMarker.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.lblMarker.Text = "R";
            this.lblMarker.Name = "lblMarker";
            this.lblMarker.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblMarker.AutoEllipsis = true;
            this.lblMarker.UseMnemonic = false;
            this.lblMarker.BackColor = System.Drawing.Color.FromArgb(183, 50, 61);
            //
            // lblRider
            //
            this.lblRider.Location = new System.Drawing.Point(20, 367);
            this.lblRider.Size = new System.Drawing.Size(483, 44);
            this.lblRider.TabIndex = 23;
            this.lblRider.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.lblRider.ForeColor = System.Drawing.Color.FromArgb(40, 38, 38);
            this.lblRider.Text = "Rider name";
            this.lblRider.Name = "lblRider";
            this.lblRider.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblRider.AutoEllipsis = true;
            this.lblRider.UseMnemonic = false;
            //
            // lblLocation
            //
            this.lblLocation.Location = new System.Drawing.Point(20, 412);
            this.lblLocation.Size = new System.Drawing.Size(483, 62);
            this.lblLocation.TabIndex = 24;
            this.lblLocation.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblLocation.ForeColor = System.Drawing.Color.FromArgb(103, 92, 88);
            this.lblLocation.Text = "Last reported area";
            this.lblLocation.Name = "lblLocation";
            this.lblLocation.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblLocation.AutoEllipsis = true;
            this.lblLocation.UseMnemonic = false;
            //
            // lblStatus
            //
            this.lblStatus.Location = new System.Drawing.Point(17, 60);
            this.lblStatus.Size = new System.Drawing.Size(327, 35);
            this.lblStatus.TabIndex = 25;
            this.lblStatus.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.lblStatus.ForeColor = System.Drawing.Color.FromArgb(54, 100, 77);
            this.lblStatus.Text = "Preparing";
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblStatus.AutoEllipsis = true;
            this.lblStatus.UseMnemonic = false;
            //
            // progressKitchen
            //
            this.progressKitchen.Location = new System.Drawing.Point(18, 103);
            this.progressKitchen.Size = new System.Drawing.Size(325, 15);
            this.progressKitchen.TabIndex = 26;
            this.progressKitchen.Name = "progressKitchen";
            //
            // txtItems
            //
            this.txtItems.Location = new System.Drawing.Point(18, 144);
            this.txtItems.Size = new System.Drawing.Size(327, 153);
            this.txtItems.TabIndex = 27;
            this.txtItems.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.txtItems.ForeColor = System.Drawing.Color.FromArgb(40, 38, 38);
            this.txtItems.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.txtItems.Name = "txtItems";
            this.txtItems.Multiline = true;
            this.txtItems.ReadOnly = true;
            this.txtItems.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtItems.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtItems.TabStop = false;
            //
            // lblFee
            //
            this.lblFee.Location = new System.Drawing.Point(18, 305);
            this.lblFee.Size = new System.Drawing.Size(328, 32);
            this.lblFee.TabIndex = 28;
            this.lblFee.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblFee.ForeColor = System.Drawing.Color.FromArgb(103, 92, 88);
            this.lblFee.Text = "Delivery fee";
            this.lblFee.Name = "lblFee";
            this.lblFee.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblFee.AutoEllipsis = true;
            this.lblFee.UseMnemonic = false;
            //
            // lblDue
            //
            this.lblDue.Location = new System.Drawing.Point(18, 348);
            this.lblDue.Size = new System.Drawing.Size(326, 42);
            this.lblDue.TabIndex = 29;
            this.lblDue.Font = new System.Drawing.Font("Segoe UI", 17F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.lblDue.ForeColor = System.Drawing.Color.FromArgb(40, 38, 38);
            this.lblDue.Text = "Cash on delivery";
            this.lblDue.Name = "lblDue";
            this.lblDue.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblDue.AutoEllipsis = true;
            this.lblDue.UseMnemonic = false;
            //
            // btnBack
            //
            this.btnBack.Location = new System.Drawing.Point(18, 426);
            this.btnBack.Size = new System.Drawing.Size(325, 40);
            this.btnBack.TabIndex = 30;
            this.btnBack.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.btnBack.ForeColor = System.Drawing.Color.FromArgb(40, 38, 38);
            this.btnBack.BackColor = System.Drawing.Color.FromArgb(249, 235, 221);
            this.btnBack.Text = "Back to orders";
            this.btnBack.Name = "btnBack";
            this.btnBack.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBack.FlatAppearance.BorderSize = 0;
            this.btnBack.UseVisualStyleBackColor = false;
            this.btnBack.UseMnemonic = false;
            this.btnBack.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnBack.Click += new System.EventHandler(this.btnBack_Click);
            //
            // TrackingForm
            //
            this.picLogo.Name = "picLogo";
            this.picLogo.Location = new System.Drawing.Point(10, 18);
            this.picLogo.Size = new System.Drawing.Size(46, 46);
            this.picLogo.TabIndex = 39;
            this.picLogo.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.picLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picLogo.Image = ((System.Drawing.Image)(resources.GetObject("picLogo.Image")));
            this.picLogo.TabStop = false;
            this.pnlSidebar.Controls.Add(this.picLogo);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.AutoScroll = true;
            this.BackColor = System.Drawing.Color.FromArgb(251, 245, 238);
            this.ClientSize = new System.Drawing.Size(1160, 690);
            this.Controls.Add(this.pnlSidebar);
            this.Controls.Add(this.pnlHeader);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.lblSubtitle);
            this.Controls.Add(this.pnlList);
            this.Controls.Add(this.pnlDetails);
            this.MinimumSize = new System.Drawing.Size(760, 500);
            this.Name = "TrackingForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Khabar Bari  |  Track order";
            this.Load += new System.EventHandler(this.TrackingForm_Load);
            this.pnlMap.ResumeLayout(false);
            this.pnlMap.PerformLayout();
            this.pnlDetails.ResumeLayout(false);
            this.pnlDetails.PerformLayout();
            this.pnlList.ResumeLayout(false);
            this.pnlList.PerformLayout();
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.pnlAccent.ResumeLayout(false);
            this.pnlAccent.PerformLayout();
            this.pnlSidebar.ResumeLayout(false);
            this.pnlSidebar.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Panel pnlSidebar;
        private System.Windows.Forms.Label lblBrand;
        private System.Windows.Forms.Panel pnlAccent;
        private System.Windows.Forms.Label lblWorkspace;
        private System.Windows.Forms.Label lblRole;
        private System.Windows.Forms.Button btnNavBrowse;
        private System.Windows.Forms.Button btnNavMyOrders;
        private System.Windows.Forms.Button btnNavCart;
        private System.Windows.Forms.Button btnLogout;
        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblHeader;
        private System.Windows.Forms.Label lblIdentity;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.Timer refreshTimer;
        private System.Windows.Forms.Panel pnlList;
        private System.Windows.Forms.Panel pnlDetails;
        private System.Windows.Forms.Label lblList;
        private System.Windows.Forms.Label lblDetails;
        private System.Windows.Forms.Label lblGps;
        private System.Windows.Forms.Panel pnlMap;
        private System.Windows.Forms.Label lblMarker;
        private System.Windows.Forms.Label lblRider;
        private System.Windows.Forms.Label lblLocation;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.ProgressBar progressKitchen;
        private System.Windows.Forms.TextBox txtItems;
        private System.Windows.Forms.Label lblFee;
        private System.Windows.Forms.Label lblDue;
        private System.Windows.Forms.Button btnBack;
        private System.Windows.Forms.PictureBox picLogo;
    }
}
