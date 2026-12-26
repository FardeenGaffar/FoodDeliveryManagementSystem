namespace KhabarBari
{
    partial class AccountForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AccountForm));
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
            this.lblAccount = new System.Windows.Forms.Label();
            this.cmbAccount = new System.Windows.Forms.ComboBox();
            this.lblEmail = new System.Windows.Forms.Label();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.lblPassword = new System.Windows.Forms.Label();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.lblConfirm = new System.Windows.Forms.Label();
            this.txtConfirm = new System.Windows.Forms.TextBox();
            this.lblAdmin = new System.Windows.Forms.Label();
            this.txtAdmin = new System.Windows.Forms.TextBox();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnLoad = new System.Windows.Forms.Button();
            this.openTemplate = new System.Windows.Forms.OpenFileDialog();
            this.lblHelp0 = new System.Windows.Forms.Label();
            this.lblHelp1 = new System.Windows.Forms.Label();
            this.lblHelp2 = new System.Windows.Forms.Label();
            this.lblHelp3 = new System.Windows.Forms.Label();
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
            this.btnNavAccount.BackColor = System.Drawing.Color.FromArgb(40, 38, 38);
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
            this.lblTitle.Text = "Accounts";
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
            this.lblSubtitle.Text = "Change a login email or reset a password. Only active accounts appear here.";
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
            this.pnlList.Controls.Add(this.lblAccount);
            this.pnlList.Controls.Add(this.cmbAccount);
            this.pnlList.Controls.Add(this.lblEmail);
            this.pnlList.Controls.Add(this.txtEmail);
            this.pnlList.Controls.Add(this.lblPassword);
            this.pnlList.Controls.Add(this.txtPassword);
            this.pnlList.Controls.Add(this.lblConfirm);
            this.pnlList.Controls.Add(this.txtConfirm);
            this.pnlList.Controls.Add(this.lblAdmin);
            this.pnlList.Controls.Add(this.txtAdmin);
            this.pnlList.Controls.Add(this.btnSave);
            this.pnlList.Controls.Add(this.btnLoad);
            //
            // pnlDetails
            //
            this.pnlDetails.Location = new System.Drawing.Point(768, 165);
            this.pnlDetails.Size = new System.Drawing.Size(361, 500);
            this.pnlDetails.TabIndex = 19;
            this.pnlDetails.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.pnlDetails.Name = "pnlDetails";
            this.pnlDetails.Controls.Add(this.lblDetails);
            this.pnlDetails.Controls.Add(this.lblHelp0);
            this.pnlDetails.Controls.Add(this.lblHelp1);
            this.pnlDetails.Controls.Add(this.lblHelp2);
            this.pnlDetails.Controls.Add(this.lblHelp3);
            //
            // lblList
            //
            this.lblList.Location = new System.Drawing.Point(17, 11);
            this.lblList.Size = new System.Drawing.Size(497, 40);
            this.lblList.TabIndex = 20;
            this.lblList.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.lblList.ForeColor = System.Drawing.Color.FromArgb(40, 38, 38);
            this.lblList.Text = "Edit login";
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
            this.lblDetails.Text = "Updating a login";
            this.lblDetails.Name = "lblDetails";
            this.lblDetails.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblDetails.AutoEllipsis = true;
            this.lblDetails.UseMnemonic = false;
            //
            // lblAccount
            //
            this.lblAccount.Location = new System.Drawing.Point(17, 52);
            this.lblAccount.Size = new System.Drawing.Size(493, 25);
            this.lblAccount.TabIndex = 22;
            this.lblAccount.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.lblAccount.ForeColor = System.Drawing.Color.FromArgb(103, 92, 88);
            this.lblAccount.Text = "Select account";
            this.lblAccount.Name = "lblAccount";
            this.lblAccount.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblAccount.AutoEllipsis = true;
            this.lblAccount.UseMnemonic = false;
            //
            // cmbAccount
            //
            this.cmbAccount.Location = new System.Drawing.Point(17, 81);
            this.cmbAccount.Size = new System.Drawing.Size(493, 32);
            this.cmbAccount.TabIndex = 23;
            this.cmbAccount.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.cmbAccount.ForeColor = System.Drawing.Color.FromArgb(40, 38, 38);
            this.cmbAccount.Name = "cmbAccount";
            this.cmbAccount.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbAccount.DropDownWidth = 493;
            this.cmbAccount.SelectedIndexChanged += new System.EventHandler(this.cmbAccount_SelectedIndexChanged);
            //
            // lblEmail
            //
            this.lblEmail.Location = new System.Drawing.Point(17, 125);
            this.lblEmail.Size = new System.Drawing.Size(493, 25);
            this.lblEmail.TabIndex = 24;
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
            this.txtEmail.Location = new System.Drawing.Point(17, 154);
            this.txtEmail.Size = new System.Drawing.Size(493, 30);
            this.txtEmail.TabIndex = 25;
            this.txtEmail.Font = new System.Drawing.Font("Segoe UI", 17F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.txtEmail.ForeColor = System.Drawing.Color.FromArgb(40, 38, 38);
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.MaxLength = 250;
            this.txtEmail.UseSystemPasswordChar = false;
            //
            // lblPassword
            //
            this.lblPassword.Location = new System.Drawing.Point(17, 196);
            this.lblPassword.Size = new System.Drawing.Size(493, 25);
            this.lblPassword.TabIndex = 26;
            this.lblPassword.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.lblPassword.ForeColor = System.Drawing.Color.FromArgb(103, 92, 88);
            this.lblPassword.Text = "New password (optional)";
            this.lblPassword.Name = "lblPassword";
            this.lblPassword.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblPassword.AutoEllipsis = true;
            this.lblPassword.UseMnemonic = false;
            //
            // txtPassword
            //
            this.txtPassword.Location = new System.Drawing.Point(17, 225);
            this.txtPassword.Size = new System.Drawing.Size(493, 30);
            this.txtPassword.TabIndex = 27;
            this.txtPassword.Font = new System.Drawing.Font("Segoe UI", 17F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.txtPassword.ForeColor = System.Drawing.Color.FromArgb(40, 38, 38);
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.MaxLength = 128;
            this.txtPassword.UseSystemPasswordChar = true;
            //
            // lblConfirm
            //
            this.lblConfirm.Location = new System.Drawing.Point(17, 267);
            this.lblConfirm.Size = new System.Drawing.Size(493, 25);
            this.lblConfirm.TabIndex = 28;
            this.lblConfirm.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.lblConfirm.ForeColor = System.Drawing.Color.FromArgb(103, 92, 88);
            this.lblConfirm.Text = "Confirm new password";
            this.lblConfirm.Name = "lblConfirm";
            this.lblConfirm.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblConfirm.AutoEllipsis = true;
            this.lblConfirm.UseMnemonic = false;
            //
            // txtConfirm
            //
            this.txtConfirm.Location = new System.Drawing.Point(17, 296);
            this.txtConfirm.Size = new System.Drawing.Size(493, 30);
            this.txtConfirm.TabIndex = 29;
            this.txtConfirm.Font = new System.Drawing.Font("Segoe UI", 17F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.txtConfirm.ForeColor = System.Drawing.Color.FromArgb(40, 38, 38);
            this.txtConfirm.Name = "txtConfirm";
            this.txtConfirm.MaxLength = 128;
            this.txtConfirm.UseSystemPasswordChar = true;
            //
            // lblAdmin
            //
            this.lblAdmin.Location = new System.Drawing.Point(17, 338);
            this.lblAdmin.Size = new System.Drawing.Size(493, 25);
            this.lblAdmin.TabIndex = 30;
            this.lblAdmin.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.lblAdmin.ForeColor = System.Drawing.Color.FromArgb(103, 92, 88);
            this.lblAdmin.Text = "Your current admin password";
            this.lblAdmin.Name = "lblAdmin";
            this.lblAdmin.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblAdmin.AutoEllipsis = true;
            this.lblAdmin.UseMnemonic = false;
            //
            // txtAdmin
            //
            this.txtAdmin.Location = new System.Drawing.Point(17, 367);
            this.txtAdmin.Size = new System.Drawing.Size(493, 30);
            this.txtAdmin.TabIndex = 31;
            this.txtAdmin.Font = new System.Drawing.Font("Segoe UI", 17F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.txtAdmin.ForeColor = System.Drawing.Color.FromArgb(40, 38, 38);
            this.txtAdmin.Name = "txtAdmin";
            this.txtAdmin.MaxLength = 128;
            this.txtAdmin.UseSystemPasswordChar = true;
            //
            // btnSave
            //
            this.btnSave.Location = new System.Drawing.Point(17, 430);
            this.btnSave.Size = new System.Drawing.Size(237, 40);
            this.btnSave.TabIndex = 32;
            this.btnSave.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.btnSave.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.btnSave.BackColor = System.Drawing.Color.FromArgb(183, 50, 61);
            this.btnSave.Text = "Save changes";
            this.btnSave.Name = "btnSave";
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.FlatAppearance.BorderSize = 0;
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.UseMnemonic = false;
            this.btnSave.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            //
            // btnLoad
            //
            this.btnLoad.Location = new System.Drawing.Point(270, 430);
            this.btnLoad.Size = new System.Drawing.Size(239, 40);
            this.btnLoad.TabIndex = 33;
            this.btnLoad.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.btnLoad.ForeColor = System.Drawing.Color.FromArgb(40, 38, 38);
            this.btnLoad.BackColor = System.Drawing.Color.FromArgb(249, 235, 221);
            this.btnLoad.Text = "Load TXT";
            this.btnLoad.Name = "btnLoad";
            this.btnLoad.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLoad.FlatAppearance.BorderSize = 0;
            this.btnLoad.UseVisualStyleBackColor = false;
            this.btnLoad.UseMnemonic = false;
            this.btnLoad.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLoad.Click += new System.EventHandler(this.btnLoad_Click);
            //
            // openTemplate
            //
            this.openTemplate.Filter = "Text files (*.txt)|*.txt";
            this.openTemplate.Title = "Load one account update";
            //
            // lblHelp0
            //
            this.lblHelp0.Location = new System.Drawing.Point(18, 65);
            this.lblHelp0.Size = new System.Drawing.Size(316, 86);
            this.lblHelp0.TabIndex = 35;
            this.lblHelp0.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblHelp0.ForeColor = System.Drawing.Color.FromArgb(103, 92, 88);
            this.lblHelp0.Text = "1. Choose an account or load the TXT template for review.";
            this.lblHelp0.Name = "lblHelp0";
            this.lblHelp0.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblHelp0.AutoEllipsis = true;
            this.lblHelp0.UseMnemonic = false;
            //
            // lblHelp1
            //
            this.lblHelp1.Location = new System.Drawing.Point(18, 163);
            this.lblHelp1.Size = new System.Drawing.Size(316, 86);
            this.lblHelp1.TabIndex = 36;
            this.lblHelp1.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblHelp1.ForeColor = System.Drawing.Color.FromArgb(103, 92, 88);
            this.lblHelp1.Text = "2. Edit the email or enter a password of 8 to 128 characters twice.";
            this.lblHelp1.Name = "lblHelp1";
            this.lblHelp1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblHelp1.AutoEllipsis = true;
            this.lblHelp1.UseMnemonic = false;
            //
            // lblHelp2
            //
            this.lblHelp2.Location = new System.Drawing.Point(18, 261);
            this.lblHelp2.Size = new System.Drawing.Size(316, 86);
            this.lblHelp2.TabIndex = 37;
            this.lblHelp2.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblHelp2.ForeColor = System.Drawing.Color.FromArgb(103, 92, 88);
            this.lblHelp2.Text = "3. Confirm with your admin password. The edited account will be signed out.";
            this.lblHelp2.Name = "lblHelp2";
            this.lblHelp2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblHelp2.AutoEllipsis = true;
            this.lblHelp2.UseMnemonic = false;
            //
            // lblHelp3
            //
            this.lblHelp3.Location = new System.Drawing.Point(18, 359);
            this.lblHelp3.Size = new System.Drawing.Size(316, 86);
            this.lblHelp3.TabIndex = 38;
            this.lblHelp3.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.lblHelp3.ForeColor = System.Drawing.Color.FromArgb(54, 100, 77);
            this.lblHelp3.Text = "Keep passwords out of shared TXT files.";
            this.lblHelp3.Name = "lblHelp3";
            this.lblHelp3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblHelp3.AutoEllipsis = true;
            this.lblHelp3.UseMnemonic = false;
            //
            // AccountForm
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
            this.Name = "AccountForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Khabar Bari  |  Accounts";
            this.Load += new System.EventHandler(this.AccountForm_Load);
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
        private System.Windows.Forms.Label lblAccount;
        private System.Windows.Forms.ComboBox cmbAccount;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.Label lblPassword;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.Label lblConfirm;
        private System.Windows.Forms.TextBox txtConfirm;
        private System.Windows.Forms.Label lblAdmin;
        private System.Windows.Forms.TextBox txtAdmin;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnLoad;
        private System.Windows.Forms.OpenFileDialog openTemplate;
        private System.Windows.Forms.Label lblHelp0;
        private System.Windows.Forms.Label lblHelp1;
        private System.Windows.Forms.Label lblHelp2;
        private System.Windows.Forms.Label lblHelp3;
        private System.Windows.Forms.PictureBox picLogo;
    }
}
