namespace KhabarBari
{
    partial class CartForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(CartForm));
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
            this.colCartStore = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCartDish = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCartCount = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCartPrice = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.gridCart = new System.Windows.Forms.DataGridView();
            this.btnLess = new System.Windows.Forms.Button();
            this.btnMore = new System.Windows.Forms.Button();
            this.btnRemove = new System.Windows.Forms.Button();
            this.btnBrowse = new System.Windows.Forms.Button();
            this.lblSubtotal = new System.Windows.Forms.Label();
            this.lblDelivery = new System.Windows.Forms.Label();
            this.lblTotal = new System.Windows.Forms.Label();
            this.lblAddress = new System.Windows.Forms.Label();
            this.txtAddress = new System.Windows.Forms.TextBox();
            this.lblMethod = new System.Windows.Forms.Label();
            this.btnPlace = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.gridCart)).BeginInit();
            this.pnlSidebar.SuspendLayout();
            this.pnlAccent.SuspendLayout();
            this.pnlHeader.SuspendLayout();
            this.pnlList.SuspendLayout();
            this.pnlDetails.SuspendLayout();
            this.picLogo = new System.Windows.Forms.PictureBox();
            this.lblZone = new System.Windows.Forms.Label();
            this.cmbZone = new System.Windows.Forms.ComboBox();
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
            this.btnNavCart.BackColor = System.Drawing.Color.FromArgb(40, 38, 38);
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
            this.lblTitle.Text = "Cart & checkout";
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
            this.lblSubtitle.Text = "Each restaurant receives a separate order. Delivery costs Tk 50 per restaurant.";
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
            this.pnlList.Size = new System.Drawing.Size(569, 500);
            this.pnlList.TabIndex = 16;
            this.pnlList.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.pnlList.Name = "pnlList";
            this.pnlList.Controls.Add(this.lblList);
            this.pnlList.Controls.Add(this.gridCart);
            this.pnlList.Controls.Add(this.btnLess);
            this.pnlList.Controls.Add(this.btnMore);
            this.pnlList.Controls.Add(this.btnRemove);
            this.pnlList.Controls.Add(this.btnBrowse);
            //
            // pnlDetails
            //
            this.pnlDetails.Location = new System.Drawing.Point(807, 165);
            this.pnlDetails.Size = new System.Drawing.Size(322, 500);
            this.pnlDetails.TabIndex = 17;
            this.pnlDetails.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.pnlDetails.Name = "pnlDetails";
            this.pnlDetails.Controls.Add(this.lblDetails);
            this.pnlDetails.Controls.Add(this.lblSubtotal);
            this.pnlDetails.Controls.Add(this.lblDelivery);
            this.pnlDetails.Controls.Add(this.lblTotal);
            this.pnlDetails.Controls.Add(this.lblAddress);
            this.pnlDetails.Controls.Add(this.txtAddress);
            this.pnlDetails.Controls.Add(this.lblMethod);
            this.pnlDetails.Controls.Add(this.btnPlace);
            //
            // lblList
            //
            this.lblList.Location = new System.Drawing.Point(17, 11);
            this.lblList.Size = new System.Drawing.Size(536, 40);
            this.lblList.TabIndex = 18;
            this.lblList.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.lblList.ForeColor = System.Drawing.Color.FromArgb(40, 38, 38);
            this.lblList.Text = "Items in your cart";
            this.lblList.Name = "lblList";
            this.lblList.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblList.AutoEllipsis = true;
            this.lblList.UseMnemonic = false;
            //
            // lblDetails
            //
            this.lblDetails.Location = new System.Drawing.Point(17, 11);
            this.lblDetails.Size = new System.Drawing.Size(290, 40);
            this.lblDetails.TabIndex = 19;
            this.lblDetails.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.lblDetails.ForeColor = System.Drawing.Color.FromArgb(40, 38, 38);
            this.lblDetails.Text = "Order summary";
            this.lblDetails.Name = "lblDetails";
            this.lblDetails.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblDetails.AutoEllipsis = true;
            this.lblDetails.UseMnemonic = false;
            //
            // colCartStore
            //
            this.colCartStore.Name = "colCartStore";
            this.colCartStore.HeaderText = "Restaurant";
            this.colCartStore.Width = 150;
            this.colCartStore.ReadOnly = true;
            this.colCartStore.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            //
            // colCartDish
            //
            this.colCartDish.Name = "colCartDish";
            this.colCartDish.HeaderText = "Dish";
            this.colCartDish.Width = 209;
            this.colCartDish.ReadOnly = true;
            this.colCartDish.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            //
            // colCartCount
            //
            this.colCartCount.Name = "colCartCount";
            this.colCartCount.HeaderText = "Qty";
            this.colCartCount.Width = 56;
            this.colCartCount.ReadOnly = true;
            this.colCartCount.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            //
            // colCartPrice
            //
            this.colCartPrice.Name = "colCartPrice";
            this.colCartPrice.HeaderText = "Tk";
            this.colCartPrice.Width = 90;
            this.colCartPrice.ReadOnly = true;
            this.colCartPrice.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            //
            // gridCart
            //
            this.gridCart.Location = new System.Drawing.Point(16, 62);
            this.gridCart.Size = new System.Drawing.Size(534, 326);
            this.gridCart.TabIndex = 24;
            this.gridCart.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.gridCart.ForeColor = System.Drawing.Color.FromArgb(40, 38, 38);
            this.gridCart.Name = "gridCart";
            this.gridCart.AllowUserToAddRows = false;
            this.gridCart.AllowUserToDeleteRows = false;
            this.gridCart.AllowUserToResizeRows = false;
            this.gridCart.BackgroundColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.gridCart.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.gridCart.GridColor = System.Drawing.Color.FromArgb(209, 224, 221);
            this.gridCart.MultiSelect = false;
            this.gridCart.ReadOnly = true;
            this.gridCart.RowHeadersVisible = false;
            this.gridCart.RowTemplate.Height = 38;
            this.gridCart.ColumnHeadersHeight = 36;
            this.gridCart.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.gridCart.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.gridCart.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { this.colCartStore, this.colCartDish, this.colCartCount, this.colCartPrice });
            //
            // btnLess
            //
            this.btnLess.Location = new System.Drawing.Point(16, 417);
            this.btnLess.Size = new System.Drawing.Size(77, 43);
            this.btnLess.TabIndex = 25;
            this.btnLess.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.btnLess.ForeColor = System.Drawing.Color.FromArgb(40, 38, 38);
            this.btnLess.BackColor = System.Drawing.Color.FromArgb(249, 235, 221);
            this.btnLess.Text = "− 1";
            this.btnLess.Name = "btnLess";
            this.btnLess.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLess.FlatAppearance.BorderSize = 0;
            this.btnLess.UseVisualStyleBackColor = false;
            this.btnLess.UseMnemonic = false;
            this.btnLess.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLess.Click += new System.EventHandler(this.btnLess_Click);
            //
            // btnMore
            //
            this.btnMore.Location = new System.Drawing.Point(103, 417);
            this.btnMore.Size = new System.Drawing.Size(77, 43);
            this.btnMore.TabIndex = 26;
            this.btnMore.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.btnMore.ForeColor = System.Drawing.Color.FromArgb(40, 38, 38);
            this.btnMore.BackColor = System.Drawing.Color.FromArgb(249, 235, 221);
            this.btnMore.Text = "+ 1";
            this.btnMore.Name = "btnMore";
            this.btnMore.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMore.FlatAppearance.BorderSize = 0;
            this.btnMore.UseVisualStyleBackColor = false;
            this.btnMore.UseMnemonic = false;
            this.btnMore.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnMore.Click += new System.EventHandler(this.btnMore_Click);
            //
            // btnRemove
            //
            this.btnRemove.Location = new System.Drawing.Point(190, 417);
            this.btnRemove.Size = new System.Drawing.Size(102, 43);
            this.btnRemove.TabIndex = 27;
            this.btnRemove.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.btnRemove.ForeColor = System.Drawing.Color.FromArgb(153, 35, 50);
            this.btnRemove.BackColor = System.Drawing.Color.FromArgb(252, 231, 231);
            this.btnRemove.Text = "Remove";
            this.btnRemove.Name = "btnRemove";
            this.btnRemove.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRemove.FlatAppearance.BorderSize = 0;
            this.btnRemove.UseVisualStyleBackColor = false;
            this.btnRemove.UseMnemonic = false;
            this.btnRemove.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRemove.Click += new System.EventHandler(this.btnRemove_Click);
            //
            // btnBrowse
            //
            this.btnBrowse.Location = new System.Drawing.Point(302, 417);
            this.btnBrowse.Size = new System.Drawing.Size(247, 43);
            this.btnBrowse.TabIndex = 28;
            this.btnBrowse.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.btnBrowse.ForeColor = System.Drawing.Color.FromArgb(40, 38, 38);
            this.btnBrowse.BackColor = System.Drawing.Color.FromArgb(249, 235, 221);
            this.btnBrowse.Text = "Add more food";
            this.btnBrowse.Name = "btnBrowse";
            this.btnBrowse.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBrowse.FlatAppearance.BorderSize = 0;
            this.btnBrowse.UseVisualStyleBackColor = false;
            this.btnBrowse.UseMnemonic = false;
            this.btnBrowse.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnBrowse.Click += new System.EventHandler(this.btnBrowse_Click);
            //
            // lblSubtotal
            //
            this.lblSubtotal.Location = new System.Drawing.Point(16, 65);
            this.lblSubtotal.Size = new System.Drawing.Size(291, 39);
            this.lblSubtotal.TabIndex = 29;
            this.lblSubtotal.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblSubtotal.ForeColor = System.Drawing.Color.FromArgb(40, 38, 38);
            this.lblSubtotal.Text = "Subtotal";
            this.lblSubtotal.Name = "lblSubtotal";
            this.lblSubtotal.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblSubtotal.AutoEllipsis = true;
            this.lblSubtotal.UseMnemonic = false;
            //
            // lblDelivery
            //
            this.lblDelivery.Location = new System.Drawing.Point(16, 113);
            this.lblDelivery.Size = new System.Drawing.Size(291, 39);
            this.lblDelivery.TabIndex = 30;
            this.lblDelivery.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblDelivery.ForeColor = System.Drawing.Color.FromArgb(40, 38, 38);
            this.lblDelivery.Text = "Delivery";
            this.lblDelivery.Name = "lblDelivery";
            this.lblDelivery.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblDelivery.AutoEllipsis = true;
            this.lblDelivery.UseMnemonic = false;
            //
            // lblTotal
            //
            this.lblTotal.Location = new System.Drawing.Point(16, 161);
            this.lblTotal.Size = new System.Drawing.Size(291, 39);
            this.lblTotal.TabIndex = 31;
            this.lblTotal.Font = new System.Drawing.Font("Segoe UI", 19F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.lblTotal.ForeColor = System.Drawing.Color.FromArgb(40, 38, 38);
            this.lblTotal.Text = "Total";
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblTotal.AutoEllipsis = true;
            this.lblTotal.UseMnemonic = false;
            //
            // lblAddress
            //
            this.lblAddress.Location = new System.Drawing.Point(16, 204);
            this.lblAddress.Size = new System.Drawing.Size(290, 24);
            this.lblAddress.TabIndex = 32;
            this.lblAddress.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.lblAddress.ForeColor = System.Drawing.Color.FromArgb(103, 92, 88);
            this.lblAddress.Text = "House, road or building";
            this.lblAddress.Name = "lblAddress";
            this.lblAddress.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblAddress.AutoEllipsis = true;
            this.lblAddress.UseMnemonic = false;
            //
            // txtAddress
            //
            this.txtAddress.Location = new System.Drawing.Point(16, 230);
            this.txtAddress.Size = new System.Drawing.Size(290, 30);
            this.txtAddress.TabIndex = 33;
            this.txtAddress.Font = new System.Drawing.Font("Segoe UI", 17F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.txtAddress.ForeColor = System.Drawing.Color.FromArgb(40, 38, 38);
            this.txtAddress.Name = "txtAddress";
            this.txtAddress.MaxLength = 250;
            this.txtAddress.UseSystemPasswordChar = false;
            this.txtAddress.TextChanged += new System.EventHandler(this.txtAddress_TextChanged);
            //
            // lblMethod
            //
            this.lblMethod.Location = new System.Drawing.Point(16, 350);
            this.lblMethod.Size = new System.Drawing.Size(290, 33);
            this.lblMethod.TabIndex = 34;
            this.lblMethod.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblMethod.ForeColor = System.Drawing.Color.FromArgb(103, 92, 88);
            this.lblMethod.Text = "Cash on delivery";
            this.lblMethod.Name = "lblMethod";
            this.lblMethod.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblMethod.AutoEllipsis = true;
            this.lblMethod.UseMnemonic = false;
            //
            // btnPlace
            //
            this.btnPlace.Location = new System.Drawing.Point(16, 417);
            this.btnPlace.Size = new System.Drawing.Size(290, 43);
            this.btnPlace.TabIndex = 35;
            this.btnPlace.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.btnPlace.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.btnPlace.BackColor = System.Drawing.Color.FromArgb(183, 50, 61);
            this.btnPlace.Text = "Place order";
            this.btnPlace.Name = "btnPlace";
            this.btnPlace.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPlace.FlatAppearance.BorderSize = 0;
            this.btnPlace.UseVisualStyleBackColor = false;
            this.btnPlace.UseMnemonic = false;
            this.btnPlace.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnPlace.Click += new System.EventHandler(this.btnPlace_Click);
            //
            // CartForm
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
            this.lblZone.Name = "lblZone";
            this.lblZone.Location = new System.Drawing.Point(16, 269);
            this.lblZone.Size = new System.Drawing.Size(290, 24);
            this.lblZone.TabIndex = 39;
            this.lblZone.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblZone.Text = "Delivery area in Dhaka";
            this.pnlDetails.Controls.Add(this.lblZone);
            this.cmbZone.Name = "cmbZone";
            this.cmbZone.Location = new System.Drawing.Point(16, 296);
            this.cmbZone.Size = new System.Drawing.Size(290, 31);
            this.cmbZone.TabIndex = 39;
            this.cmbZone.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.cmbZone.MaxLength = 60;
            this.cmbZone.TextChanged += new System.EventHandler(this.AddressChanged);
            this.pnlDetails.Controls.Add(this.cmbZone);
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
            this.Name = "CartForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Khabar Bari  |  Cart & checkout";
            this.Load += new System.EventHandler(this.CartForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.gridCart)).EndInit();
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
        private System.Windows.Forms.DataGridViewTextBoxColumn colCartStore;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCartDish;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCartCount;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCartPrice;
        private System.Windows.Forms.DataGridView gridCart;
        private System.Windows.Forms.Button btnLess;
        private System.Windows.Forms.Button btnMore;
        private System.Windows.Forms.Button btnRemove;
        private System.Windows.Forms.Button btnBrowse;
        private System.Windows.Forms.Label lblSubtotal;
        private System.Windows.Forms.Label lblDelivery;
        private System.Windows.Forms.Label lblTotal;
        private System.Windows.Forms.Label lblAddress;
        private System.Windows.Forms.TextBox txtAddress;
        private System.Windows.Forms.Label lblMethod;
        private System.Windows.Forms.Button btnPlace;
        private System.Windows.Forms.PictureBox picLogo;
        private System.Windows.Forms.Label lblZone;
        private System.Windows.Forms.ComboBox cmbZone;
    }
}
