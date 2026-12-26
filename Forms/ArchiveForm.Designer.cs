namespace KhabarBari
{
    partial class ArchiveForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ArchiveForm));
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
            this.picLogo = new System.Windows.Forms.PictureBox();
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblHeader = new System.Windows.Forms.Label();
            this.lblIdentity = new System.Windows.Forms.Label();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblSubtitle = new System.Windows.Forms.Label();
            this.refreshTimer = new System.Windows.Forms.Timer(this.components);
            this.pnlArchive = new System.Windows.Forms.Panel();
            this.gridArchive = new System.Windows.Forms.DataGridView();
            this.colArchiveType = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colArchiveDescription = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colArchiveNote = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblHint = new System.Windows.Forms.Label();
            this.btnRestore = new System.Windows.Forms.Button();
            this.pnlSidebar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picLogo)).BeginInit();
            this.pnlHeader.SuspendLayout();
            this.pnlArchive.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridArchive)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlSidebar
            // 
            this.pnlSidebar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(183)))), ((int)(((byte)(50)))), ((int)(((byte)(61)))));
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
            this.pnlSidebar.Controls.Add(this.picLogo);
            this.pnlSidebar.Location = new System.Drawing.Point(0, 0);
            this.pnlSidebar.Name = "pnlSidebar";
            this.pnlSidebar.Size = new System.Drawing.Size(192, 690);
            this.pnlSidebar.TabIndex = 0;
            // 
            // lblBrand
            // 
            this.lblBrand.AutoEllipsis = true;
            this.lblBrand.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.lblBrand.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.lblBrand.Location = new System.Drawing.Point(58, 15);
            this.lblBrand.Name = "lblBrand";
            this.lblBrand.Size = new System.Drawing.Size(132, 52);
            this.lblBrand.TabIndex = 1;
            this.lblBrand.Text = "KhabarBari";
            this.lblBrand.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblBrand.UseMnemonic = false;
            // 
            // pnlAccent
            // 
            this.pnlAccent.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(161)))), ((int)(((byte)(128)))));
            this.pnlAccent.Location = new System.Drawing.Point(17, 79);
            this.pnlAccent.Name = "pnlAccent";
            this.pnlAccent.Size = new System.Drawing.Size(158, 2);
            this.pnlAccent.TabIndex = 2;
            // 
            // lblWorkspace
            // 
            this.lblWorkspace.AutoEllipsis = true;
            this.lblWorkspace.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.lblWorkspace.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(249)))), ((int)(((byte)(235)))), ((int)(((byte)(221)))));
            this.lblWorkspace.Location = new System.Drawing.Point(19, 106);
            this.lblWorkspace.Name = "lblWorkspace";
            this.lblWorkspace.Size = new System.Drawing.Size(161, 22);
            this.lblWorkspace.TabIndex = 3;
            this.lblWorkspace.Text = "WORKSPACE";
            this.lblWorkspace.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblWorkspace.UseMnemonic = false;
            // 
            // lblRole
            // 
            this.lblRole.AutoEllipsis = true;
            this.lblRole.Font = new System.Drawing.Font("Segoe UI", 21F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.lblRole.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.lblRole.Location = new System.Drawing.Point(19, 133);
            this.lblRole.Name = "lblRole";
            this.lblRole.Size = new System.Drawing.Size(161, 39);
            this.lblRole.TabIndex = 4;
            this.lblRole.Text = "Admin";
            this.lblRole.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblRole.UseMnemonic = false;
            // 
            // btnNavOverview
            // 
            this.btnNavOverview.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(183)))), ((int)(((byte)(50)))), ((int)(((byte)(61)))));
            this.btnNavOverview.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNavOverview.FlatAppearance.BorderSize = 0;
            this.btnNavOverview.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavOverview.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.btnNavOverview.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnNavOverview.Location = new System.Drawing.Point(13, 201);
            this.btnNavOverview.Name = "btnNavOverview";
            this.btnNavOverview.Padding = new System.Windows.Forms.Padding(12, 0, 0, 0);
            this.btnNavOverview.Size = new System.Drawing.Size(166, 43);
            this.btnNavOverview.TabIndex = 5;
            this.btnNavOverview.Text = "Overview";
            this.btnNavOverview.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavOverview.UseMnemonic = false;
            this.btnNavOverview.UseVisualStyleBackColor = false;
            this.btnNavOverview.Click += new System.EventHandler(this.btnNavOverview_Click);
            // 
            // btnNavRestaurants
            // 
            this.btnNavRestaurants.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(183)))), ((int)(((byte)(50)))), ((int)(((byte)(61)))));
            this.btnNavRestaurants.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNavRestaurants.FlatAppearance.BorderSize = 0;
            this.btnNavRestaurants.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavRestaurants.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.btnNavRestaurants.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnNavRestaurants.Location = new System.Drawing.Point(13, 255);
            this.btnNavRestaurants.Name = "btnNavRestaurants";
            this.btnNavRestaurants.Padding = new System.Windows.Forms.Padding(12, 0, 0, 0);
            this.btnNavRestaurants.Size = new System.Drawing.Size(166, 43);
            this.btnNavRestaurants.TabIndex = 6;
            this.btnNavRestaurants.Text = "Restaurants";
            this.btnNavRestaurants.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavRestaurants.UseMnemonic = false;
            this.btnNavRestaurants.UseVisualStyleBackColor = false;
            this.btnNavRestaurants.Click += new System.EventHandler(this.btnNavRestaurants_Click);
            // 
            // btnNavRiders
            // 
            this.btnNavRiders.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(183)))), ((int)(((byte)(50)))), ((int)(((byte)(61)))));
            this.btnNavRiders.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNavRiders.FlatAppearance.BorderSize = 0;
            this.btnNavRiders.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavRiders.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.btnNavRiders.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnNavRiders.Location = new System.Drawing.Point(13, 309);
            this.btnNavRiders.Name = "btnNavRiders";
            this.btnNavRiders.Padding = new System.Windows.Forms.Padding(12, 0, 0, 0);
            this.btnNavRiders.Size = new System.Drawing.Size(166, 43);
            this.btnNavRiders.TabIndex = 7;
            this.btnNavRiders.Text = "Riders";
            this.btnNavRiders.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavRiders.UseMnemonic = false;
            this.btnNavRiders.UseVisualStyleBackColor = false;
            this.btnNavRiders.Click += new System.EventHandler(this.btnNavRiders_Click);
            // 
            // btnNavAccount
            // 
            this.btnNavAccount.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(183)))), ((int)(((byte)(50)))), ((int)(((byte)(61)))));
            this.btnNavAccount.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNavAccount.FlatAppearance.BorderSize = 0;
            this.btnNavAccount.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavAccount.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.btnNavAccount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnNavAccount.Location = new System.Drawing.Point(13, 363);
            this.btnNavAccount.Name = "btnNavAccount";
            this.btnNavAccount.Padding = new System.Windows.Forms.Padding(12, 0, 0, 0);
            this.btnNavAccount.Size = new System.Drawing.Size(166, 43);
            this.btnNavAccount.TabIndex = 8;
            this.btnNavAccount.Text = "Accounts";
            this.btnNavAccount.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavAccount.UseMnemonic = false;
            this.btnNavAccount.UseVisualStyleBackColor = false;
            this.btnNavAccount.Click += new System.EventHandler(this.btnNavAccount_Click);
            // 
            // btnNavArchive
            // 
            this.btnNavArchive.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(38)))), ((int)(((byte)(38)))));
            this.btnNavArchive.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNavArchive.FlatAppearance.BorderSize = 0;
            this.btnNavArchive.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavArchive.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.btnNavArchive.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnNavArchive.Location = new System.Drawing.Point(13, 417);
            this.btnNavArchive.Name = "btnNavArchive";
            this.btnNavArchive.Padding = new System.Windows.Forms.Padding(12, 0, 0, 0);
            this.btnNavArchive.Size = new System.Drawing.Size(166, 43);
            this.btnNavArchive.TabIndex = 9;
            this.btnNavArchive.Text = "Archive";
            this.btnNavArchive.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavArchive.UseMnemonic = false;
            this.btnNavArchive.UseVisualStyleBackColor = false;
            this.btnNavArchive.Click += new System.EventHandler(this.btnNavArchive_Click);
            // 
            // btnLogout
            // 
            this.btnLogout.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(249)))), ((int)(((byte)(235)))), ((int)(((byte)(221)))));
            this.btnLogout.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLogout.FlatAppearance.BorderSize = 0;
            this.btnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogout.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.btnLogout.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(38)))), ((int)(((byte)(38)))));
            this.btnLogout.Location = new System.Drawing.Point(13, 631);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new System.Drawing.Size(166, 40);
            this.btnLogout.TabIndex = 10;
            this.btnLogout.Text = "Sign out";
            this.btnLogout.UseMnemonic = false;
            this.btnLogout.UseVisualStyleBackColor = false;
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);
            // 
            // picLogo
            // 
            this.picLogo.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.picLogo.Image = ((System.Drawing.Image)(resources.GetObject("picLogo.Image")));
            this.picLogo.Location = new System.Drawing.Point(10, 18);
            this.picLogo.Name = "picLogo";
            this.picLogo.Size = new System.Drawing.Size(46, 46);
            this.picLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picLogo.TabIndex = 39;
            this.picLogo.TabStop = false;
            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.pnlHeader.Controls.Add(this.lblHeader);
            this.pnlHeader.Controls.Add(this.lblIdentity);
            this.pnlHeader.Controls.Add(this.btnRefresh);
            this.pnlHeader.Location = new System.Drawing.Point(192, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(968, 64);
            this.pnlHeader.TabIndex = 11;
            // 
            // lblHeader
            // 
            this.lblHeader.AutoEllipsis = true;
            this.lblHeader.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.lblHeader.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(103)))), ((int)(((byte)(92)))), ((int)(((byte)(88)))));
            this.lblHeader.Location = new System.Drawing.Point(25, 7);
            this.lblHeader.Name = "lblHeader";
            this.lblHeader.Size = new System.Drawing.Size(760, 20);
            this.lblHeader.TabIndex = 12;
            this.lblHeader.Text = "SIGNED IN AS";
            this.lblHeader.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblHeader.UseMnemonic = false;
            // 
            // lblIdentity
            // 
            this.lblIdentity.AutoEllipsis = true;
            this.lblIdentity.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.lblIdentity.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(38)))), ((int)(((byte)(38)))));
            this.lblIdentity.Location = new System.Drawing.Point(25, 27);
            this.lblIdentity.Name = "lblIdentity";
            this.lblIdentity.Size = new System.Drawing.Size(780, 29);
            this.lblIdentity.TabIndex = 13;
            this.lblIdentity.Text = "Account name";
            this.lblIdentity.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblIdentity.UseMnemonic = false;
            // 
            // btnRefresh
            // 
            this.btnRefresh.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(249)))), ((int)(((byte)(235)))), ((int)(((byte)(221)))));
            this.btnRefresh.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRefresh.FlatAppearance.BorderSize = 0;
            this.btnRefresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefresh.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.btnRefresh.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(38)))), ((int)(((byte)(38)))));
            this.btnRefresh.Location = new System.Drawing.Point(829, 13);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(113, 37);
            this.btnRefresh.TabIndex = 14;
            this.btnRefresh.Text = "Refresh";
            this.btnRefresh.UseMnemonic = false;
            this.btnRefresh.UseVisualStyleBackColor = false;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // lblTitle
            // 
            this.lblTitle.AutoEllipsis = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 27F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(38)))), ((int)(((byte)(38)))));
            this.lblTitle.Location = new System.Drawing.Point(219, 78);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(640, 44);
            this.lblTitle.TabIndex = 15;
            this.lblTitle.Text = "Archive";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblTitle.UseMnemonic = false;
            // 
            // lblSubtitle
            // 
            this.lblSubtitle.AutoEllipsis = true;
            this.lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(103)))), ((int)(((byte)(92)))), ((int)(((byte)(88)))));
            this.lblSubtitle.Location = new System.Drawing.Point(220, 125);
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.Size = new System.Drawing.Size(905, 26);
            this.lblSubtitle.TabIndex = 16;
            this.lblSubtitle.Text = "Restore a delivered order, restaurant or rider.";
            this.lblSubtitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblSubtitle.UseMnemonic = false;
            // 
            // refreshTimer
            // 
            this.refreshTimer.Interval = 1500;
            this.refreshTimer.Tick += new System.EventHandler(this.refreshTimer_Tick);
            // 
            // pnlArchive
            // 
            this.pnlArchive.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.pnlArchive.Controls.Add(this.gridArchive);
            this.pnlArchive.Controls.Add(this.lblHint);
            this.pnlArchive.Controls.Add(this.btnRestore);
            this.pnlArchive.Location = new System.Drawing.Point(220, 165);
            this.pnlArchive.Name = "pnlArchive";
            this.pnlArchive.Size = new System.Drawing.Size(909, 500);
            this.pnlArchive.TabIndex = 18;
            // 
            // gridArchive
            // 
            this.gridArchive.AllowUserToAddRows = false;
            this.gridArchive.AllowUserToDeleteRows = false;
            this.gridArchive.AllowUserToResizeRows = false;
            this.gridArchive.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.gridArchive.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.gridArchive.ColumnHeadersHeight = 36;
            this.gridArchive.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.gridArchive.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colArchiveType,
            this.colArchiveDescription,
            this.colArchiveNote});
            this.gridArchive.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.gridArchive.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(209)))), ((int)(((byte)(224)))), ((int)(((byte)(221)))));
            this.gridArchive.Location = new System.Drawing.Point(17, 26);
            this.gridArchive.MultiSelect = false;
            this.gridArchive.Name = "gridArchive";
            this.gridArchive.ReadOnly = true;
            this.gridArchive.RowHeadersVisible = false;
            this.gridArchive.RowHeadersWidth = 51;
            this.gridArchive.RowTemplate.Height = 38;
            this.gridArchive.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.gridArchive.Size = new System.Drawing.Size(875, 366);
            this.gridArchive.TabIndex = 22;
            // 
            // colArchiveType
            // 
            this.colArchiveType.HeaderText = "Type";
            this.colArchiveType.MinimumWidth = 6;
            this.colArchiveType.Name = "colArchiveType";
            this.colArchiveType.ReadOnly = true;
            this.colArchiveType.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colArchiveType.Width = 155;
            // 
            // colArchiveDescription
            // 
            this.colArchiveDescription.HeaderText = "Record";
            this.colArchiveDescription.MinimumWidth = 6;
            this.colArchiveDescription.Name = "colArchiveDescription";
            this.colArchiveDescription.ReadOnly = true;
            this.colArchiveDescription.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colArchiveDescription.Width = 330;
            // 
            // colArchiveNote
            // 
            this.colArchiveNote.HeaderText = "Details";
            this.colArchiveNote.MinimumWidth = 6;
            this.colArchiveNote.Name = "colArchiveNote";
            this.colArchiveNote.ReadOnly = true;
            this.colArchiveNote.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colArchiveNote.Width = 350;
            // 
            // lblHint
            // 
            this.lblHint.AutoEllipsis = true;
            this.lblHint.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblHint.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(103)))), ((int)(((byte)(92)))), ((int)(((byte)(88)))));
            this.lblHint.Location = new System.Drawing.Point(17, 414);
            this.lblHint.Name = "lblHint";
            this.lblHint.Size = new System.Drawing.Size(593, 48);
            this.lblHint.TabIndex = 23;
            this.lblHint.Text = "Restored accounts can sign in with their existing password.";
            this.lblHint.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblHint.UseMnemonic = false;
            // 
            // btnRestore
            // 
            this.btnRestore.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(183)))), ((int)(((byte)(50)))), ((int)(((byte)(61)))));
            this.btnRestore.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRestore.FlatAppearance.BorderSize = 0;
            this.btnRestore.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRestore.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.btnRestore.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnRestore.Location = new System.Drawing.Point(636, 416);
            this.btnRestore.Name = "btnRestore";
            this.btnRestore.Size = new System.Drawing.Size(237, 40);
            this.btnRestore.TabIndex = 24;
            this.btnRestore.Text = "Restore selected";
            this.btnRestore.UseMnemonic = false;
            this.btnRestore.UseVisualStyleBackColor = false;
            this.btnRestore.Click += new System.EventHandler(this.btnRestore_Click);
            // 
            // ArchiveForm
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.AutoScroll = true;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(251)))), ((int)(((byte)(245)))), ((int)(((byte)(238)))));
            this.ClientSize = new System.Drawing.Size(1160, 690);
            this.Controls.Add(this.pnlSidebar);
            this.Controls.Add(this.pnlHeader);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.lblSubtitle);
            this.Controls.Add(this.pnlArchive);
            this.MinimumSize = new System.Drawing.Size(760, 500);
            this.Name = "ArchiveForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Khabar Bari  |  Archive";
            this.Load += new System.EventHandler(this.ArchiveForm_Load);
            this.pnlSidebar.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.picLogo)).EndInit();
            this.pnlHeader.ResumeLayout(false);
            this.pnlArchive.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gridArchive)).EndInit();
            this.ResumeLayout(false);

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
        private System.Windows.Forms.Panel pnlArchive;
        private System.Windows.Forms.DataGridViewTextBoxColumn colArchiveType;
        private System.Windows.Forms.DataGridViewTextBoxColumn colArchiveDescription;
        private System.Windows.Forms.DataGridViewTextBoxColumn colArchiveNote;
        private System.Windows.Forms.DataGridView gridArchive;
        private System.Windows.Forms.Label lblHint;
        private System.Windows.Forms.Button btnRestore;
        private System.Windows.Forms.PictureBox picLogo;
    }
}
