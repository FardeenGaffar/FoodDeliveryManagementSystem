namespace KhabarBari
{
    partial class OverviewForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(OverviewForm));
            this.pnlSidebar = new System.Windows.Forms.Panel();
            this.lblBrand = new System.Windows.Forms.Label();
            this.pnlAccent = new System.Windows.Forms.Panel();
            this.lblWorkspace = new System.Windows.Forms.Label();
            this.lblRole = new System.Windows.Forms.Label();
            this.btnNavOverview = new System.Windows.Forms.Button();
            this.btnNavRestaurants = new System.Windows.Forms.Button();
            this.btnNavRiders = new System.Windows.Forms.Button();
            this.btnNavAccount = new System.Windows.Forms.Button();
            this.btnNavArchive = new System.Windows.Forms.Button();
            this.btnLogout = new System.Windows.Forms.Button();
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblHeader = new System.Windows.Forms.Label();
            this.lblIdentity = new System.Windows.Forms.Label();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblSubtitle = new System.Windows.Forms.Label();
            this.refreshTimer = new System.Windows.Forms.Timer(this.components);
            this.pnlStat0 = new System.Windows.Forms.Panel();
            this.lblMetric0 = new System.Windows.Forms.Label();
            this.lblCount0 = new System.Windows.Forms.Label();
            this.pnlStat1 = new System.Windows.Forms.Panel();
            this.lblMetric1 = new System.Windows.Forms.Label();
            this.lblCount1 = new System.Windows.Forms.Label();
            this.pnlStat2 = new System.Windows.Forms.Panel();
            this.lblMetric2 = new System.Windows.Forms.Label();
            this.lblCount2 = new System.Windows.Forms.Label();
            this.pnlOrders = new System.Windows.Forms.Panel();
            this.lblRecent = new System.Windows.Forms.Label();
            this.colOrdersID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colOrdersShop = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colOrdersCustomer = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colOrdersRider = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colOrdersStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colOrdersAmount = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.gridOrders = new System.Windows.Forms.DataGridView();
            this.btnRemove = new System.Windows.Forms.Button();
            this.lblHint = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.gridOrders)).BeginInit();
            this.pnlSidebar.SuspendLayout();
            this.pnlAccent.SuspendLayout();
            this.pnlHeader.SuspendLayout();
            this.pnlStat0.SuspendLayout();
            this.pnlStat1.SuspendLayout();
            this.pnlStat2.SuspendLayout();
            this.pnlOrders.SuspendLayout();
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
            this.pnlSidebar.Controls.Add(this.btnNavOverview);
            this.pnlSidebar.Controls.Add(this.btnNavRestaurants);
            this.pnlSidebar.Controls.Add(this.btnNavRiders);
            this.pnlSidebar.Controls.Add(this.btnNavAccount);
            this.pnlSidebar.Controls.Add(this.btnNavArchive);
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
            this.lblRole.Text = "Admin";
            this.lblRole.Name = "lblRole";
            this.lblRole.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblRole.AutoEllipsis = true;
            this.lblRole.UseMnemonic = false;
            //
            // btnNavOverview
            //
            this.btnNavOverview.Location = new System.Drawing.Point(13, 201);
            this.btnNavOverview.Size = new System.Drawing.Size(166, 43);
            this.btnNavOverview.TabIndex = 5;
            this.btnNavOverview.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.btnNavOverview.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.btnNavOverview.BackColor = System.Drawing.Color.FromArgb(40, 38, 38);
            this.btnNavOverview.Text = "Overview";
            this.btnNavOverview.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavOverview.Padding = new System.Windows.Forms.Padding(12, 0, 0, 0);
            this.btnNavOverview.Name = "btnNavOverview";
            this.btnNavOverview.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavOverview.FlatAppearance.BorderSize = 0;
            this.btnNavOverview.UseVisualStyleBackColor = false;
            this.btnNavOverview.UseMnemonic = false;
            this.btnNavOverview.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNavOverview.Click += new System.EventHandler(this.btnNavOverview_Click);
            //
            // btnNavRestaurants
            //
            this.btnNavRestaurants.Location = new System.Drawing.Point(13, 255);
            this.btnNavRestaurants.Size = new System.Drawing.Size(166, 43);
            this.btnNavRestaurants.TabIndex = 6;
            this.btnNavRestaurants.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.btnNavRestaurants.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.btnNavRestaurants.BackColor = System.Drawing.Color.FromArgb(183, 50, 61);
            this.btnNavRestaurants.Text = "Restaurants";
            this.btnNavRestaurants.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavRestaurants.Padding = new System.Windows.Forms.Padding(12, 0, 0, 0);
            this.btnNavRestaurants.Name = "btnNavRestaurants";
            this.btnNavRestaurants.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavRestaurants.FlatAppearance.BorderSize = 0;
            this.btnNavRestaurants.UseVisualStyleBackColor = false;
            this.btnNavRestaurants.UseMnemonic = false;
            this.btnNavRestaurants.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNavRestaurants.Click += new System.EventHandler(this.btnNavRestaurants_Click);
            //
            // btnNavRiders
            //
            this.btnNavRiders.Location = new System.Drawing.Point(13, 309);
            this.btnNavRiders.Size = new System.Drawing.Size(166, 43);
            this.btnNavRiders.TabIndex = 7;
            this.btnNavRiders.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.btnNavRiders.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.btnNavRiders.BackColor = System.Drawing.Color.FromArgb(183, 50, 61);
            this.btnNavRiders.Text = "Riders";
            this.btnNavRiders.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavRiders.Padding = new System.Windows.Forms.Padding(12, 0, 0, 0);
            this.btnNavRiders.Name = "btnNavRiders";
            this.btnNavRiders.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavRiders.FlatAppearance.BorderSize = 0;
            this.btnNavRiders.UseVisualStyleBackColor = false;
            this.btnNavRiders.UseMnemonic = false;
            this.btnNavRiders.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNavRiders.Click += new System.EventHandler(this.btnNavRiders_Click);
            //
            // btnNavAccount
            //
            this.btnNavAccount.Location = new System.Drawing.Point(13, 363);
            this.btnNavAccount.Size = new System.Drawing.Size(166, 43);
            this.btnNavAccount.TabIndex = 8;
            this.btnNavAccount.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.btnNavAccount.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.btnNavAccount.BackColor = System.Drawing.Color.FromArgb(183, 50, 61);
            this.btnNavAccount.Text = "Accounts";
            this.btnNavAccount.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavAccount.Padding = new System.Windows.Forms.Padding(12, 0, 0, 0);
            this.btnNavAccount.Name = "btnNavAccount";
            this.btnNavAccount.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavAccount.FlatAppearance.BorderSize = 0;
            this.btnNavAccount.UseVisualStyleBackColor = false;
            this.btnNavAccount.UseMnemonic = false;
            this.btnNavAccount.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNavAccount.Click += new System.EventHandler(this.btnNavAccount_Click);
            //
            // btnNavArchive
            //
            this.btnNavArchive.Location = new System.Drawing.Point(13, 417);
            this.btnNavArchive.Size = new System.Drawing.Size(166, 43);
            this.btnNavArchive.TabIndex = 9;
            this.btnNavArchive.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.btnNavArchive.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.btnNavArchive.BackColor = System.Drawing.Color.FromArgb(183, 50, 61);
            this.btnNavArchive.Text = "Archive";
            this.btnNavArchive.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavArchive.Padding = new System.Windows.Forms.Padding(12, 0, 0, 0);
            this.btnNavArchive.Name = "btnNavArchive";
            this.btnNavArchive.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavArchive.FlatAppearance.BorderSize = 0;
            this.btnNavArchive.UseVisualStyleBackColor = false;
            this.btnNavArchive.UseMnemonic = false;
            this.btnNavArchive.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNavArchive.Click += new System.EventHandler(this.btnNavArchive_Click);
            //
            // btnLogout
            //
            this.btnLogout.Location = new System.Drawing.Point(13, 631);
            this.btnLogout.Size = new System.Drawing.Size(166, 40);
            this.btnLogout.TabIndex = 10;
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
            this.pnlHeader.TabIndex = 11;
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
            this.lblHeader.TabIndex = 12;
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
            this.lblIdentity.TabIndex = 13;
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
            this.btnRefresh.TabIndex = 14;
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
            this.lblTitle.TabIndex = 15;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 27F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(40, 38, 38);
            this.lblTitle.Text = "Operations overview";
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblTitle.AutoEllipsis = true;
            this.lblTitle.UseMnemonic = false;
            //
            // lblSubtitle
            //
            this.lblSubtitle.Location = new System.Drawing.Point(220, 125);
            this.lblSubtitle.Size = new System.Drawing.Size(905, 26);
            this.lblSubtitle.TabIndex = 16;
            this.lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(103, 92, 88);
            this.lblSubtitle.Text = "Orders and delivery activity across all restaurants.";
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
            // pnlStat0
            //
            this.pnlStat0.Location = new System.Drawing.Point(220, 164);
            this.pnlStat0.Size = new System.Drawing.Size(293, 99);
            this.pnlStat0.TabIndex = 18;
            this.pnlStat0.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.pnlStat0.Name = "pnlStat0";
            this.pnlStat0.Controls.Add(this.lblMetric0);
            this.pnlStat0.Controls.Add(this.lblCount0);
            //
            // lblMetric0
            //
            this.lblMetric0.Location = new System.Drawing.Point(16, 10);
            this.lblMetric0.Size = new System.Drawing.Size(262, 26);
            this.lblMetric0.TabIndex = 19;
            this.lblMetric0.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.lblMetric0.ForeColor = System.Drawing.Color.FromArgb(103, 92, 88);
            this.lblMetric0.Text = "RESTAURANTS";
            this.lblMetric0.Name = "lblMetric0";
            this.lblMetric0.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblMetric0.AutoEllipsis = true;
            this.lblMetric0.UseMnemonic = false;
            //
            // lblCount0
            //
            this.lblCount0.Location = new System.Drawing.Point(16, 38);
            this.lblCount0.Size = new System.Drawing.Size(259, 49);
            this.lblCount0.TabIndex = 20;
            this.lblCount0.Font = new System.Drawing.Font("Segoe UI", 28F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.lblCount0.ForeColor = System.Drawing.Color.FromArgb(40, 38, 38);
            this.lblCount0.Text = "0";
            this.lblCount0.Name = "lblCount0";
            this.lblCount0.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblCount0.AutoEllipsis = true;
            this.lblCount0.UseMnemonic = false;
            //
            // pnlStat1
            //
            this.pnlStat1.Location = new System.Drawing.Point(528, 164);
            this.pnlStat1.Size = new System.Drawing.Size(293, 99);
            this.pnlStat1.TabIndex = 21;
            this.pnlStat1.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.pnlStat1.Name = "pnlStat1";
            this.pnlStat1.Controls.Add(this.lblMetric1);
            this.pnlStat1.Controls.Add(this.lblCount1);
            //
            // lblMetric1
            //
            this.lblMetric1.Location = new System.Drawing.Point(16, 10);
            this.lblMetric1.Size = new System.Drawing.Size(262, 26);
            this.lblMetric1.TabIndex = 22;
            this.lblMetric1.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.lblMetric1.ForeColor = System.Drawing.Color.FromArgb(103, 92, 88);
            this.lblMetric1.Text = "RIDERS";
            this.lblMetric1.Name = "lblMetric1";
            this.lblMetric1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblMetric1.AutoEllipsis = true;
            this.lblMetric1.UseMnemonic = false;
            //
            // lblCount1
            //
            this.lblCount1.Location = new System.Drawing.Point(16, 38);
            this.lblCount1.Size = new System.Drawing.Size(259, 49);
            this.lblCount1.TabIndex = 23;
            this.lblCount1.Font = new System.Drawing.Font("Segoe UI", 28F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.lblCount1.ForeColor = System.Drawing.Color.FromArgb(40, 38, 38);
            this.lblCount1.Text = "0";
            this.lblCount1.Name = "lblCount1";
            this.lblCount1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblCount1.AutoEllipsis = true;
            this.lblCount1.UseMnemonic = false;
            //
            // pnlStat2
            //
            this.pnlStat2.Location = new System.Drawing.Point(836, 164);
            this.pnlStat2.Size = new System.Drawing.Size(293, 99);
            this.pnlStat2.TabIndex = 24;
            this.pnlStat2.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.pnlStat2.Name = "pnlStat2";
            this.pnlStat2.Controls.Add(this.lblMetric2);
            this.pnlStat2.Controls.Add(this.lblCount2);
            //
            // lblMetric2
            //
            this.lblMetric2.Location = new System.Drawing.Point(16, 10);
            this.lblMetric2.Size = new System.Drawing.Size(262, 26);
            this.lblMetric2.TabIndex = 25;
            this.lblMetric2.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.lblMetric2.ForeColor = System.Drawing.Color.FromArgb(103, 92, 88);
            this.lblMetric2.Text = "ACTIVE ORDERS";
            this.lblMetric2.Name = "lblMetric2";
            this.lblMetric2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblMetric2.AutoEllipsis = true;
            this.lblMetric2.UseMnemonic = false;
            //
            // lblCount2
            //
            this.lblCount2.Location = new System.Drawing.Point(16, 38);
            this.lblCount2.Size = new System.Drawing.Size(259, 49);
            this.lblCount2.TabIndex = 26;
            this.lblCount2.Font = new System.Drawing.Font("Segoe UI", 28F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.lblCount2.ForeColor = System.Drawing.Color.FromArgb(40, 38, 38);
            this.lblCount2.Text = "0";
            this.lblCount2.Name = "lblCount2";
            this.lblCount2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblCount2.AutoEllipsis = true;
            this.lblCount2.UseMnemonic = false;
            //
            // pnlOrders
            //
            this.pnlOrders.Location = new System.Drawing.Point(220, 280);
            this.pnlOrders.Size = new System.Drawing.Size(909, 385);
            this.pnlOrders.TabIndex = 27;
            this.pnlOrders.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.pnlOrders.Name = "pnlOrders";
            this.pnlOrders.Controls.Add(this.lblRecent);
            this.pnlOrders.Controls.Add(this.gridOrders);
            this.pnlOrders.Controls.Add(this.btnRemove);
            this.pnlOrders.Controls.Add(this.lblHint);
            //
            // lblRecent
            //
            this.lblRecent.Location = new System.Drawing.Point(16, 11);
            this.lblRecent.Size = new System.Drawing.Size(300, 39);
            this.lblRecent.TabIndex = 28;
            this.lblRecent.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.lblRecent.ForeColor = System.Drawing.Color.FromArgb(40, 38, 38);
            this.lblRecent.Text = "Recent orders";
            this.lblRecent.Name = "lblRecent";
            this.lblRecent.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblRecent.AutoEllipsis = true;
            this.lblRecent.UseMnemonic = false;
            //
            // colOrdersID
            //
            this.colOrdersID.Name = "colOrdersID";
            this.colOrdersID.HeaderText = "ID";
            this.colOrdersID.Width = 72;
            this.colOrdersID.ReadOnly = true;
            this.colOrdersID.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            //
            // colOrdersShop
            //
            this.colOrdersShop.Name = "colOrdersShop";
            this.colOrdersShop.HeaderText = "Restaurant";
            this.colOrdersShop.Width = 200;
            this.colOrdersShop.ReadOnly = true;
            this.colOrdersShop.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            //
            // colOrdersCustomer
            //
            this.colOrdersCustomer.Name = "colOrdersCustomer";
            this.colOrdersCustomer.HeaderText = "Customer";
            this.colOrdersCustomer.Width = 154;
            this.colOrdersCustomer.ReadOnly = true;
            this.colOrdersCustomer.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            //
            // colOrdersRider
            //
            this.colOrdersRider.Name = "colOrdersRider";
            this.colOrdersRider.HeaderText = "Rider";
            this.colOrdersRider.Width = 150;
            this.colOrdersRider.ReadOnly = true;
            this.colOrdersRider.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            //
            // colOrdersStatus
            //
            this.colOrdersStatus.Name = "colOrdersStatus";
            this.colOrdersStatus.HeaderText = "Status";
            this.colOrdersStatus.Width = 123;
            this.colOrdersStatus.ReadOnly = true;
            this.colOrdersStatus.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            //
            // colOrdersAmount
            //
            this.colOrdersAmount.Name = "colOrdersAmount";
            this.colOrdersAmount.HeaderText = "Total";
            this.colOrdersAmount.Width = 125;
            this.colOrdersAmount.ReadOnly = true;
            this.colOrdersAmount.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            //
            // gridOrders
            //
            this.gridOrders.Location = new System.Drawing.Point(16, 60);
            this.gridOrders.Size = new System.Drawing.Size(875, 237);
            this.gridOrders.TabIndex = 35;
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
            this.gridOrders.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { this.colOrdersID, this.colOrdersShop, this.colOrdersCustomer, this.colOrdersRider, this.colOrdersStatus, this.colOrdersAmount });
            this.gridOrders.SelectionChanged += new System.EventHandler(this.gridOrders_SelectionChanged);
            //
            // btnRemove
            //
            this.btnRemove.Location = new System.Drawing.Point(636, 322);
            this.btnRemove.Size = new System.Drawing.Size(237, 40);
            this.btnRemove.TabIndex = 36;
            this.btnRemove.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.btnRemove.ForeColor = System.Drawing.Color.FromArgb(153, 35, 50);
            this.btnRemove.BackColor = System.Drawing.Color.FromArgb(252, 231, 231);
            this.btnRemove.Text = "Archive delivered order";
            this.btnRemove.Name = "btnRemove";
            this.btnRemove.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRemove.FlatAppearance.BorderSize = 0;
            this.btnRemove.UseVisualStyleBackColor = false;
            this.btnRemove.UseMnemonic = false;
            this.btnRemove.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRemove.Click += new System.EventHandler(this.btnRemove_Click);
            //
            // lblHint
            //
            this.lblHint.Location = new System.Drawing.Point(17, 322);
            this.lblHint.Size = new System.Drawing.Size(577, 40);
            this.lblHint.TabIndex = 37;
            this.lblHint.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblHint.ForeColor = System.Drawing.Color.FromArgb(103, 92, 88);
            this.lblHint.Text = "Select a delivered order to archive it.";
            this.lblHint.Name = "lblHint";
            this.lblHint.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblHint.AutoEllipsis = true;
            this.lblHint.UseMnemonic = false;
            //
            // OverviewForm
            //
            this.cmbStatus.Name = "cmbStatus";
            this.cmbStatus.Location = new System.Drawing.Point(716, 16);
            this.cmbStatus.Size = new System.Drawing.Size(157, 31);
            this.cmbStatus.TabIndex = 39;
            this.cmbStatus.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.cmbStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbStatus.Items.AddRange(new object[] { "All statuses", "Active", "Received", "Preparing", "Ready", "On the way", "Delivered" });
            this.cmbStatus.SelectedIndexChanged += new System.EventHandler(this.FilterChanged);
            this.pnlOrders.Controls.Add(this.cmbStatus);
            this.txtFind.Name = "txtFind";
            this.txtFind.Location = new System.Drawing.Point(483, 17);
            this.txtFind.Size = new System.Drawing.Size(222, 30);
            this.txtFind.TabIndex = 39;
            this.txtFind.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.txtFind.MaxLength = 80;
            this.txtFind.AccessibleName = "Find order number or restaurant";
            this.txtFind.TextChanged += new System.EventHandler(this.FilterChanged);
            this.pnlOrders.Controls.Add(this.txtFind);
            this.lblFind.Name = "lblFind";
            this.lblFind.Location = new System.Drawing.Point(425, 15);
            this.lblFind.Size = new System.Drawing.Size(46, 30);
            this.lblFind.TabIndex = 39;
            this.lblFind.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblFind.Text = "Find";
            this.lblFind.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.pnlOrders.Controls.Add(this.lblFind);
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
            this.Controls.Add(this.pnlStat0);
            this.Controls.Add(this.pnlStat1);
            this.Controls.Add(this.pnlStat2);
            this.Controls.Add(this.pnlOrders);
            this.MinimumSize = new System.Drawing.Size(760, 500);
            this.Name = "OverviewForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Khabar Bari  |  Operations overview";
            this.Load += new System.EventHandler(this.OverviewForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.gridOrders)).EndInit();
            this.pnlOrders.ResumeLayout(false);
            this.pnlOrders.PerformLayout();
            this.pnlStat2.ResumeLayout(false);
            this.pnlStat2.PerformLayout();
            this.pnlStat1.ResumeLayout(false);
            this.pnlStat1.PerformLayout();
            this.pnlStat0.ResumeLayout(false);
            this.pnlStat0.PerformLayout();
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
        private System.Windows.Forms.Button btnNavOverview;
        private System.Windows.Forms.Button btnNavRestaurants;
        private System.Windows.Forms.Button btnNavRiders;
        private System.Windows.Forms.Button btnNavAccount;
        private System.Windows.Forms.Button btnNavArchive;
        private System.Windows.Forms.Button btnLogout;
        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblHeader;
        private System.Windows.Forms.Label lblIdentity;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.Timer refreshTimer;
        private System.Windows.Forms.Panel pnlStat0;
        private System.Windows.Forms.Label lblMetric0;
        private System.Windows.Forms.Label lblCount0;
        private System.Windows.Forms.Panel pnlStat1;
        private System.Windows.Forms.Label lblMetric1;
        private System.Windows.Forms.Label lblCount1;
        private System.Windows.Forms.Panel pnlStat2;
        private System.Windows.Forms.Label lblMetric2;
        private System.Windows.Forms.Label lblCount2;
        private System.Windows.Forms.Panel pnlOrders;
        private System.Windows.Forms.Label lblRecent;
        private System.Windows.Forms.DataGridViewTextBoxColumn colOrdersID;
        private System.Windows.Forms.DataGridViewTextBoxColumn colOrdersShop;
        private System.Windows.Forms.DataGridViewTextBoxColumn colOrdersCustomer;
        private System.Windows.Forms.DataGridViewTextBoxColumn colOrdersRider;
        private System.Windows.Forms.DataGridViewTextBoxColumn colOrdersStatus;
        private System.Windows.Forms.DataGridViewTextBoxColumn colOrdersAmount;
        private System.Windows.Forms.DataGridView gridOrders;
        private System.Windows.Forms.Button btnRemove;
        private System.Windows.Forms.Label lblHint;
        private System.Windows.Forms.ComboBox cmbStatus;
        private System.Windows.Forms.TextBox txtFind;
        private System.Windows.Forms.Label lblFind;
        private System.Windows.Forms.PictureBox picLogo;
    }
}
