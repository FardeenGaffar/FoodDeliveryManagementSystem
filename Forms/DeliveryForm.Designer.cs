namespace KhabarBari
{
    partial class DeliveryForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(DeliveryForm));
            this.pnlSidebar = new System.Windows.Forms.Panel();
            this.lblBrand = new System.Windows.Forms.Label();
            this.pnlAccent = new System.Windows.Forms.Panel();
            this.lblWorkspace = new System.Windows.Forms.Label();
            this.lblRole = new System.Windows.Forms.Label();
            this.btnNavAvailable = new System.Windows.Forms.Button();
            this.btnNavDelivery = new System.Windows.Forms.Button();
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
            this.colOrdersID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colOrdersShop = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colOrdersState = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colOrdersReady = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colOrdersDue = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.gridOrders = new System.Windows.Forms.DataGridView();
            this.lblStatus = new System.Windows.Forms.Label();
            this.progressKitchen = new System.Windows.Forms.ProgressBar();
            this.txtItems = new System.Windows.Forms.TextBox();
            this.lblAddress = new System.Windows.Forms.Label();
            this.lblRider = new System.Windows.Forms.Label();
            this.txtArea = new System.Windows.Forms.TextBox();
            this.btnShare = new System.Windows.Forms.Button();
            this.btnAction = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.gridOrders)).BeginInit();
            this.pnlSidebar.SuspendLayout();
            this.pnlAccent.SuspendLayout();
            this.pnlHeader.SuspendLayout();
            this.pnlList.SuspendLayout();
            this.pnlDetails.SuspendLayout();
            this.cmbStatus = new System.Windows.Forms.ComboBox();
            this.txtFind = new System.Windows.Forms.TextBox();
            this.lblFind = new System.Windows.Forms.Label();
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
            this.pnlSidebar.Controls.Add(this.btnNavAvailable);
            this.pnlSidebar.Controls.Add(this.btnNavDelivery);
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
            this.lblRole.Text = "Rider";
            this.lblRole.Name = "lblRole";
            this.lblRole.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblRole.AutoEllipsis = true;
            this.lblRole.UseMnemonic = false;
            //
            // btnNavAvailable
            //
            this.btnNavAvailable.Location = new System.Drawing.Point(13, 201);
            this.btnNavAvailable.Size = new System.Drawing.Size(166, 43);
            this.btnNavAvailable.TabIndex = 5;
            this.btnNavAvailable.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.btnNavAvailable.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.btnNavAvailable.BackColor = System.Drawing.Color.FromArgb(183, 50, 61);
            this.btnNavAvailable.Text = "Available";
            this.btnNavAvailable.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavAvailable.Padding = new System.Windows.Forms.Padding(12, 0, 0, 0);
            this.btnNavAvailable.Name = "btnNavAvailable";
            this.btnNavAvailable.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavAvailable.FlatAppearance.BorderSize = 0;
            this.btnNavAvailable.UseVisualStyleBackColor = false;
            this.btnNavAvailable.UseMnemonic = false;
            this.btnNavAvailable.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNavAvailable.Click += new System.EventHandler(this.btnNavAvailable_Click);
            //
            // btnNavDelivery
            //
            this.btnNavDelivery.Location = new System.Drawing.Point(13, 255);
            this.btnNavDelivery.Size = new System.Drawing.Size(166, 43);
            this.btnNavDelivery.TabIndex = 6;
            this.btnNavDelivery.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.btnNavDelivery.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.btnNavDelivery.BackColor = System.Drawing.Color.FromArgb(40, 38, 38);
            this.btnNavDelivery.Text = "My deliveries";
            this.btnNavDelivery.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavDelivery.Padding = new System.Windows.Forms.Padding(12, 0, 0, 0);
            this.btnNavDelivery.Name = "btnNavDelivery";
            this.btnNavDelivery.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavDelivery.FlatAppearance.BorderSize = 0;
            this.btnNavDelivery.UseVisualStyleBackColor = false;
            this.btnNavDelivery.UseMnemonic = false;
            this.btnNavDelivery.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNavDelivery.Click += new System.EventHandler(this.btnNavDelivery_Click);
            //
            // btnLogout
            //
            this.btnLogout.Location = new System.Drawing.Point(13, 631);
            this.btnLogout.Size = new System.Drawing.Size(166, 40);
            this.btnLogout.TabIndex = 7;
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
            this.pnlHeader.TabIndex = 8;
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
            this.lblHeader.TabIndex = 9;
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
            this.lblIdentity.TabIndex = 10;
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
            this.btnRefresh.TabIndex = 11;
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
            this.lblTitle.TabIndex = 12;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 27F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(40, 38, 38);
            this.lblTitle.Text = "My deliveries";
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblTitle.AutoEllipsis = true;
            this.lblTitle.UseMnemonic = false;
            //
            // lblSubtitle
            //
            this.lblSubtitle.Location = new System.Drawing.Point(220, 125);
            this.lblSubtitle.Size = new System.Drawing.Size(905, 26);
            this.lblSubtitle.TabIndex = 13;
            this.lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(103, 92, 88);
            this.lblSubtitle.Text = "Choose a delivery to confirm pickup, share your location or finish delivery.";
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
            this.pnlList.Size = new System.Drawing.Size(559, 500);
            this.pnlList.TabIndex = 15;
            this.pnlList.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.pnlList.Name = "pnlList";
            this.pnlList.Controls.Add(this.lblList);
            this.pnlList.Controls.Add(this.gridOrders);
            //
            // pnlDetails
            //
            this.pnlDetails.Location = new System.Drawing.Point(797, 165);
            this.pnlDetails.Size = new System.Drawing.Size(332, 500);
            this.pnlDetails.TabIndex = 16;
            this.pnlDetails.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.pnlDetails.Name = "pnlDetails";
            this.pnlDetails.Controls.Add(this.lblDetails);
            this.pnlDetails.Controls.Add(this.lblStatus);
            this.pnlDetails.Controls.Add(this.progressKitchen);
            this.pnlDetails.Controls.Add(this.txtItems);
            this.pnlDetails.Controls.Add(this.lblAddress);
            this.pnlDetails.Controls.Add(this.lblRider);
            this.pnlDetails.Controls.Add(this.txtArea);
            this.pnlDetails.Controls.Add(this.btnShare);
            this.pnlDetails.Controls.Add(this.btnAction);
            //
            // lblList
            //
            this.lblList.Location = new System.Drawing.Point(17, 11);
            this.lblList.Size = new System.Drawing.Size(209, 40);
            this.lblList.TabIndex = 17;
            this.lblList.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.lblList.ForeColor = System.Drawing.Color.FromArgb(40, 38, 38);
            this.lblList.Text = "Orders";
            this.lblList.Name = "lblList";
            this.lblList.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblList.AutoEllipsis = true;
            this.lblList.UseMnemonic = false;
            //
            // lblDetails
            //
            this.lblDetails.Location = new System.Drawing.Point(17, 11);
            this.lblDetails.Size = new System.Drawing.Size(300, 40);
            this.lblDetails.TabIndex = 18;
            this.lblDetails.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.lblDetails.ForeColor = System.Drawing.Color.FromArgb(40, 38, 38);
            this.lblDetails.Text = "Order details";
            this.lblDetails.Name = "lblDetails";
            this.lblDetails.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblDetails.AutoEllipsis = true;
            this.lblDetails.UseMnemonic = false;
            //
            // colOrdersID
            //
            this.colOrdersID.Name = "colOrdersID";
            this.colOrdersID.HeaderText = "ID";
            this.colOrdersID.Width = 53;
            this.colOrdersID.ReadOnly = true;
            this.colOrdersID.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            //
            // colOrdersShop
            //
            this.colOrdersShop.Name = "colOrdersShop";
            this.colOrdersShop.HeaderText = "Restaurant";
            this.colOrdersShop.Width = 148;
            this.colOrdersShop.ReadOnly = true;
            this.colOrdersShop.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            //
            // colOrdersState
            //
            this.colOrdersState.Name = "colOrdersState";
            this.colOrdersState.HeaderText = "Status";
            this.colOrdersState.Width = 121;
            this.colOrdersState.ReadOnly = true;
            this.colOrdersState.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            //
            // colOrdersReady
            //
            this.colOrdersReady.Name = "colOrdersReady";
            this.colOrdersReady.HeaderText = "Prep.";
            this.colOrdersReady.Width = 65;
            this.colOrdersReady.ReadOnly = true;
            this.colOrdersReady.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            //
            // colOrdersDue
            //
            this.colOrdersDue.Name = "colOrdersDue";
            this.colOrdersDue.HeaderText = "Total";
            this.colOrdersDue.Width = 110;
            this.colOrdersDue.ReadOnly = true;
            this.colOrdersDue.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            //
            // gridOrders
            //
            this.gridOrders.Location = new System.Drawing.Point(14, 65);
            this.gridOrders.Size = new System.Drawing.Size(531, 412);
            this.gridOrders.TabIndex = 24;
            this.gridOrders.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.gridOrders.ForeColor = System.Drawing.Color.FromArgb(40, 38, 38);
            this.gridOrders.Name = "gridOrders";
            this.gridOrders.AllowUserToAddRows = false;
            this.gridOrders.AllowUserToDeleteRows = false;
            this.gridOrders.AllowUserToResizeRows = false;
            this.gridOrders.BackgroundColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.gridOrders.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.gridOrders.GridColor = System.Drawing.Color.FromArgb(209, 224, 221);
            this.gridOrders.MultiSelect = false;
            this.gridOrders.ReadOnly = true;
            this.gridOrders.RowHeadersVisible = false;
            this.gridOrders.RowTemplate.Height = 38;
            this.gridOrders.ColumnHeadersHeight = 36;
            this.gridOrders.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.gridOrders.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.gridOrders.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { this.colOrdersID, this.colOrdersShop, this.colOrdersState, this.colOrdersReady, this.colOrdersDue });
            this.gridOrders.SelectionChanged += new System.EventHandler(this.gridOrders_SelectionChanged);
            //
            // lblStatus
            //
            this.lblStatus.Location = new System.Drawing.Point(16, 54);
            this.lblStatus.Size = new System.Drawing.Size(301, 33);
            this.lblStatus.TabIndex = 25;
            this.lblStatus.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.lblStatus.ForeColor = System.Drawing.Color.FromArgb(54, 100, 77);
            this.lblStatus.Text = "Select an order";
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblStatus.AutoEllipsis = true;
            this.lblStatus.UseMnemonic = false;
            //
            // progressKitchen
            //
            this.progressKitchen.Location = new System.Drawing.Point(17, 92);
            this.progressKitchen.Size = new System.Drawing.Size(296, 13);
            this.progressKitchen.TabIndex = 26;
            this.progressKitchen.Name = "progressKitchen";
            //
            // txtItems
            //
            this.txtItems.Location = new System.Drawing.Point(16, 120);
            this.txtItems.Size = new System.Drawing.Size(300, 96);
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
            // lblAddress
            //
            this.lblAddress.Location = new System.Drawing.Point(16, 221);
            this.lblAddress.Size = new System.Drawing.Size(301, 53);
            this.lblAddress.TabIndex = 28;
            this.lblAddress.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblAddress.ForeColor = System.Drawing.Color.FromArgb(103, 92, 88);
            this.lblAddress.Text = "Delivery address";
            this.lblAddress.Name = "lblAddress";
            this.lblAddress.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblAddress.AutoEllipsis = true;
            this.lblAddress.UseMnemonic = false;
            //
            // lblRider
            //
            this.lblRider.Location = new System.Drawing.Point(16, 275);
            this.lblRider.Size = new System.Drawing.Size(301, 42);
            this.lblRider.TabIndex = 29;
            this.lblRider.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.lblRider.ForeColor = System.Drawing.Color.FromArgb(40, 38, 38);
            this.lblRider.Text = "Assigned rider";
            this.lblRider.Name = "lblRider";
            this.lblRider.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblRider.AutoEllipsis = true;
            this.lblRider.UseMnemonic = false;
            //
            // txtArea
            //
            this.txtArea.Location = new System.Drawing.Point(16, 326);
            this.txtArea.Size = new System.Drawing.Size(299, 30);
            this.txtArea.TabIndex = 30;
            this.txtArea.Font = new System.Drawing.Font("Segoe UI", 17F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.txtArea.ForeColor = System.Drawing.Color.FromArgb(40, 38, 38);
            this.txtArea.Name = "txtArea";
            this.txtArea.MaxLength = 250;
            this.txtArea.UseSystemPasswordChar = false;
            //
            // btnShare
            //
            this.btnShare.Location = new System.Drawing.Point(16, 363);
            this.btnShare.Size = new System.Drawing.Size(299, 36);
            this.btnShare.TabIndex = 31;
            this.btnShare.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.btnShare.ForeColor = System.Drawing.Color.FromArgb(40, 38, 38);
            this.btnShare.BackColor = System.Drawing.Color.FromArgb(249, 235, 221);
            this.btnShare.Text = "Share location";
            this.btnShare.Name = "btnShare";
            this.btnShare.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnShare.FlatAppearance.BorderSize = 0;
            this.btnShare.UseVisualStyleBackColor = false;
            this.btnShare.UseMnemonic = false;
            this.btnShare.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnShare.Click += new System.EventHandler(this.btnShare_Click);
            //
            // btnAction
            //
            this.btnAction.Location = new System.Drawing.Point(16, 430);
            this.btnAction.Size = new System.Drawing.Size(299, 40);
            this.btnAction.TabIndex = 32;
            this.btnAction.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.btnAction.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.btnAction.BackColor = System.Drawing.Color.FromArgb(183, 50, 61);
            this.btnAction.Text = "Confirm pickup";
            this.btnAction.Name = "btnAction";
            this.btnAction.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAction.FlatAppearance.BorderSize = 0;
            this.btnAction.UseVisualStyleBackColor = false;
            this.btnAction.UseMnemonic = false;
            this.btnAction.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAction.Click += new System.EventHandler(this.btnAction_Click);
            //
            // DeliveryForm
            //
            this.cmbStatus.Name = "cmbStatus";
            this.cmbStatus.Location = new System.Drawing.Point(380, 16);
            this.cmbStatus.Size = new System.Drawing.Size(157, 31);
            this.cmbStatus.TabIndex = 39;
            this.cmbStatus.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.cmbStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbStatus.Items.AddRange(new object[] { "All statuses", "Active", "Received", "Preparing", "Ready", "On the way", "Delivered" });
            this.cmbStatus.SelectedIndexChanged += new System.EventHandler(this.FilterChanged);
            this.pnlList.Controls.Add(this.cmbStatus);
            this.txtFind.Name = "txtFind";
            this.txtFind.Location = new System.Drawing.Point(270, 17);
            this.txtFind.Size = new System.Drawing.Size(101, 30);
            this.txtFind.TabIndex = 39;
            this.txtFind.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.txtFind.MaxLength = 80;
            this.txtFind.AccessibleName = "Find order number or restaurant";
            this.txtFind.TextChanged += new System.EventHandler(this.FilterChanged);
            this.pnlList.Controls.Add(this.txtFind);
            this.lblFind.Name = "lblFind";
            this.lblFind.Location = new System.Drawing.Point(224, 15);
            this.lblFind.Size = new System.Drawing.Size(46, 30);
            this.lblFind.TabIndex = 39;
            this.lblFind.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblFind.Text = "Find";
            this.lblFind.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.pnlList.Controls.Add(this.lblFind);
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
            this.Name = "DeliveryForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Khabar Bari  |  My deliveries";
            this.Load += new System.EventHandler(this.DeliveryForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.gridOrders)).EndInit();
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
        private System.Windows.Forms.Button btnNavAvailable;
        private System.Windows.Forms.Button btnNavDelivery;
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
        private System.Windows.Forms.DataGridViewTextBoxColumn colOrdersID;
        private System.Windows.Forms.DataGridViewTextBoxColumn colOrdersShop;
        private System.Windows.Forms.DataGridViewTextBoxColumn colOrdersState;
        private System.Windows.Forms.DataGridViewTextBoxColumn colOrdersReady;
        private System.Windows.Forms.DataGridViewTextBoxColumn colOrdersDue;
        private System.Windows.Forms.DataGridView gridOrders;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.ProgressBar progressKitchen;
        private System.Windows.Forms.TextBox txtItems;
        private System.Windows.Forms.Label lblAddress;
        private System.Windows.Forms.Label lblRider;
        private System.Windows.Forms.TextBox txtArea;
        private System.Windows.Forms.Button btnShare;
        private System.Windows.Forms.Button btnAction;
        private System.Windows.Forms.ComboBox cmbStatus;
        private System.Windows.Forms.TextBox txtFind;
        private System.Windows.Forms.Label lblFind;
        private System.Windows.Forms.PictureBox picLogo;
    }
}
