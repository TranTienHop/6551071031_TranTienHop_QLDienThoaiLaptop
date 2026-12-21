namespace _6551071031_TranTienHop_QLDienThoaiLaptop.UserControls
{
    partial class UcCustomer
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        private void InitializeComponent()
        {
            DataGridViewCellStyle dgvHeaderStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dgvCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dgvAltCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle colCenterStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dgvHeaderStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dgvCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dgvAltCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle colCenterStyle2 = new DataGridViewCellStyle();

            pnlTopHeader = new Panel();
            lblSubtitle = new Label();
            lblTitle = new Label();
            tabCustomerMain = new TabControl();
            tabCustomerList = new TabPage();
            pnlCustomerGridCard = new Panel();
            dgvCustomers = new DataGridView();
            colCustId = new DataGridViewTextBoxColumn();
            colCustName = new DataGridViewTextBoxColumn();
            colCustPhone = new DataGridViewTextBoxColumn();
            colCustEmail = new DataGridViewTextBoxColumn();
            colCustCreatedDate = new DataGridViewTextBoxColumn();
            pnlCustomerToolbar = new Panel();
            btnDetailCustomer = new Button();
            btnDeleteCustomer = new Button();
            btnEditCustomer = new Button();
            btnAddCustomer = new Button();
            txtSearchCustomer = new TextBox();
            lblSearchCustomer = new Label();
            tabWarrantyLookup = new TabPage();
            pnlWarrantyGridCard = new Panel();
            dgvWarrantyHistory = new DataGridView();
            colWProductName = new DataGridViewTextBoxColumn();
            colWImei = new DataGridViewTextBoxColumn();
            colWPurchaseDate = new DataGridViewTextBoxColumn();
            colWWarrantyPeriod = new DataGridViewTextBoxColumn();
            colWExpiryDate = new DataGridViewTextBoxColumn();
            colWWarrantyStatus = new DataGridViewTextBoxColumn();
            lblWarrantyGridTitle = new Label();
            pnlWarrantyCustomerInfo = new Panel();
            lblWEmailValue = new Label();
            lblWEmailTitle = new Label();
            lblWInvoiceValue = new Label();
            lblWInvoiceTitle = new Label();
            lblWPhoneValue = new Label();
            lblWPhoneTitle = new Label();
            lblWNameValue = new Label();
            lblWNameTitle = new Label();
            lblWInfoHeader = new Label();
            pnlWarrantySearchBar = new Panel();
            btnLookupWarranty = new Button();
            txtWarrantySearch = new TextBox();
            lblWarrantySearch = new Label();

            pnlTopHeader.SuspendLayout();
            tabCustomerMain.SuspendLayout();
            tabCustomerList.SuspendLayout();
            pnlCustomerGridCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCustomers).BeginInit();
            pnlCustomerToolbar.SuspendLayout();
            tabWarrantyLookup.SuspendLayout();
            pnlWarrantyGridCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvWarrantyHistory).BeginInit();
            pnlWarrantyCustomerInfo.SuspendLayout();
            pnlWarrantySearchBar.SuspendLayout();
            SuspendLayout();

            // pnlTopHeader
            pnlTopHeader.BackColor = Color.FromArgb(241, 245, 249);
            pnlTopHeader.Controls.Add(lblSubtitle);
            pnlTopHeader.Controls.Add(lblTitle);
            pnlTopHeader.Dock = DockStyle.Top;
            pnlTopHeader.Location = new Point(0, 0);
            pnlTopHeader.Name = "pnlTopHeader";
            pnlTopHeader.Size = new Size(1078, 54);
            pnlTopHeader.TabIndex = 0;

            lblTitle.Font = new Font("Segoe UI", 14.5F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(15, 23, 42);
            lblTitle.Location = new Point(0, 2);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(460, 28);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "QUẢN LÝ KHÁCH HÀNG & BẢO HÀNH";

            lblSubtitle.Font = new Font("Segoe UI", 9F);
            lblSubtitle.ForeColor = Color.FromArgb(100, 116, 139);
            lblSubtitle.Location = new Point(2, 30);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(560, 20);
            lblSubtitle.TabIndex = 1;
            lblSubtitle.Text = "Quản lý hồ sơ khách hàng thân thiết và tra cứu thời hạn bảo hành thiết bị";

            // tabCustomerMain
            tabCustomerMain.Controls.Add(tabCustomerList);
            tabCustomerMain.Controls.Add(tabWarrantyLookup);
            tabCustomerMain.Dock = DockStyle.Fill;
            tabCustomerMain.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            tabCustomerMain.ItemSize = new Size(190, 36);
            tabCustomerMain.Location = new Point(0, 54);
            tabCustomerMain.Name = "tabCustomerMain";
            tabCustomerMain.Padding = new Point(16, 6);
            tabCustomerMain.SelectedIndex = 0;
            tabCustomerMain.Size = new Size(1078, 590);
            tabCustomerMain.SizeMode = TabSizeMode.Fixed;
            tabCustomerMain.TabIndex = 1;

            // tabCustomerList
            tabCustomerList.BackColor = Color.FromArgb(241, 245, 249);
            tabCustomerList.Controls.Add(pnlCustomerGridCard);
            tabCustomerList.Controls.Add(pnlCustomerToolbar);
            tabCustomerList.Location = new Point(4, 40);
            tabCustomerList.Name = "tabCustomerList";
            tabCustomerList.Padding = new Padding(4, 10, 4, 4);
            tabCustomerList.Size = new Size(1070, 546);
            tabCustomerList.TabIndex = 0;
            tabCustomerList.Text = "Quản lý khách hàng";

            // pnlCustomerToolbar
            pnlCustomerToolbar.BackColor = Color.White;
            pnlCustomerToolbar.BorderStyle = BorderStyle.FixedSingle;
            pnlCustomerToolbar.Controls.Add(btnDetailCustomer);
            pnlCustomerToolbar.Controls.Add(btnDeleteCustomer);
            pnlCustomerToolbar.Controls.Add(btnEditCustomer);
            pnlCustomerToolbar.Controls.Add(btnAddCustomer);
            pnlCustomerToolbar.Controls.Add(txtSearchCustomer);
            pnlCustomerToolbar.Controls.Add(lblSearchCustomer);
            pnlCustomerToolbar.Dock = DockStyle.Top;
            pnlCustomerToolbar.Location = new Point(4, 10);
            pnlCustomerToolbar.Name = "pnlCustomerToolbar";
            pnlCustomerToolbar.Size = new Size(1062, 72);
            pnlCustomerToolbar.TabIndex = 0;

            lblSearchCustomer.AutoSize = true;
            lblSearchCustomer.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblSearchCustomer.ForeColor = Color.FromArgb(71, 85, 105);
            lblSearchCustomer.Location = new Point(16, 12);
            lblSearchCustomer.Name = "lblSearchCustomer";
            lblSearchCustomer.Size = new Size(122, 15);
            lblSearchCustomer.TabIndex = 0;
            lblSearchCustomer.Text = "Tìm kiếm khách hàng";

            txtSearchCustomer.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtSearchCustomer.Font = new Font("Segoe UI", 9.5F);
            txtSearchCustomer.Location = new Point(16, 32);
            txtSearchCustomer.Name = "txtSearchCustomer";
            txtSearchCustomer.PlaceholderText = "Tìm theo mã khách hàng, họ tên hoặc số điện thoại...";
            txtSearchCustomer.Size = new Size(612, 24);
            txtSearchCustomer.TabIndex = 1;

            btnAddCustomer.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnAddCustomer.BackColor = Color.FromArgb(37, 99, 235);
            btnAddCustomer.Cursor = Cursors.Hand;
            btnAddCustomer.FlatAppearance.BorderSize = 0;
            btnAddCustomer.FlatStyle = FlatStyle.Flat;
            btnAddCustomer.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnAddCustomer.ForeColor = Color.White;
            btnAddCustomer.Location = new Point(650, 17);
            btnAddCustomer.Name = "btnAddCustomer";
            btnAddCustomer.Size = new Size(100, 38);
            btnAddCustomer.TabIndex = 2;
            btnAddCustomer.Text = "+ Thêm";
            btnAddCustomer.UseVisualStyleBackColor = false;

            btnEditCustomer.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnEditCustomer.BackColor = Color.FromArgb(30, 58, 95);
            btnEditCustomer.Cursor = Cursors.Hand;
            btnEditCustomer.FlatAppearance.BorderSize = 0;
            btnEditCustomer.FlatStyle = FlatStyle.Flat;
            btnEditCustomer.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnEditCustomer.ForeColor = Color.White;
            btnEditCustomer.Location = new Point(760, 17);
            btnEditCustomer.Name = "btnEditCustomer";
            btnEditCustomer.Size = new Size(84, 38);
            btnEditCustomer.TabIndex = 3;
            btnEditCustomer.Text = "Sửa";
            btnEditCustomer.UseVisualStyleBackColor = false;

            btnDeleteCustomer.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnDeleteCustomer.BackColor = Color.FromArgb(220, 38, 38);
            btnDeleteCustomer.Cursor = Cursors.Hand;
            btnDeleteCustomer.FlatAppearance.BorderSize = 0;
            btnDeleteCustomer.FlatStyle = FlatStyle.Flat;
            btnDeleteCustomer.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnDeleteCustomer.ForeColor = Color.White;
            btnDeleteCustomer.Location = new Point(854, 17);
            btnDeleteCustomer.Name = "btnDeleteCustomer";
            btnDeleteCustomer.Size = new Size(84, 38);
            btnDeleteCustomer.TabIndex = 4;
            btnDeleteCustomer.Text = "Xóa";
            btnDeleteCustomer.UseVisualStyleBackColor = false;

            btnDetailCustomer.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnDetailCustomer.BackColor = Color.FromArgb(241, 245, 249);
            btnDetailCustomer.Cursor = Cursors.Hand;
            btnDetailCustomer.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btnDetailCustomer.FlatAppearance.BorderSize = 1;
            btnDetailCustomer.FlatStyle = FlatStyle.Flat;
            btnDetailCustomer.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnDetailCustomer.ForeColor = Color.FromArgb(30, 58, 95);
            btnDetailCustomer.Location = new Point(948, 17);
            btnDetailCustomer.Name = "btnDetailCustomer";
            btnDetailCustomer.Size = new Size(98, 38);
            btnDetailCustomer.TabIndex = 5;
            btnDetailCustomer.Text = "Chi tiết";
            btnDetailCustomer.UseVisualStyleBackColor = false;

            // pnlCustomerGridCard
            pnlCustomerGridCard.BackColor = Color.White;
            pnlCustomerGridCard.BorderStyle = BorderStyle.FixedSingle;
            pnlCustomerGridCard.Controls.Add(dgvCustomers);
            pnlCustomerGridCard.Dock = DockStyle.Fill;
            pnlCustomerGridCard.Location = new Point(4, 82);
            pnlCustomerGridCard.Name = "pnlCustomerGridCard";
            pnlCustomerGridCard.Padding = new Padding(14);
            pnlCustomerGridCard.Size = new Size(1062, 460);
            pnlCustomerGridCard.TabIndex = 1;

            // dgvCustomers
            dgvCustomers.AllowUserToAddRows = false;
            dgvCustomers.AllowUserToDeleteRows = false;
            dgvCustomers.AllowUserToResizeRows = false;
            dgvAltCellStyle1.BackColor = Color.FromArgb(248, 250, 252);
            dgvAltCellStyle1.ForeColor = Color.FromArgb(15, 23, 42);
            dgvAltCellStyle1.SelectionBackColor = Color.FromArgb(219, 234, 254);
            dgvAltCellStyle1.SelectionForeColor = Color.FromArgb(15, 23, 42);
            dgvCustomers.AlternatingRowsDefaultCellStyle = dgvAltCellStyle1;
            dgvCustomers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCustomers.BackgroundColor = Color.White;
            dgvCustomers.BorderStyle = BorderStyle.None;
            dgvCustomers.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvCustomers.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgvHeaderStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dgvHeaderStyle1.BackColor = Color.FromArgb(30, 58, 95);
            dgvHeaderStyle1.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            dgvHeaderStyle1.ForeColor = Color.White;
            dgvHeaderStyle1.Padding = new Padding(6, 0, 6, 0);
            dgvCustomers.ColumnHeadersDefaultCellStyle = dgvHeaderStyle1;
            dgvCustomers.ColumnHeadersHeight = 40;
            dgvCustomers.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvCustomers.Columns.AddRange(new DataGridViewColumn[] { colCustId, colCustName, colCustPhone, colCustEmail, colCustCreatedDate });
            dgvCellStyle1.BackColor = Color.White;
            dgvCellStyle1.Font = new Font("Segoe UI", 9.5F);
            dgvCellStyle1.ForeColor = Color.FromArgb(15, 23, 42);
            dgvCellStyle1.Padding = new Padding(6, 0, 6, 0);
            dgvCellStyle1.SelectionBackColor = Color.FromArgb(219, 234, 254);
            dgvCellStyle1.SelectionForeColor = Color.FromArgb(15, 23, 42);
            dgvCustomers.DefaultCellStyle = dgvCellStyle1;
            dgvCustomers.Dock = DockStyle.Fill;
            dgvCustomers.EnableHeadersVisualStyles = false;
            dgvCustomers.GridColor = Color.FromArgb(226, 232, 240);
            dgvCustomers.Location = new Point(14, 14);
            dgvCustomers.Name = "dgvCustomers";
            dgvCustomers.ReadOnly = true;
            dgvCustomers.RowHeadersVisible = false;
            dgvCustomers.RowTemplate.Height = 38;
            dgvCustomers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCustomers.Size = new Size(1032, 430);
            dgvCustomers.TabIndex = 0;

            colCenterStyle1.Alignment = DataGridViewContentAlignment.MiddleCenter;

            colCustId.DefaultCellStyle = colCenterStyle1;
            colCustId.FillWeight = 75F;
            colCustId.HeaderText = "Mã khách hàng";
            colCustId.Name = "colCustId";
            colCustId.ReadOnly = true;

            colCustName.FillWeight = 155F;
            colCustName.HeaderText = "Họ tên";
            colCustName.Name = "colCustName";
            colCustName.ReadOnly = true;

            colCustPhone.DefaultCellStyle = colCenterStyle1;
            colCustPhone.FillWeight = 100F;
            colCustPhone.HeaderText = "Số điện thoại";
            colCustPhone.Name = "colCustPhone";
            colCustPhone.ReadOnly = true;

            colCustEmail.FillWeight = 155F;
            colCustEmail.HeaderText = "Email";
            colCustEmail.Name = "colCustEmail";
            colCustEmail.ReadOnly = true;

            colCustCreatedDate.DefaultCellStyle = colCenterStyle1;
            colCustCreatedDate.FillWeight = 85F;
            colCustCreatedDate.HeaderText = "Ngày tạo";
            colCustCreatedDate.Name = "colCustCreatedDate";
            colCustCreatedDate.ReadOnly = true;

            // tabWarrantyLookup
            tabWarrantyLookup.BackColor = Color.FromArgb(241, 245, 249);
            tabWarrantyLookup.Controls.Add(pnlWarrantyGridCard);
            tabWarrantyLookup.Controls.Add(pnlWarrantyCustomerInfo);
            tabWarrantyLookup.Controls.Add(pnlWarrantySearchBar);
            tabWarrantyLookup.Location = new Point(4, 40);
            tabWarrantyLookup.Name = "tabWarrantyLookup";
            tabWarrantyLookup.Padding = new Padding(4, 10, 4, 4);
            tabWarrantyLookup.Size = new Size(1070, 546);
            tabWarrantyLookup.TabIndex = 1;
            tabWarrantyLookup.Text = "Tra cứu bảo hành";

            // pnlWarrantySearchBar
            pnlWarrantySearchBar.BackColor = Color.White;
            pnlWarrantySearchBar.BorderStyle = BorderStyle.FixedSingle;
            pnlWarrantySearchBar.Controls.Add(btnLookupWarranty);
            pnlWarrantySearchBar.Controls.Add(txtWarrantySearch);
            pnlWarrantySearchBar.Controls.Add(lblWarrantySearch);
            pnlWarrantySearchBar.Dock = DockStyle.Top;
            pnlWarrantySearchBar.Location = new Point(4, 10);
            pnlWarrantySearchBar.Name = "pnlWarrantySearchBar";
            pnlWarrantySearchBar.Size = new Size(1062, 72);
            pnlWarrantySearchBar.TabIndex = 0;

            lblWarrantySearch.AutoSize = true;
            lblWarrantySearch.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblWarrantySearch.ForeColor = Color.FromArgb(71, 85, 105);
            lblWarrantySearch.Location = new Point(16, 12);
            lblWarrantySearch.Name = "lblWarrantySearch";
            lblWarrantySearch.Size = new Size(209, 15);
            lblWarrantySearch.TabIndex = 0;
            lblWarrantySearch.Text = "Nhập IMEI/Serial, mã hóa đơn hoặc số điện thoại";

            txtWarrantySearch.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtWarrantySearch.Font = new Font("Segoe UI", 9.5F);
            txtWarrantySearch.Location = new Point(16, 32);
            txtWarrantySearch.Name = "txtWarrantySearch";
            txtWarrantySearch.PlaceholderText = "VD: 356938103019901 | HD-261207-01 | 0909 123 456";
            txtWarrantySearch.Size = new Size(880, 24);
            txtWarrantySearch.TabIndex = 1;

            btnLookupWarranty.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnLookupWarranty.BackColor = Color.FromArgb(37, 99, 235);
            btnLookupWarranty.Cursor = Cursors.Hand;
            btnLookupWarranty.FlatAppearance.BorderSize = 0;
            btnLookupWarranty.FlatStyle = FlatStyle.Flat;
            btnLookupWarranty.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnLookupWarranty.ForeColor = Color.White;
            btnLookupWarranty.Location = new Point(912, 17);
            btnLookupWarranty.Name = "btnLookupWarranty";
            btnLookupWarranty.Size = new Size(134, 38);
            btnLookupWarranty.TabIndex = 2;
            btnLookupWarranty.Text = "Tra cứu";
            btnLookupWarranty.UseVisualStyleBackColor = false;

            // pnlWarrantyCustomerInfo
            pnlWarrantyCustomerInfo.BackColor = Color.White;
            pnlWarrantyCustomerInfo.BorderStyle = BorderStyle.FixedSingle;
            pnlWarrantyCustomerInfo.Controls.Add(lblWEmailValue);
            pnlWarrantyCustomerInfo.Controls.Add(lblWEmailTitle);
            pnlWarrantyCustomerInfo.Controls.Add(lblWInvoiceValue);
            pnlWarrantyCustomerInfo.Controls.Add(lblWInvoiceTitle);
            pnlWarrantyCustomerInfo.Controls.Add(lblWPhoneValue);
            pnlWarrantyCustomerInfo.Controls.Add(lblWPhoneTitle);
            pnlWarrantyCustomerInfo.Controls.Add(lblWNameValue);
            pnlWarrantyCustomerInfo.Controls.Add(lblWNameTitle);
            pnlWarrantyCustomerInfo.Controls.Add(lblWInfoHeader);
            pnlWarrantyCustomerInfo.Dock = DockStyle.Top;
            pnlWarrantyCustomerInfo.Location = new Point(4, 82);
            pnlWarrantyCustomerInfo.Name = "pnlWarrantyCustomerInfo";
            pnlWarrantyCustomerInfo.Size = new Size(1062, 90);
            pnlWarrantyCustomerInfo.TabIndex = 1;

            lblWInfoHeader.AutoSize = true;
            lblWInfoHeader.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblWInfoHeader.ForeColor = Color.FromArgb(30, 58, 95);
            lblWInfoHeader.Location = new Point(16, 12);
            lblWInfoHeader.Name = "lblWInfoHeader";
            lblWInfoHeader.Size = new Size(161, 17);
            lblWInfoHeader.TabIndex = 0;
            lblWInfoHeader.Text = "THÔNG TIN KHÁCH HÀNG";

            lblWNameTitle.AutoSize = true;
            lblWNameTitle.Font = new Font("Segoe UI", 8.5F);
            lblWNameTitle.ForeColor = Color.FromArgb(100, 116, 139);
            lblWNameTitle.Location = new Point(16, 38);
            lblWNameTitle.Name = "lblWNameTitle";
            lblWNameTitle.Size = new Size(105, 15);
            lblWNameTitle.TabIndex = 1;
            lblWNameTitle.Text = "Họ tên khách hàng";

            lblWNameValue.AutoSize = true;
            lblWNameValue.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblWNameValue.ForeColor = Color.FromArgb(15, 23, 42);
            lblWNameValue.Location = new Point(16, 56);
            lblWNameValue.Name = "lblWNameValue";
            lblWNameValue.Size = new Size(124, 17);
            lblWNameValue.TabIndex = 2;
            lblWNameValue.Text = "Nguyễn Minh Tuấn";

            lblWPhoneTitle.AutoSize = true;
            lblWPhoneTitle.Font = new Font("Segoe UI", 8.5F);
            lblWPhoneTitle.ForeColor = Color.FromArgb(100, 116, 139);
            lblWPhoneTitle.Location = new Point(290, 38);
            lblWPhoneTitle.Name = "lblWPhoneTitle";
            lblWPhoneTitle.Size = new Size(73, 15);
            lblWPhoneTitle.TabIndex = 3;
            lblWPhoneTitle.Text = "Số điện thoại";

            lblWPhoneValue.AutoSize = true;
            lblWPhoneValue.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblWPhoneValue.ForeColor = Color.FromArgb(15, 23, 42);
            lblWPhoneValue.Location = new Point(290, 56);
            lblWPhoneValue.Name = "lblWPhoneValue";
            lblWPhoneValue.Size = new Size(86, 17);
            lblWPhoneValue.TabIndex = 4;
            lblWPhoneValue.Text = "0909 123 456";

            lblWEmailTitle.AutoSize = true;
            lblWEmailTitle.Font = new Font("Segoe UI", 8.5F);
            lblWEmailTitle.ForeColor = Color.FromArgb(100, 116, 139);
            lblWEmailTitle.Location = new Point(540, 38);
            lblWEmailTitle.Name = "lblWEmailTitle";
            lblWEmailTitle.Size = new Size(34, 15);
            lblWEmailTitle.TabIndex = 7;
            lblWEmailTitle.Text = "Email";

            lblWEmailValue.AutoSize = true;
            lblWEmailValue.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblWEmailValue.ForeColor = Color.FromArgb(15, 23, 42);
            lblWEmailValue.Location = new Point(540, 56);
            lblWEmailValue.Name = "lblWEmailValue";
            lblWEmailValue.Size = new Size(146, 17);
            lblWEmailValue.TabIndex = 8;
            lblWEmailValue.Text = "tuan.nguyen@gmail.com";

            lblWInvoiceTitle.AutoSize = true;
            lblWInvoiceTitle.Font = new Font("Segoe UI", 8.5F);
            lblWInvoiceTitle.ForeColor = Color.FromArgb(100, 116, 139);
            lblWInvoiceTitle.Location = new Point(800, 38);
            lblWInvoiceTitle.Name = "lblWInvoiceTitle";
            lblWInvoiceTitle.Size = new Size(92, 15);
            lblWInvoiceTitle.TabIndex = 5;
            lblWInvoiceTitle.Text = "Mã hóa đơn gần nhất";

            lblWInvoiceValue.AutoSize = true;
            lblWInvoiceValue.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblWInvoiceValue.ForeColor = Color.FromArgb(37, 99, 235);
            lblWInvoiceValue.Location = new Point(800, 56);
            lblWInvoiceValue.Name = "lblWInvoiceValue";
            lblWInvoiceValue.Size = new Size(92, 17);
            lblWInvoiceValue.TabIndex = 6;
            lblWInvoiceValue.Text = "HD-261207-01";

            // pnlWarrantyGridCard
            pnlWarrantyGridCard.BackColor = Color.White;
            pnlWarrantyGridCard.BorderStyle = BorderStyle.FixedSingle;
            pnlWarrantyGridCard.Controls.Add(dgvWarrantyHistory);
            pnlWarrantyGridCard.Controls.Add(lblWarrantyGridTitle);
            pnlWarrantyGridCard.Dock = DockStyle.Fill;
            pnlWarrantyGridCard.Location = new Point(4, 172);
            pnlWarrantyGridCard.Name = "pnlWarrantyGridCard";
            pnlWarrantyGridCard.Padding = new Padding(14, 12, 14, 14);
            pnlWarrantyGridCard.Size = new Size(1062, 370);
            pnlWarrantyGridCard.TabIndex = 2;

            lblWarrantyGridTitle.Dock = DockStyle.Top;
            lblWarrantyGridTitle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblWarrantyGridTitle.ForeColor = Color.FromArgb(30, 58, 95);
            lblWarrantyGridTitle.Location = new Point(14, 12);
            lblWarrantyGridTitle.Name = "lblWarrantyGridTitle";
            lblWarrantyGridTitle.Size = new Size(1032, 28);
            lblWarrantyGridTitle.TabIndex = 0;
            lblWarrantyGridTitle.Text = "DANH SÁCH SẢN PHẨM ĐÃ MUA & TÌNH TRẠNG BẢO HÀNH";

            // dgvWarrantyHistory
            dgvWarrantyHistory.AllowUserToAddRows = false;
            dgvWarrantyHistory.AllowUserToDeleteRows = false;
            dgvWarrantyHistory.AllowUserToResizeRows = false;
            dgvAltCellStyle2.BackColor = Color.FromArgb(248, 250, 252);
            dgvAltCellStyle2.ForeColor = Color.FromArgb(15, 23, 42);
            dgvAltCellStyle2.SelectionBackColor = Color.FromArgb(219, 234, 254);
            dgvAltCellStyle2.SelectionForeColor = Color.FromArgb(15, 23, 42);
            dgvWarrantyHistory.AlternatingRowsDefaultCellStyle = dgvAltCellStyle2;
            dgvWarrantyHistory.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvWarrantyHistory.BackgroundColor = Color.White;
            dgvWarrantyHistory.BorderStyle = BorderStyle.None;
            dgvWarrantyHistory.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvWarrantyHistory.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgvHeaderStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dgvHeaderStyle2.BackColor = Color.FromArgb(30, 58, 95);
            dgvHeaderStyle2.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            dgvHeaderStyle2.ForeColor = Color.White;
            dgvHeaderStyle2.Padding = new Padding(6, 0, 6, 0);
            dgvWarrantyHistory.ColumnHeadersDefaultCellStyle = dgvHeaderStyle2;
            dgvWarrantyHistory.ColumnHeadersHeight = 40;
            dgvWarrantyHistory.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvWarrantyHistory.Columns.AddRange(new DataGridViewColumn[] { colWProductName, colWImei, colWPurchaseDate, colWWarrantyPeriod, colWExpiryDate, colWWarrantyStatus });
            dgvCellStyle2.BackColor = Color.White;
            dgvCellStyle2.Font = new Font("Segoe UI", 9.5F);
            dgvCellStyle2.ForeColor = Color.FromArgb(15, 23, 42);
            dgvCellStyle2.Padding = new Padding(6, 0, 6, 0);
            dgvCellStyle2.SelectionBackColor = Color.FromArgb(219, 234, 254);
            dgvCellStyle2.SelectionForeColor = Color.FromArgb(15, 23, 42);
            dgvWarrantyHistory.DefaultCellStyle = dgvCellStyle2;
            dgvWarrantyHistory.Dock = DockStyle.Fill;
            dgvWarrantyHistory.EnableHeadersVisualStyles = false;
            dgvWarrantyHistory.GridColor = Color.FromArgb(226, 232, 240);
            dgvWarrantyHistory.Location = new Point(14, 40);
            dgvWarrantyHistory.Name = "dgvWarrantyHistory";
            dgvWarrantyHistory.ReadOnly = true;
            dgvWarrantyHistory.RowHeadersVisible = false;
            dgvWarrantyHistory.RowTemplate.Height = 38;
            dgvWarrantyHistory.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvWarrantyHistory.Size = new Size(1032, 314);
            dgvWarrantyHistory.TabIndex = 1;

            colCenterStyle2.Alignment = DataGridViewContentAlignment.MiddleCenter;

            colWProductName.FillWeight = 150F;
            colWProductName.HeaderText = "Sản phẩm đã mua";
            colWProductName.Name = "colWProductName";
            colWProductName.ReadOnly = true;

            colWImei.DefaultCellStyle = colCenterStyle2;
            colWImei.FillWeight = 110F;
            colWImei.HeaderText = "IMEI / Serial";
            colWImei.Name = "colWImei";
            colWImei.ReadOnly = true;

            colWPurchaseDate.DefaultCellStyle = colCenterStyle2;
            colWPurchaseDate.FillWeight = 75F;
            colWPurchaseDate.HeaderText = "Ngày mua";
            colWPurchaseDate.Name = "colWPurchaseDate";
            colWPurchaseDate.ReadOnly = true;

            colWWarrantyPeriod.DefaultCellStyle = colCenterStyle2;
            colWWarrantyPeriod.FillWeight = 80F;
            colWWarrantyPeriod.HeaderText = "Thời hạn BH";
            colWWarrantyPeriod.Name = "colWWarrantyPeriod";
            colWWarrantyPeriod.ReadOnly = true;

            colWExpiryDate.DefaultCellStyle = colCenterStyle2;
            colWExpiryDate.FillWeight = 90F;
            colWExpiryDate.HeaderText = "Hết hạn BH";
            colWExpiryDate.Name = "colWExpiryDate";
            colWExpiryDate.ReadOnly = true;

            colWWarrantyStatus.DefaultCellStyle = colCenterStyle2;
            colWWarrantyStatus.FillWeight = 85F;
            colWWarrantyStatus.HeaderText = "Trạng thái BH";
            colWWarrantyStatus.Name = "colWWarrantyStatus";
            colWWarrantyStatus.ReadOnly = true;

            // Events
            txtSearchCustomer.TextChanged += TxtSearchCustomer_TextChanged;
            btnAddCustomer.Click += BtnAddCustomer_Click;
            btnEditCustomer.Click += BtnEditCustomer_Click;
            btnDeleteCustomer.Click += BtnDeleteCustomer_Click;
            btnDetailCustomer.Click += BtnDetailCustomer_Click;
            dgvCustomers.CellDoubleClick += DgvCustomers_CellDoubleClick;
            dgvCustomers.KeyDown += DgvCustomers_KeyDown;
            btnLookupWarranty.Click += BtnLookupWarranty_Click;
            txtWarrantySearch.KeyDown += TxtWarrantySearch_KeyDown;

            // UcCustomer
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(241, 245, 249);
            Controls.Add(tabCustomerMain);
            Controls.Add(pnlTopHeader);
            Name = "UcCustomer";
            Size = new Size(1078, 644);
            pnlTopHeader.ResumeLayout(false);
            tabCustomerMain.ResumeLayout(false);
            tabCustomerList.ResumeLayout(false);
            pnlCustomerGridCard.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvCustomers).EndInit();
            pnlCustomerToolbar.ResumeLayout(false);
            pnlCustomerToolbar.PerformLayout();
            tabWarrantyLookup.ResumeLayout(false);
            pnlWarrantyGridCard.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvWarrantyHistory).EndInit();
            pnlWarrantyCustomerInfo.ResumeLayout(false);
            pnlWarrantyCustomerInfo.PerformLayout();
            pnlWarrantySearchBar.ResumeLayout(false);
            pnlWarrantySearchBar.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlTopHeader;
        private Label lblTitle;
        private Label lblSubtitle;
        private TabControl tabCustomerMain;
        private TabPage tabCustomerList;
        private Panel pnlCustomerToolbar;
        private Label lblSearchCustomer;
        private TextBox txtSearchCustomer;
        private Button btnAddCustomer;
        private Button btnEditCustomer;
        private Button btnDeleteCustomer;
        private Button btnDetailCustomer;
        private Panel pnlCustomerGridCard;
        private DataGridView dgvCustomers;
        private DataGridViewTextBoxColumn colCustId;
        private DataGridViewTextBoxColumn colCustName;
        private DataGridViewTextBoxColumn colCustPhone;
        private DataGridViewTextBoxColumn colCustEmail;
        private DataGridViewTextBoxColumn colCustCreatedDate;
        private TabPage tabWarrantyLookup;
        private Panel pnlWarrantySearchBar;
        private Label lblWarrantySearch;
        private TextBox txtWarrantySearch;
        private Button btnLookupWarranty;
        private Panel pnlWarrantyCustomerInfo;
        private Label lblWInfoHeader;
        private Label lblWNameTitle;
        private Label lblWNameValue;
        private Label lblWPhoneTitle;
        private Label lblWPhoneValue;
        private Label lblWEmailTitle;
        private Label lblWEmailValue;
        private Label lblWInvoiceTitle;
        private Label lblWInvoiceValue;
        private Panel pnlWarrantyGridCard;
        private Label lblWarrantyGridTitle;
        private DataGridView dgvWarrantyHistory;
        private DataGridViewTextBoxColumn colWProductName;
        private DataGridViewTextBoxColumn colWImei;
        private DataGridViewTextBoxColumn colWPurchaseDate;
        private DataGridViewTextBoxColumn colWWarrantyPeriod;
        private DataGridViewTextBoxColumn colWExpiryDate;
        private DataGridViewTextBoxColumn colWWarrantyStatus;
    }
}
