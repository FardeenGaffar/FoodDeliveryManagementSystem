namespace KhabarBari
{
    partial class RestaurantsForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(RestaurantsForm));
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
            this.colListID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colListName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colListCuisine = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colListTime = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.gridList = new System.Windows.Forms.DataGridView();
            this.btnEdit = new System.Windows.Forms.Button();
            this.btnRemove = new System.Windows.Forms.Button();
            this.lblName = new System.Windows.Forms.Label();
            this.txtName = new System.Windows.Forms.TextBox();
            this.lblEmail = new System.Windows.Forms.Label();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.lblPassword = new System.Windows.Forms.Label();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.lblCuisine = new System.Windows.Forms.Label();
            this.txtCuisine = new System.Windows.Forms.TextBox();
            this.lblMinutes = new System.Windows.Forms.Label();
            this.numMinutes = new System.Windows.Forms.NumericUpDown();
            this.btnSave = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.gridList)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numMinutes)).BeginInit();
            this.pnlSidebar.SuspendLayout();
            this.pnlAccent.SuspendLayout();
            this.pnlHeader.SuspendLayout();
            this.pnlList.SuspendLayout();
            this.pnlDetails.SuspendLayout();
            this.picLogo = new System.Windows.Forms.PictureBox();
            this.lblArea = new System.Windows.Forms.Label();
            this.txtArea = new System.Windows.Forms.ComboBox();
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
            this.btnNavRestaurants.BackColor = System.Drawing.Color.FromArgb(40, 38, 38);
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
            this.lblTitle.Text = "Restaurants";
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
            this.lblSubtitle.Text = "Create a login or select an existing restaurant to manage.";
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
            this.pnlList.Controls.Add(this.gridList);
            this.pnlList.Controls.Add(this.btnEdit);
            this.pnlList.Controls.Add(this.btnRemove);
            //
            // pnlDetails
            //
            this.pnlDetails.Location = new System.Drawing.Point(768, 165);
            this.pnlDetails.Size = new System.Drawing.Size(361, 500);
            this.pnlDetails.TabIndex = 19;
            this.pnlDetails.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.pnlDetails.Name = "pnlDetails";
            this.pnlDetails.Controls.Add(this.lblDetails);
            this.pnlDetails.Controls.Add(this.lblName);
            this.pnlDetails.Controls.Add(this.txtName);
            this.pnlDetails.Controls.Add(this.lblEmail);
            this.pnlDetails.Controls.Add(this.txtEmail);
            this.pnlDetails.Controls.Add(this.lblPassword);
            this.pnlDetails.Controls.Add(this.txtPassword);
            this.pnlDetails.Controls.Add(this.lblCuisine);
            this.pnlDetails.Controls.Add(this.txtCuisine);
            this.pnlDetails.Controls.Add(this.lblMinutes);
            this.pnlDetails.Controls.Add(this.numMinutes);
            this.pnlDetails.Controls.Add(this.btnSave);
            //
            // lblList
            //
            this.lblList.Location = new System.Drawing.Point(17, 11);
            this.lblList.Size = new System.Drawing.Size(497, 40);
            this.lblList.TabIndex = 20;
            this.lblList.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.lblList.ForeColor = System.Drawing.Color.FromArgb(40, 38, 38);
            this.lblList.Text = "Active restaurants";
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
            this.lblDetails.Text = "Add restaurant";
            this.lblDetails.Name = "lblDetails";
            this.lblDetails.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblDetails.AutoEllipsis = true;
            this.lblDetails.UseMnemonic = false;
            //
            // colListID
            //
            this.colListID.Name = "colListID";
            this.colListID.HeaderText = "ID";
            this.colListID.Width = 56;
            this.colListID.ReadOnly = true;
            this.colListID.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            //
            // colListName
            //
            this.colListName.Name = "colListName";
            this.colListName.HeaderText = "Restaurant";
            this.colListName.Width = 180;
            this.colListName.ReadOnly = true;
            this.colListName.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            //
            // colListCuisine
            //
            this.colListCuisine.Name = "colListCuisine";
            this.colListCuisine.HeaderText = "Cuisine";
            this.colListCuisine.Width = 128;
            this.colListCuisine.ReadOnly = true;
            this.colListCuisine.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            //
            // colListTime
            //
            this.colListTime.Name = "colListTime";
            this.colListTime.HeaderText = "Minutes";
            this.colListTime.Width = 96;
            this.colListTime.ReadOnly = true;
            this.colListTime.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            //
            // gridList
            //
            this.gridList.Location = new System.Drawing.Point(16, 64);
            this.gridList.Size = new System.Drawing.Size(496, 323);
            this.gridList.TabIndex = 26;
            this.gridList.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.gridList.ForeColor = System.Drawing.Color.FromArgb(40, 38, 38);
            this.gridList.Name = "gridList";
            this.gridList.AllowUserToAddRows = false;
            this.gridList.AllowUserToDeleteRows = false;
            this.gridList.AllowUserToResizeRows = false;
            this.gridList.BackgroundColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.gridList.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.gridList.GridColor = System.Drawing.Color.FromArgb(209, 224, 221);
            this.gridList.MultiSelect = false;
            this.gridList.ReadOnly = true;
            this.gridList.RowHeadersVisible = false;
            this.gridList.RowTemplate.Height = 38;
            this.gridList.ColumnHeadersHeight = 36;
            this.gridList.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.gridList.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.gridList.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { this.colListID, this.colListName, this.colListCuisine, this.colListTime });
            //
            // btnEdit
            //
            this.btnEdit.Location = new System.Drawing.Point(18, 417);
            this.btnEdit.Size = new System.Drawing.Size(227, 40);
            this.btnEdit.TabIndex = 27;
            this.btnEdit.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.btnEdit.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.btnEdit.BackColor = System.Drawing.Color.FromArgb(183, 50, 61);
            this.btnEdit.Text = "Edit menu";
            this.btnEdit.Name = "btnEdit";
            this.btnEdit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEdit.FlatAppearance.BorderSize = 0;
            this.btnEdit.UseVisualStyleBackColor = false;
            this.btnEdit.UseMnemonic = false;
            this.btnEdit.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnEdit.Click += new System.EventHandler(this.btnEdit_Click);
            //
            // btnRemove
            //
            this.btnRemove.Location = new System.Drawing.Point(264, 417);
            this.btnRemove.Size = new System.Drawing.Size(246, 40);
            this.btnRemove.TabIndex = 28;
            this.btnRemove.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.btnRemove.ForeColor = System.Drawing.Color.FromArgb(153, 35, 50);
            this.btnRemove.BackColor = System.Drawing.Color.FromArgb(252, 231, 231);
            this.btnRemove.Text = "Remove restaurant";
            this.btnRemove.Name = "btnRemove";
            this.btnRemove.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRemove.FlatAppearance.BorderSize = 0;
            this.btnRemove.UseVisualStyleBackColor = false;
            this.btnRemove.UseMnemonic = false;
            this.btnRemove.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRemove.Click += new System.EventHandler(this.btnRemove_Click);
            //
            // lblName
            //
            this.lblName.Location = new System.Drawing.Point(17, 59);
            this.lblName.Size = new System.Drawing.Size(324, 25);
            this.lblName.TabIndex = 29;
            this.lblName.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.lblName.ForeColor = System.Drawing.Color.FromArgb(103, 92, 88);
            this.lblName.Text = "Restaurant name";
            this.lblName.Name = "lblName";
            this.lblName.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblName.AutoEllipsis = true;
            this.lblName.UseMnemonic = false;
            //
            // txtName
            //
            this.txtName.Location = new System.Drawing.Point(17, 88);
            this.txtName.Size = new System.Drawing.Size(324, 30);
            this.txtName.TabIndex = 30;
            this.txtName.Font = new System.Drawing.Font("Segoe UI", 17F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.txtName.ForeColor = System.Drawing.Color.FromArgb(40, 38, 38);
            this.txtName.Name = "txtName";
            this.txtName.MaxLength = 250;
            this.txtName.UseSystemPasswordChar = false;
            //
            // lblEmail
            //
            this.lblEmail.Location = new System.Drawing.Point(17, 130);
            this.lblEmail.Size = new System.Drawing.Size(324, 25);
            this.lblEmail.TabIndex = 31;
            this.lblEmail.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.lblEmail.ForeColor = System.Drawing.Color.FromArgb(103, 92, 88);
            this.lblEmail.Text = "Login email";
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblEmail.AutoEllipsis = true;
            this.lblEmail.UseMnemonic = false;
            //
            // txtEmail
            //
            this.txtEmail.Location = new System.Drawing.Point(17, 159);
            this.txtEmail.Size = new System.Drawing.Size(324, 30);
            this.txtEmail.TabIndex = 32;
            this.txtEmail.Font = new System.Drawing.Font("Segoe UI", 17F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.txtEmail.ForeColor = System.Drawing.Color.FromArgb(40, 38, 38);
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.MaxLength = 250;
            this.txtEmail.UseSystemPasswordChar = false;
            //
            // lblPassword
            //
            this.lblPassword.Location = new System.Drawing.Point(17, 201);
            this.lblPassword.Size = new System.Drawing.Size(324, 25);
            this.lblPassword.TabIndex = 33;
            this.lblPassword.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.lblPassword.ForeColor = System.Drawing.Color.FromArgb(103, 92, 88);
            this.lblPassword.Text = "Password (8–128 characters)";
            this.lblPassword.Name = "lblPassword";
            this.lblPassword.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblPassword.AutoEllipsis = true;
            this.lblPassword.UseMnemonic = false;
            //
            // txtPassword
            //
            this.txtPassword.Location = new System.Drawing.Point(17, 230);
            this.txtPassword.Size = new System.Drawing.Size(324, 30);
            this.txtPassword.TabIndex = 34;
            this.txtPassword.Font = new System.Drawing.Font("Segoe UI", 17F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.txtPassword.ForeColor = System.Drawing.Color.FromArgb(40, 38, 38);
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.MaxLength = 128;
            this.txtPassword.UseSystemPasswordChar = true;
            //
            // lblCuisine
            //
            this.lblCuisine.Location = new System.Drawing.Point(17, 272);
            this.lblCuisine.Size = new System.Drawing.Size(324, 25);
            this.lblCuisine.TabIndex = 35;
            this.lblCuisine.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.lblCuisine.ForeColor = System.Drawing.Color.FromArgb(103, 92, 88);
            this.lblCuisine.Text = "Cuisine";
            this.lblCuisine.Name = "lblCuisine";
            this.lblCuisine.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblCuisine.AutoEllipsis = true;
            this.lblCuisine.UseMnemonic = false;
            //
            // txtCuisine
            //
            this.txtCuisine.Location = new System.Drawing.Point(17, 301);
            this.txtCuisine.Size = new System.Drawing.Size(324, 30);
            this.txtCuisine.TabIndex = 36;
            this.txtCuisine.Font = new System.Drawing.Font("Segoe UI", 17F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.txtCuisine.ForeColor = System.Drawing.Color.FromArgb(40, 38, 38);
            this.txtCuisine.Name = "txtCuisine";
            this.txtCuisine.MaxLength = 250;
            this.txtCuisine.UseSystemPasswordChar = false;
            //
            // lblMinutes
            //
            this.lblMinutes.Location = new System.Drawing.Point(17, 343);
            this.lblMinutes.Size = new System.Drawing.Size(145, 25);
            this.lblMinutes.TabIndex = 37;
            this.lblMinutes.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.lblMinutes.ForeColor = System.Drawing.Color.FromArgb(103, 92, 88);
            this.lblMinutes.Text = "Prep time (min)";
            this.lblMinutes.Name = "lblMinutes";
            this.lblMinutes.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblMinutes.AutoEllipsis = true;
            this.lblMinutes.UseMnemonic = false;
            //
            // numMinutes
            //
            this.numMinutes.Location = new System.Drawing.Point(17, 372);
            this.numMinutes.Size = new System.Drawing.Size(145, 32);
            this.numMinutes.TabIndex = 38;
            this.numMinutes.Font = new System.Drawing.Font("Segoe UI", 17F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.numMinutes.ForeColor = System.Drawing.Color.FromArgb(40, 38, 38);
            this.numMinutes.Name = "numMinutes";
            this.numMinutes.Maximum = new decimal(new int[] { 300, 0, 0, 0 });
            this.numMinutes.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.numMinutes.Value = new decimal(new int[] { 25, 0, 0, 0 });
            //
            // btnSave
            //
            this.btnSave.Location = new System.Drawing.Point(17, 435);
            this.btnSave.Size = new System.Drawing.Size(324, 40);
            this.btnSave.TabIndex = 39;
            this.btnSave.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.btnSave.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.btnSave.BackColor = System.Drawing.Color.FromArgb(183, 50, 61);
            this.btnSave.Text = "Save restaurant";
            this.btnSave.Name = "btnSave";
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.FlatAppearance.BorderSize = 0;
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.UseMnemonic = false;
            this.btnSave.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            //
            // RestaurantsForm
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
            this.lblArea.Name = "lblArea";
            this.lblArea.Location = new System.Drawing.Point(180, 343);
            this.lblArea.Size = new System.Drawing.Size(160, 25);
            this.lblArea.TabIndex = 39;
            this.lblArea.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblArea.Text = "Area in Dhaka";
            this.pnlDetails.Controls.Add(this.lblArea);
            this.txtArea.Name = "txtArea";
            this.txtArea.Location = new System.Drawing.Point(180, 372);
            this.txtArea.Size = new System.Drawing.Size(160, 32);
            this.txtArea.TabIndex = 39;
            this.txtArea.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.txtArea.MaxLength = 60;
            this.txtArea.Text = "Dhaka";
            this.pnlDetails.Controls.Add(this.txtArea);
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
            this.Name = "RestaurantsForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Khabar Bari  |  Restaurants";
            this.Load += new System.EventHandler(this.RestaurantsForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.numMinutes)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridList)).EndInit();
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
        private System.Windows.Forms.DataGridViewTextBoxColumn colListID;
        private System.Windows.Forms.DataGridViewTextBoxColumn colListName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colListCuisine;
        private System.Windows.Forms.DataGridViewTextBoxColumn colListTime;
        private System.Windows.Forms.DataGridView gridList;
        private System.Windows.Forms.Button btnEdit;
        private System.Windows.Forms.Button btnRemove;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.Label lblPassword;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.Label lblCuisine;
        private System.Windows.Forms.TextBox txtCuisine;
        private System.Windows.Forms.Label lblMinutes;
        private System.Windows.Forms.NumericUpDown numMinutes;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.PictureBox picLogo;
        private System.Windows.Forms.Label lblArea;
        private System.Windows.Forms.ComboBox txtArea;
    }
}
