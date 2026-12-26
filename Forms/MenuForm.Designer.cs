namespace KhabarBari
{
    partial class MenuForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MenuForm));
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
            this.colMenuDish = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colMenuPrice = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.gridMenu = new System.Windows.Forms.DataGridView();
            this.lblQuantity = new System.Windows.Forms.Label();
            this.numQuantity = new System.Windows.Forms.NumericUpDown();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnBack = new System.Windows.Forms.Button();
            this.txtCart = new System.Windows.Forms.TextBox();
            this.lblSubtotal = new System.Windows.Forms.Label();
            this.btnReview = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.gridMenu)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numQuantity)).BeginInit();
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
            this.lblTitle.Text = "Restaurant menu";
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
            this.lblSubtitle.Text = "Choose a dish and quantity, then add it to your cart.";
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
            this.pnlList.Controls.Add(this.gridMenu);
            this.pnlList.Controls.Add(this.lblQuantity);
            this.pnlList.Controls.Add(this.numQuantity);
            this.pnlList.Controls.Add(this.btnAdd);
            this.pnlList.Controls.Add(this.btnBack);
            //
            // pnlDetails
            //
            this.pnlDetails.Location = new System.Drawing.Point(768, 165);
            this.pnlDetails.Size = new System.Drawing.Size(361, 500);
            this.pnlDetails.TabIndex = 17;
            this.pnlDetails.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.pnlDetails.Name = "pnlDetails";
            this.pnlDetails.Controls.Add(this.lblDetails);
            this.pnlDetails.Controls.Add(this.txtCart);
            this.pnlDetails.Controls.Add(this.lblSubtotal);
            this.pnlDetails.Controls.Add(this.btnReview);
            //
            // lblList
            //
            this.lblList.Location = new System.Drawing.Point(17, 11);
            this.lblList.Size = new System.Drawing.Size(497, 40);
            this.lblList.TabIndex = 18;
            this.lblList.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.lblList.ForeColor = System.Drawing.Color.FromArgb(40, 38, 38);
            this.lblList.Text = "Menu";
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
            this.lblDetails.Text = "Your cart";
            this.lblDetails.Name = "lblDetails";
            this.lblDetails.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblDetails.AutoEllipsis = true;
            this.lblDetails.UseMnemonic = false;
            //
            // colMenuDish
            //
            this.colMenuDish.Name = "colMenuDish";
            this.colMenuDish.HeaderText = "Dish";
            this.colMenuDish.Width = 334;
            this.colMenuDish.ReadOnly = true;
            this.colMenuDish.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            //
            // colMenuPrice
            //
            this.colMenuPrice.Name = "colMenuPrice";
            this.colMenuPrice.HeaderText = "Price (Tk)";
            this.colMenuPrice.Width = 134;
            this.colMenuPrice.ReadOnly = true;
            this.colMenuPrice.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            //
            // gridMenu
            //
            this.gridMenu.Location = new System.Drawing.Point(17, 64);
            this.gridMenu.Size = new System.Drawing.Size(495, 303);
            this.gridMenu.TabIndex = 22;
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
            this.gridMenu.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { this.colMenuDish, this.colMenuPrice });
            //
            // lblQuantity
            //
            this.lblQuantity.Location = new System.Drawing.Point(18, 395);
            this.lblQuantity.Size = new System.Drawing.Size(128, 25);
            this.lblQuantity.TabIndex = 23;
            this.lblQuantity.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.lblQuantity.ForeColor = System.Drawing.Color.FromArgb(103, 92, 88);
            this.lblQuantity.Text = "Quantity";
            this.lblQuantity.Name = "lblQuantity";
            this.lblQuantity.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblQuantity.AutoEllipsis = true;
            this.lblQuantity.UseMnemonic = false;
            //
            // numQuantity
            //
            this.numQuantity.Location = new System.Drawing.Point(18, 424);
            this.numQuantity.Size = new System.Drawing.Size(128, 32);
            this.numQuantity.TabIndex = 24;
            this.numQuantity.Font = new System.Drawing.Font("Segoe UI", 17F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.numQuantity.ForeColor = System.Drawing.Color.FromArgb(40, 38, 38);
            this.numQuantity.Name = "numQuantity";
            this.numQuantity.Maximum = new decimal(new int[] { 99, 0, 0, 0 });
            this.numQuantity.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.numQuantity.Value = new decimal(new int[] { 1, 0, 0, 0 });
            //
            // btnAdd
            //
            this.btnAdd.Location = new System.Drawing.Point(170, 418);
            this.btnAdd.Size = new System.Drawing.Size(171, 40);
            this.btnAdd.TabIndex = 25;
            this.btnAdd.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.btnAdd.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.btnAdd.BackColor = System.Drawing.Color.FromArgb(183, 50, 61);
            this.btnAdd.Text = "Add to cart";
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAdd.FlatAppearance.BorderSize = 0;
            this.btnAdd.UseVisualStyleBackColor = false;
            this.btnAdd.UseMnemonic = false;
            this.btnAdd.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            //
            // btnBack
            //
            this.btnBack.Location = new System.Drawing.Point(350, 418);
            this.btnBack.Size = new System.Drawing.Size(158, 40);
            this.btnBack.TabIndex = 26;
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
            // txtCart
            //
            this.txtCart.Location = new System.Drawing.Point(18, 65);
            this.txtCart.Size = new System.Drawing.Size(325, 272);
            this.txtCart.TabIndex = 27;
            this.txtCart.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.txtCart.ForeColor = System.Drawing.Color.FromArgb(40, 38, 38);
            this.txtCart.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.txtCart.Name = "txtCart";
            this.txtCart.Multiline = true;
            this.txtCart.ReadOnly = true;
            this.txtCart.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtCart.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtCart.TabStop = false;
            //
            // lblSubtotal
            //
            this.lblSubtotal.Location = new System.Drawing.Point(18, 354);
            this.lblSubtotal.Size = new System.Drawing.Size(325, 37);
            this.lblSubtotal.TabIndex = 28;
            this.lblSubtotal.Font = new System.Drawing.Font("Segoe UI", 17F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.lblSubtotal.ForeColor = System.Drawing.Color.FromArgb(40, 38, 38);
            this.lblSubtotal.Text = "Subtotal";
            this.lblSubtotal.Name = "lblSubtotal";
            this.lblSubtotal.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblSubtotal.AutoEllipsis = true;
            this.lblSubtotal.UseMnemonic = false;
            //
            // btnReview
            //
            this.btnReview.Location = new System.Drawing.Point(18, 416);
            this.btnReview.Size = new System.Drawing.Size(325, 40);
            this.btnReview.TabIndex = 29;
            this.btnReview.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.btnReview.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.btnReview.BackColor = System.Drawing.Color.FromArgb(183, 50, 61);
            this.btnReview.Text = "Review cart";
            this.btnReview.Name = "btnReview";
            this.btnReview.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReview.FlatAppearance.BorderSize = 0;
            this.btnReview.UseVisualStyleBackColor = false;
            this.btnReview.UseMnemonic = false;
            this.btnReview.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnReview.Click += new System.EventHandler(this.btnReview_Click);
            //
            // MenuForm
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
            this.Name = "MenuForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Khabar Bari  |  Restaurant menu";
            this.Load += new System.EventHandler(this.MenuForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.numQuantity)).EndInit();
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
        private System.Windows.Forms.DataGridViewTextBoxColumn colMenuDish;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMenuPrice;
        private System.Windows.Forms.DataGridView gridMenu;
        private System.Windows.Forms.Label lblQuantity;
        private System.Windows.Forms.NumericUpDown numQuantity;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnBack;
        private System.Windows.Forms.TextBox txtCart;
        private System.Windows.Forms.Label lblSubtotal;
        private System.Windows.Forms.Button btnReview;
        private System.Windows.Forms.PictureBox picLogo;
    }
}
