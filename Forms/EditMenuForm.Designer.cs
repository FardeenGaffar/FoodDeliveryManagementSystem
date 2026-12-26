namespace KhabarBari
{
    partial class EditMenuForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(EditMenuForm));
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
            this.pnlList = new System.Windows.Forms.Panel();
            this.pnlDetails = new System.Windows.Forms.Panel();
            this.lblList = new System.Windows.Forms.Label();
            this.lblDetails = new System.Windows.Forms.Label();
            this.colMenuDish = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colMenuPrice = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colMenuActive = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.gridMenu = new System.Windows.Forms.DataGridView();
            this.btnToggle = new System.Windows.Forms.Button();
            this.btnBack = new System.Windows.Forms.Button();
            this.lblDish = new System.Windows.Forms.Label();
            this.txtDish = new System.Windows.Forms.TextBox();
            this.lblPrice = new System.Windows.Forms.Label();
            this.numPrice = new System.Windows.Forms.NumericUpDown();
            this.btnAddDish = new System.Windows.Forms.Button();
            this.lblHint = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.gridMenu)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numPrice)).BeginInit();
            this.pnlSidebar.SuspendLayout();
            this.pnlAccent.SuspendLayout();
            this.pnlHeader.SuspendLayout();
            this.pnlList.SuspendLayout();
            this.pnlDetails.SuspendLayout();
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
            this.btnNavOverview.BackColor = System.Drawing.Color.FromArgb(183, 50, 61);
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
            this.lblTitle.Text = "Manage menu";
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
            this.lblSubtitle.Text = "Select a dish to change its availability.";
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
            this.pnlList.TabIndex = 18;
            this.pnlList.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.pnlList.Name = "pnlList";
            this.pnlList.Controls.Add(this.lblList);
            this.pnlList.Controls.Add(this.gridMenu);
            this.pnlList.Controls.Add(this.btnToggle);
            this.pnlList.Controls.Add(this.btnBack);
            //
            // pnlDetails
            //
            this.pnlDetails.Location = new System.Drawing.Point(768, 165);
            this.pnlDetails.Size = new System.Drawing.Size(361, 500);
            this.pnlDetails.TabIndex = 19;
            this.pnlDetails.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.pnlDetails.Name = "pnlDetails";
            this.pnlDetails.Controls.Add(this.lblDetails);
            this.pnlDetails.Controls.Add(this.lblDish);
            this.pnlDetails.Controls.Add(this.txtDish);
            this.pnlDetails.Controls.Add(this.lblPrice);
            this.pnlDetails.Controls.Add(this.numPrice);
            this.pnlDetails.Controls.Add(this.btnAddDish);
            this.pnlDetails.Controls.Add(this.lblHint);
            //
            // lblList
            //
            this.lblList.Location = new System.Drawing.Point(17, 11);
            this.lblList.Size = new System.Drawing.Size(497, 40);
            this.lblList.TabIndex = 20;
            this.lblList.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.lblList.ForeColor = System.Drawing.Color.FromArgb(40, 38, 38);
            this.lblList.Text = "Current dishes";
            this.lblList.Name = "lblList";
            this.lblList.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblList.AutoEllipsis = true;
            this.lblList.UseMnemonic = false;
            //
            // lblDetails
            //
            this.lblDetails.Location = new System.Drawing.Point(17, 11);
            this.lblDetails.Size = new System.Drawing.Size(329, 40);
            this.lblDetails.TabIndex = 21;
            this.lblDetails.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.lblDetails.ForeColor = System.Drawing.Color.FromArgb(40, 38, 38);
            this.lblDetails.Text = "Add a dish";
            this.lblDetails.Name = "lblDetails";
            this.lblDetails.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblDetails.AutoEllipsis = true;
            this.lblDetails.UseMnemonic = false;
            //
            // colMenuDish
            //
            this.colMenuDish.Name = "colMenuDish";
            this.colMenuDish.HeaderText = "Dish";
            this.colMenuDish.Width = 239;
            this.colMenuDish.ReadOnly = true;
            this.colMenuDish.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            //
            // colMenuPrice
            //
            this.colMenuPrice.Name = "colMenuPrice";
            this.colMenuPrice.HeaderText = "Price (Tk)";
            this.colMenuPrice.Width = 111;
            this.colMenuPrice.ReadOnly = true;
            this.colMenuPrice.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            //
            // colMenuActive
            //
            this.colMenuActive.Name = "colMenuActive";
            this.colMenuActive.HeaderText = "Availability";
            this.colMenuActive.Width = 113;
            this.colMenuActive.ReadOnly = true;
            this.colMenuActive.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            //
            // gridMenu
            //
            this.gridMenu.Location = new System.Drawing.Point(16, 61);
            this.gridMenu.Size = new System.Drawing.Size(498, 311);
            this.gridMenu.TabIndex = 25;
            this.gridMenu.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.gridMenu.ForeColor = System.Drawing.Color.FromArgb(40, 38, 38);
            this.gridMenu.Name = "gridMenu";
            this.gridMenu.AllowUserToAddRows = false;
            this.gridMenu.AllowUserToDeleteRows = false;
            this.gridMenu.AllowUserToResizeRows = false;
            this.gridMenu.BackgroundColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.gridMenu.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.gridMenu.GridColor = System.Drawing.Color.FromArgb(209, 224, 221);
            this.gridMenu.MultiSelect = false;
            this.gridMenu.ReadOnly = true;
            this.gridMenu.RowHeadersVisible = false;
            this.gridMenu.RowTemplate.Height = 38;
            this.gridMenu.ColumnHeadersHeight = 36;
            this.gridMenu.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.gridMenu.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.gridMenu.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { this.colMenuDish, this.colMenuPrice, this.colMenuActive });
            this.gridMenu.SelectionChanged += new System.EventHandler(this.gridMenu_SelectionChanged);
            //
            // btnToggle
            //
            this.btnToggle.Location = new System.Drawing.Point(17, 416);
            this.btnToggle.Size = new System.Drawing.Size(216, 40);
            this.btnToggle.TabIndex = 26;
            this.btnToggle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.btnToggle.ForeColor = System.Drawing.Color.FromArgb(40, 38, 38);
            this.btnToggle.BackColor = System.Drawing.Color.FromArgb(249, 235, 221);
            this.btnToggle.Text = "Hide dish";
            this.btnToggle.Name = "btnToggle";
            this.btnToggle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnToggle.FlatAppearance.BorderSize = 0;
            this.btnToggle.UseVisualStyleBackColor = false;
            this.btnToggle.UseMnemonic = false;
            this.btnToggle.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnToggle.Click += new System.EventHandler(this.btnToggle_Click);
            //
            // btnBack
            //
            this.btnBack.Location = new System.Drawing.Point(270, 416);
            this.btnBack.Size = new System.Drawing.Size(242, 40);
            this.btnBack.TabIndex = 27;
            this.btnBack.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.btnBack.ForeColor = System.Drawing.Color.FromArgb(40, 38, 38);
            this.btnBack.BackColor = System.Drawing.Color.FromArgb(249, 235, 221);
            this.btnBack.Text = "Restaurants";
            this.btnBack.Name = "btnBack";
            this.btnBack.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBack.FlatAppearance.BorderSize = 0;
            this.btnBack.UseVisualStyleBackColor = false;
            this.btnBack.UseMnemonic = false;
            this.btnBack.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnBack.Click += new System.EventHandler(this.btnBack_Click);
            //
            // lblDish
            //
            this.lblDish.Location = new System.Drawing.Point(18, 85);
            this.lblDish.Size = new System.Drawing.Size(325, 25);
            this.lblDish.TabIndex = 28;
            this.lblDish.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.lblDish.ForeColor = System.Drawing.Color.FromArgb(103, 92, 88);
            this.lblDish.Text = "Dish name";
            this.lblDish.Name = "lblDish";
            this.lblDish.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblDish.AutoEllipsis = true;
            this.lblDish.UseMnemonic = false;
            //
            // txtDish
            //
            this.txtDish.Location = new System.Drawing.Point(18, 114);
            this.txtDish.Size = new System.Drawing.Size(325, 30);
            this.txtDish.TabIndex = 29;
            this.txtDish.Font = new System.Drawing.Font("Segoe UI", 17F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.txtDish.ForeColor = System.Drawing.Color.FromArgb(40, 38, 38);
            this.txtDish.Name = "txtDish";
            this.txtDish.MaxLength = 250;
            this.txtDish.UseSystemPasswordChar = false;
            //
            // lblPrice
            //
            this.lblPrice.Location = new System.Drawing.Point(18, 176);
            this.lblPrice.Size = new System.Drawing.Size(325, 25);
            this.lblPrice.TabIndex = 30;
            this.lblPrice.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.lblPrice.ForeColor = System.Drawing.Color.FromArgb(103, 92, 88);
            this.lblPrice.Text = "Price in taka";
            this.lblPrice.Name = "lblPrice";
            this.lblPrice.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblPrice.AutoEllipsis = true;
            this.lblPrice.UseMnemonic = false;
            //
            // numPrice
            //
            this.numPrice.Location = new System.Drawing.Point(18, 205);
            this.numPrice.Size = new System.Drawing.Size(325, 32);
            this.numPrice.TabIndex = 31;
            this.numPrice.Font = new System.Drawing.Font("Segoe UI", 17F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.numPrice.ForeColor = System.Drawing.Color.FromArgb(40, 38, 38);
            this.numPrice.Name = "numPrice";
            this.numPrice.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            this.numPrice.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.numPrice.Value = new decimal(new int[] { 200, 0, 0, 0 });
            //
            // btnAddDish
            //
            this.btnAddDish.Location = new System.Drawing.Point(18, 279);
            this.btnAddDish.Size = new System.Drawing.Size(325, 40);
            this.btnAddDish.TabIndex = 32;
            this.btnAddDish.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.btnAddDish.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.btnAddDish.BackColor = System.Drawing.Color.FromArgb(183, 50, 61);
            this.btnAddDish.Text = "Add dish";
            this.btnAddDish.Name = "btnAddDish";
            this.btnAddDish.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddDish.FlatAppearance.BorderSize = 0;
            this.btnAddDish.UseVisualStyleBackColor = false;
            this.btnAddDish.UseMnemonic = false;
            this.btnAddDish.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAddDish.Click += new System.EventHandler(this.btnAddDish_Click);
            //
            // lblHint
            //
            this.lblHint.Location = new System.Drawing.Point(18, 348);
            this.lblHint.Size = new System.Drawing.Size(321, 94);
            this.lblHint.TabIndex = 33;
            this.lblHint.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblHint.ForeColor = System.Drawing.Color.FromArgb(103, 92, 88);
            this.lblHint.Text = "Hidden dishes stay in order history. Customers can order only available dishes.";
            this.lblHint.Name = "lblHint";
            this.lblHint.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblHint.AutoEllipsis = true;
            this.lblHint.UseMnemonic = false;
            //
            // EditMenuForm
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
            this.Name = "EditMenuForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Khabar Bari  |  Manage menu";
            this.Load += new System.EventHandler(this.EditMenuForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.numPrice)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridMenu)).EndInit();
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
        private System.Windows.Forms.Panel pnlList;
        private System.Windows.Forms.Panel pnlDetails;
        private System.Windows.Forms.Label lblList;
        private System.Windows.Forms.Label lblDetails;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMenuDish;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMenuPrice;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMenuActive;
        private System.Windows.Forms.DataGridView gridMenu;
        private System.Windows.Forms.Button btnToggle;
        private System.Windows.Forms.Button btnBack;
        private System.Windows.Forms.Label lblDish;
        private System.Windows.Forms.TextBox txtDish;
        private System.Windows.Forms.Label lblPrice;
        private System.Windows.Forms.NumericUpDown numPrice;
        private System.Windows.Forms.Button btnAddDish;
        private System.Windows.Forms.Label lblHint;
        private System.Windows.Forms.PictureBox picLogo;
    }
}
