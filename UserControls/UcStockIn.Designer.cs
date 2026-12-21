namespace _6551071031_TranTienHop_QLDienThoaiLaptop.UserControls
{
    partial class UcStockIn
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
            DataGridViewCellStyle dgvHeaderStyle = new DataGridViewCellStyle();
            DataGridViewCellStyle dgvCellStyle = new DataGridViewCellStyle();
            DataGridViewCellStyle dgvAltCellStyle = new DataGridViewCellStyle();
            DataGridViewCellStyle colCenterStyle = new DataGridViewCellStyle();
            DataGridViewCellStyle colRightStyle = new DataGridViewCellStyle();

            pnlTopHeader = new Panel();
            lblSubtitle = new Label();
            lblTitle = new Label();
            pnlStockInInfo = new Panel();
            txtStaffName = new TextBox();
            lblStaffName = new Label();
            cboSupplier = new ComboBox();
            lblSupplier = new Label();
            dtpImportDate = new DateTimePicker();
            lblImportDate = new Label();
            txtStockInId = new TextBox();
            lblStockInId = new Label();
            lblSectionInfoTitle = new Label();
            pnlProductSelector = new Panel();
            btnRemoveLine = new Button();
            btnAddProduct = new Button();
            txtUnitPrice = new TextBox();
            lblUnitPrice = new Label();
            txtImei = new TextBox();
            lblImei = new Label();
            cboSelectProduct = new ComboBox();
            lblSelectProduct = new Label();
            txtSearchProduct = new TextBox();
            lblSearchProduct = new Label();
            pnlDetailsGridCard = new Panel();
            dgvStockInItems = new DataGridView();
            colStockProductId = new DataGridViewTextBoxColumn();
            colStockProductName = new DataGridViewTextBoxColumn();
            colStockImei = new DataGridViewTextBoxColumn();
            colStockQty = new DataGridViewTextBoxColumn();
            colStockUnitPrice = new DataGridViewTextBoxColumn();
            colStockLineTotal = new DataGridViewTextBoxColumn();
            lblSectionDetailTitle = new Label();
            pnlSummaryFooter = new Panel();
            btnSaveReceipt = new Button();
            btnCancelReceipt = new Button();
            lblTotalAmountValue = new Label();
            lblTotalAmountTitle = new Label();
            lblTotalQtyValue = new Label();
            lblTotalQtyTitle = new Label();

            pnlTopHeader.SuspendLayout();
            pnlStockInInfo.SuspendLayout();
            pnlProductSelector.SuspendLayout();
            pnlDetailsGridCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvStockInItems).BeginInit();
            pnlSummaryFooter.SuspendLayout();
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
            lblTitle.Size = new Size(420, 28);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "QUẢN LÝ NHẬP KHO";

            lblSubtitle.Font = new Font("Segoe UI", 9F);
            lblSubtitle.ForeColor = Color.FromArgb(100, 116, 139);
            lblSubtitle.Location = new Point(2, 30);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(720, 20);
            lblSubtitle.TabIndex = 1;
            lblSubtitle.Text = "Nhập hàng theo IMEI/Serial — mỗi máy một mã, không trùng trong hệ thống";

            // pnlStockInInfo
            pnlStockInInfo.BackColor = Color.White;
            pnlStockInInfo.BorderStyle = BorderStyle.FixedSingle;
            pnlStockInInfo.Controls.Add(txtStaffName);
            pnlStockInInfo.Controls.Add(lblStaffName);
            pnlStockInInfo.Controls.Add(cboSupplier);
            pnlStockInInfo.Controls.Add(lblSupplier);
            pnlStockInInfo.Controls.Add(dtpImportDate);
            pnlStockInInfo.Controls.Add(lblImportDate);
            pnlStockInInfo.Controls.Add(txtStockInId);
            pnlStockInInfo.Controls.Add(lblStockInId);
            pnlStockInInfo.Controls.Add(lblSectionInfoTitle);
            pnlStockInInfo.Dock = DockStyle.Top;
            pnlStockInInfo.Location = new Point(0, 54);
            pnlStockInInfo.Name = "pnlStockInInfo";
            pnlStockInInfo.Size = new Size(1078, 102);
            pnlStockInInfo.TabIndex = 1;

            lblSectionInfoTitle.AutoSize = true;
            lblSectionInfoTitle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblSectionInfoTitle.ForeColor = Color.FromArgb(30, 58, 95);
            lblSectionInfoTitle.Location = new Point(16, 12);
            lblSectionInfoTitle.Name = "lblSectionInfoTitle";
            lblSectionInfoTitle.Size = new Size(156, 19);
            lblSectionInfoTitle.TabIndex = 0;
            lblSectionInfoTitle.Text = "THÔNG TIN PHIẾU NHẬP";

            lblStockInId.AutoSize = true;
            lblStockInId.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblStockInId.ForeColor = Color.FromArgb(71, 85, 105);
            lblStockInId.Location = new Point(16, 40);
            lblStockInId.Name = "lblStockInId";
            lblStockInId.Size = new Size(88, 15);
            lblStockInId.TabIndex = 1;
            lblStockInId.Text = "Mã phiếu nhập";

            txtStockInId.BackColor = Color.FromArgb(248, 250, 252);
            txtStockInId.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            txtStockInId.Location = new Point(16, 60);
            txtStockInId.Name = "txtStockInId";
            txtStockInId.Size = new Size(208, 24);
            txtStockInId.TabIndex = 2;
            txtStockInId.Text = "PN-261207-001";

            lblImportDate.AutoSize = true;
            lblImportDate.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblImportDate.ForeColor = Color.FromArgb(71, 85, 105);
            lblImportDate.Location = new Point(242, 40);
            lblImportDate.Name = "lblImportDate";
            lblImportDate.Size = new Size(66, 15);
            lblImportDate.TabIndex = 3;
            lblImportDate.Text = "Ngày nhập";

            dtpImportDate.CustomFormat = "dd/MM/yyyy";
            dtpImportDate.Font = new Font("Segoe UI", 9.5F);
            dtpImportDate.Format = DateTimePickerFormat.Custom;
            dtpImportDate.Location = new Point(242, 60);
            dtpImportDate.Name = "dtpImportDate";
            dtpImportDate.Size = new Size(204, 24);
            dtpImportDate.TabIndex = 4;
            dtpImportDate.Value = new DateTime(2026, 12, 7, 0, 0, 0, 0);

            lblSupplier.AutoSize = true;
            lblSupplier.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblSupplier.ForeColor = Color.FromArgb(71, 85, 105);
            lblSupplier.Location = new Point(464, 40);
            lblSupplier.Name = "lblSupplier";
            lblSupplier.Size = new Size(86, 15);
            lblSupplier.TabIndex = 5;
            lblSupplier.Text = "Nhà cung cấp";

            cboSupplier.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            cboSupplier.DropDownStyle = ComboBoxStyle.DropDownList;
            cboSupplier.Font = new Font("Segoe UI", 9.5F);
            cboSupplier.FormattingEnabled = true;
            cboSupplier.Items.AddRange(new object[] { "Công ty TNHH Synnex FPT", "Digiworld Corporation (DGW)", "Petrosetco Distribution (PSD)", "Apple Việt Nam LLC" });
            cboSupplier.Location = new Point(464, 60);
            cboSupplier.Name = "cboSupplier";
            cboSupplier.Size = new Size(340, 24);
            cboSupplier.TabIndex = 6;

            lblStaffName.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblStaffName.AutoSize = true;
            lblStaffName.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblStaffName.ForeColor = Color.FromArgb(71, 85, 105);
            lblStaffName.Location = new Point(822, 40);
            lblStaffName.Name = "lblStaffName";
            lblStaffName.Size = new Size(122, 15);
            lblStaffName.TabIndex = 7;
            lblStaffName.Text = "Nhân viên lập phiếu";

            txtStaffName.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            txtStaffName.BackColor = Color.FromArgb(248, 250, 252);
            txtStaffName.Font = new Font("Segoe UI", 9.5F);
            txtStaffName.Location = new Point(822, 60);
            txtStaffName.Name = "txtStaffName";
            txtStaffName.ReadOnly = true;
            txtStaffName.Size = new Size(238, 24);
            txtStaffName.TabIndex = 8;
            txtStaffName.Text = "Trần Tiến Hợp";

            // pnlProductSelector
            pnlProductSelector.BackColor = Color.White;
            pnlProductSelector.BorderStyle = BorderStyle.FixedSingle;
            pnlProductSelector.Controls.Add(btnRemoveLine);
            pnlProductSelector.Controls.Add(btnAddProduct);
            pnlProductSelector.Controls.Add(txtUnitPrice);
            pnlProductSelector.Controls.Add(lblUnitPrice);
            pnlProductSelector.Controls.Add(txtImei);
            pnlProductSelector.Controls.Add(lblImei);
            pnlProductSelector.Controls.Add(cboSelectProduct);
            pnlProductSelector.Controls.Add(lblSelectProduct);
            pnlProductSelector.Controls.Add(txtSearchProduct);
            pnlProductSelector.Controls.Add(lblSearchProduct);
            pnlProductSelector.Dock = DockStyle.Top;
            pnlProductSelector.Location = new Point(0, 156);
            pnlProductSelector.Name = "pnlProductSelector";
            pnlProductSelector.Size = new Size(1078, 78);
            pnlProductSelector.TabIndex = 2;

            lblSearchProduct.AutoSize = true;
            lblSearchProduct.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblSearchProduct.ForeColor = Color.FromArgb(71, 85, 105);
            lblSearchProduct.Location = new Point(16, 14);
            lblSearchProduct.Name = "lblSearchProduct";
            lblSearchProduct.Size = new Size(119, 15);
            lblSearchProduct.TabIndex = 0;
            lblSearchProduct.Text = "Tìm kiếm sản phẩm";

            txtSearchProduct.Font = new Font("Segoe UI", 9.5F);
            txtSearchProduct.Location = new Point(16, 34);
            txtSearchProduct.Name = "txtSearchProduct";
            txtSearchProduct.PlaceholderText = "Tìm mã SP hoặc tên thiết bị...";
            txtSearchProduct.Size = new Size(238, 24);
            txtSearchProduct.TabIndex = 1;

            lblSelectProduct.AutoSize = true;
            lblSelectProduct.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblSelectProduct.ForeColor = Color.FromArgb(71, 85, 105);
            lblSelectProduct.Location = new Point(268, 14);
            lblSelectProduct.Name = "lblSelectProduct";
            lblSelectProduct.Size = new Size(91, 15);
            lblSelectProduct.TabIndex = 2;
            lblSelectProduct.Text = "Chọn sản phẩm";

            cboSelectProduct.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            cboSelectProduct.DropDownStyle = ComboBoxStyle.DropDownList;
            cboSelectProduct.Font = new Font("Segoe UI", 9.5F);
            cboSelectProduct.FormattingEnabled = true;
            cboSelectProduct.Items.AddRange(new object[] { "SP001 - iPhone 16 Pro Max 256GB", "SP002 - Samsung Galaxy S24 Ultra", "SP003 - MacBook Pro 14 M3 Pro", "SP004 - MacBook Air M3 13 inch", "SP005 - Dell XPS 13 9340 OLED" });
            cboSelectProduct.Location = new Point(268, 34);
            cboSelectProduct.Name = "cboSelectProduct";
            cboSelectProduct.Size = new Size(258, 24);
            cboSelectProduct.TabIndex = 3;

            lblImei.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblImei.AutoSize = true;
            lblImei.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblImei.ForeColor = Color.FromArgb(71, 85, 105);
            lblImei.Location = new Point(540, 14);
            lblImei.Name = "lblImei";
            lblImei.Size = new Size(78, 15);
            lblImei.TabIndex = 4;
            lblImei.Text = "IMEI / Serial";

            txtImei.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            txtImei.Font = new Font("Segoe UI", 9.5F);
            txtImei.Location = new Point(540, 34);
            txtImei.Name = "txtImei";
            txtImei.PlaceholderText = "Nhập IMEI/Serial máy...";
            txtImei.Size = new Size(140, 24);
            txtImei.TabIndex = 5;

            lblUnitPrice.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblUnitPrice.AutoSize = true;
            lblUnitPrice.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblUnitPrice.ForeColor = Color.FromArgb(71, 85, 105);
            lblUnitPrice.Location = new Point(692, 14);
            lblUnitPrice.Name = "lblUnitPrice";
            lblUnitPrice.Size = new Size(81, 15);
            lblUnitPrice.TabIndex = 6;
            lblUnitPrice.Text = "Đơn giá nhập";

            txtUnitPrice.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            txtUnitPrice.Font = new Font("Segoe UI", 9.5F);
            txtUnitPrice.Location = new Point(692, 34);
            txtUnitPrice.Name = "txtUnitPrice";
            txtUnitPrice.Size = new Size(110, 24);
            txtUnitPrice.TabIndex = 7;
            txtUnitPrice.Text = "29.500.000";
            txtUnitPrice.TextAlign = HorizontalAlignment.Right;

            btnAddProduct.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnAddProduct.BackColor = Color.FromArgb(37, 99, 235);
            btnAddProduct.Cursor = Cursors.Hand;
            btnAddProduct.FlatAppearance.BorderSize = 0;
            btnAddProduct.FlatStyle = FlatStyle.Flat;
            btnAddProduct.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnAddProduct.ForeColor = Color.White;
            btnAddProduct.Location = new Point(814, 24);
            btnAddProduct.Name = "btnAddProduct";
            btnAddProduct.Size = new Size(134, 38);
            btnAddProduct.TabIndex = 8;
            btnAddProduct.Text = "+ Thêm sản phẩm";
            btnAddProduct.UseVisualStyleBackColor = false;

            btnRemoveLine.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnRemoveLine.BackColor = Color.FromArgb(220, 38, 38);
            btnRemoveLine.Cursor = Cursors.Hand;
            btnRemoveLine.FlatAppearance.BorderSize = 0;
            btnRemoveLine.FlatStyle = FlatStyle.Flat;
            btnRemoveLine.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnRemoveLine.ForeColor = Color.White;
            btnRemoveLine.Location = new Point(958, 24);
            btnRemoveLine.Name = "btnRemoveLine";
            btnRemoveLine.Size = new Size(94, 38);
            btnRemoveLine.TabIndex = 9;
            btnRemoveLine.Text = "Xóa dòng";
            btnRemoveLine.UseVisualStyleBackColor = false;

            // pnlSummaryFooter
            pnlSummaryFooter.BackColor = Color.White;
            pnlSummaryFooter.BorderStyle = BorderStyle.FixedSingle;
            pnlSummaryFooter.Controls.Add(btnSaveReceipt);
            pnlSummaryFooter.Controls.Add(btnCancelReceipt);
            pnlSummaryFooter.Controls.Add(lblTotalAmountValue);
            pnlSummaryFooter.Controls.Add(lblTotalAmountTitle);
            pnlSummaryFooter.Controls.Add(lblTotalQtyValue);
            pnlSummaryFooter.Controls.Add(lblTotalQtyTitle);
            pnlSummaryFooter.Dock = DockStyle.Bottom;
            pnlSummaryFooter.Location = new Point(0, 562);
            pnlSummaryFooter.Name = "pnlSummaryFooter";
            pnlSummaryFooter.Size = new Size(1078, 82);
            pnlSummaryFooter.TabIndex = 4;

            lblTotalQtyTitle.AutoSize = true;
            lblTotalQtyTitle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblTotalQtyTitle.ForeColor = Color.FromArgb(100, 116, 139);
            lblTotalQtyTitle.Location = new Point(20, 16);
            lblTotalQtyTitle.Name = "lblTotalQtyTitle";
            lblTotalQtyTitle.Size = new Size(92, 15);
            lblTotalQtyTitle.TabIndex = 0;
            lblTotalQtyTitle.Text = "Tổng số lượng";

            lblTotalQtyValue.AutoSize = true;
            lblTotalQtyValue.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            lblTotalQtyValue.ForeColor = Color.FromArgb(15, 23, 42);
            lblTotalQtyValue.Location = new Point(20, 36);
            lblTotalQtyValue.Name = "lblTotalQtyValue";
            lblTotalQtyValue.Size = new Size(134, 28);
            lblTotalQtyValue.TabIndex = 1;
            lblTotalQtyValue.Text = "18 sản phẩm";

            lblTotalAmountTitle.AutoSize = true;
            lblTotalAmountTitle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblTotalAmountTitle.ForeColor = Color.FromArgb(100, 116, 139);
            lblTotalAmountTitle.Location = new Point(268, 16);
            lblTotalAmountTitle.Name = "lblTotalAmountTitle";
            lblTotalAmountTitle.Size = new Size(101, 15);
            lblTotalAmountTitle.TabIndex = 2;
            lblTotalAmountTitle.Text = "Tổng tiền nhập";

            lblTotalAmountValue.AutoSize = true;
            lblTotalAmountValue.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            lblTotalAmountValue.ForeColor = Color.FromArgb(30, 58, 95);
            lblTotalAmountValue.Location = new Point(268, 36);
            lblTotalAmountValue.Name = "lblTotalAmountValue";
            lblTotalAmountValue.Size = new Size(192, 28);
            lblTotalAmountValue.TabIndex = 3;
            lblTotalAmountValue.Text = "490.000.000 VNĐ";

            btnSaveReceipt.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnSaveReceipt.BackColor = Color.FromArgb(22, 163, 74);
            btnSaveReceipt.Cursor = Cursors.Hand;
            btnSaveReceipt.FlatAppearance.BorderSize = 0;
            btnSaveReceipt.FlatStyle = FlatStyle.Flat;
            btnSaveReceipt.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnSaveReceipt.ForeColor = Color.White;
            btnSaveReceipt.Location = new Point(794, 20);
            btnSaveReceipt.Name = "btnSaveReceipt";
            btnSaveReceipt.Size = new Size(134, 42);
            btnSaveReceipt.TabIndex = 5;
            btnSaveReceipt.Text = "Lưu phiếu";
            btnSaveReceipt.UseVisualStyleBackColor = false;

            btnCancelReceipt.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnCancelReceipt.BackColor = Color.White;
            btnCancelReceipt.Cursor = Cursors.Hand;
            btnCancelReceipt.FlatAppearance.BorderColor = Color.FromArgb(220, 38, 38);
            btnCancelReceipt.FlatAppearance.BorderSize = 1;
            btnCancelReceipt.FlatStyle = FlatStyle.Flat;
            btnCancelReceipt.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnCancelReceipt.ForeColor = Color.FromArgb(220, 38, 38);
            btnCancelReceipt.Location = new Point(938, 20);
            btnCancelReceipt.Name = "btnCancelReceipt";
            btnCancelReceipt.Size = new Size(122, 42);
            btnCancelReceipt.TabIndex = 4;
            btnCancelReceipt.Text = "Hủy phiếu";
            btnCancelReceipt.UseVisualStyleBackColor = false;

            // pnlDetailsGridCard
            pnlDetailsGridCard.BackColor = Color.White;
            pnlDetailsGridCard.BorderStyle = BorderStyle.FixedSingle;
            pnlDetailsGridCard.Controls.Add(dgvStockInItems);
            pnlDetailsGridCard.Controls.Add(lblSectionDetailTitle);
            pnlDetailsGridCard.Dock = DockStyle.Fill;
            pnlDetailsGridCard.Location = new Point(0, 234);
            pnlDetailsGridCard.Name = "pnlDetailsGridCard";
            pnlDetailsGridCard.Padding = new Padding(14, 12, 14, 12);
            pnlDetailsGridCard.Size = new Size(1078, 328);
            pnlDetailsGridCard.TabIndex = 3;

            lblSectionDetailTitle.Dock = DockStyle.Top;
            lblSectionDetailTitle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblSectionDetailTitle.ForeColor = Color.FromArgb(30, 58, 95);
            lblSectionDetailTitle.Location = new Point(14, 12);
            lblSectionDetailTitle.Name = "lblSectionDetailTitle";
            lblSectionDetailTitle.Size = new Size(1048, 28);
            lblSectionDetailTitle.TabIndex = 0;
            lblSectionDetailTitle.Text = "CHI TIẾT PHIẾU NHẬP HÀNG";

            // dgvStockInItems
            dgvStockInItems.AllowUserToAddRows = false;
            dgvStockInItems.AllowUserToDeleteRows = false;
            dgvStockInItems.AllowUserToResizeRows = false;
            dgvAltCellStyle.BackColor = Color.FromArgb(248, 250, 252);
            dgvAltCellStyle.ForeColor = Color.FromArgb(15, 23, 42);
            dgvAltCellStyle.SelectionBackColor = Color.FromArgb(219, 234, 254);
            dgvAltCellStyle.SelectionForeColor = Color.FromArgb(15, 23, 42);
            dgvStockInItems.AlternatingRowsDefaultCellStyle = dgvAltCellStyle;
            dgvStockInItems.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvStockInItems.BackgroundColor = Color.White;
            dgvStockInItems.BorderStyle = BorderStyle.None;
            dgvStockInItems.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvStockInItems.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgvHeaderStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dgvHeaderStyle.BackColor = Color.FromArgb(30, 58, 95);
            dgvHeaderStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            dgvHeaderStyle.ForeColor = Color.White;
            dgvHeaderStyle.Padding = new Padding(6, 0, 6, 0);
            dgvStockInItems.ColumnHeadersDefaultCellStyle = dgvHeaderStyle;
            dgvStockInItems.ColumnHeadersHeight = 40;
            dgvStockInItems.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvStockInItems.Columns.AddRange(new DataGridViewColumn[] { colStockProductId, colStockProductName, colStockImei, colStockQty, colStockUnitPrice, colStockLineTotal });
            dgvCellStyle.BackColor = Color.White;
            dgvCellStyle.Font = new Font("Segoe UI", 9.5F);
            dgvCellStyle.ForeColor = Color.FromArgb(15, 23, 42);
            dgvCellStyle.Padding = new Padding(6, 0, 6, 0);
            dgvCellStyle.SelectionBackColor = Color.FromArgb(219, 234, 254);
            dgvCellStyle.SelectionForeColor = Color.FromArgb(15, 23, 42);
            dgvStockInItems.DefaultCellStyle = dgvCellStyle;
            dgvStockInItems.Dock = DockStyle.Fill;
            dgvStockInItems.EnableHeadersVisualStyles = false;
            dgvStockInItems.GridColor = Color.FromArgb(226, 232, 240);
            dgvStockInItems.Location = new Point(14, 40);
            dgvStockInItems.Name = "dgvStockInItems";
            dgvStockInItems.ReadOnly = true;
            dgvStockInItems.RowHeadersVisible = false;
            dgvStockInItems.RowTemplate.Height = 38;
            dgvStockInItems.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvStockInItems.Size = new Size(1048, 274);
            dgvStockInItems.TabIndex = 1;

            colCenterStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colRightStyle.Alignment = DataGridViewContentAlignment.MiddleRight;

            colStockProductId.DefaultCellStyle = colCenterStyle;
            colStockProductId.FillWeight = 70F;
            colStockProductId.HeaderText = "Mã SP";
            colStockProductId.Name = "colStockProductId";
            colStockProductId.ReadOnly = true;

            colStockProductName.FillWeight = 160F;
            colStockProductName.HeaderText = "Tên sản phẩm";
            colStockProductName.Name = "colStockProductName";
            colStockProductName.ReadOnly = true;

            colStockImei.DefaultCellStyle = colCenterStyle;
            colStockImei.FillWeight = 130F;
            colStockImei.HeaderText = "IMEI / Serial";
            colStockImei.Name = "colStockImei";
            colStockImei.ReadOnly = true;

            colStockQty.DefaultCellStyle = colCenterStyle;
            colStockQty.FillWeight = 50F;
            colStockQty.HeaderText = "SL";
            colStockQty.Name = "colStockQty";
            colStockQty.ReadOnly = true;

            colStockUnitPrice.DefaultCellStyle = colRightStyle;
            colStockUnitPrice.FillWeight = 100F;
            colStockUnitPrice.HeaderText = "Đơn giá nhập";
            colStockUnitPrice.Name = "colStockUnitPrice";
            colStockUnitPrice.ReadOnly = true;

            colStockLineTotal.DefaultCellStyle = colRightStyle;
            colStockLineTotal.FillWeight = 100F;
            colStockLineTotal.HeaderText = "Thành tiền";
            colStockLineTotal.Name = "colStockLineTotal";
            colStockLineTotal.ReadOnly = true;

            // Events
            txtSearchProduct.TextChanged += TxtSearchProduct_TextChanged;
            cboSelectProduct.SelectedIndexChanged += CboSelectProduct_SelectedIndexChanged;
            txtImei.KeyDown += TxtImei_KeyDown;
            btnAddProduct.Click += BtnAddProduct_Click;
            btnRemoveLine.Click += BtnRemoveLine_Click;
            dgvStockInItems.KeyDown += DgvStockInItems_KeyDown;
            btnSaveReceipt.Click += BtnSaveReceipt_Click;
            btnCancelReceipt.Click += BtnCancelReceipt_Click;

            // UcStockIn
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(241, 245, 249);
            Controls.Add(pnlDetailsGridCard);
            Controls.Add(pnlSummaryFooter);
            Controls.Add(pnlProductSelector);
            Controls.Add(pnlStockInInfo);
            Controls.Add(pnlTopHeader);
            Name = "UcStockIn";
            Size = new Size(1078, 644);
            pnlTopHeader.ResumeLayout(false);
            pnlStockInInfo.ResumeLayout(false);
            pnlStockInInfo.PerformLayout();
            pnlProductSelector.ResumeLayout(false);
            pnlProductSelector.PerformLayout();
            pnlDetailsGridCard.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvStockInItems).EndInit();
            pnlSummaryFooter.ResumeLayout(false);
            pnlSummaryFooter.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlTopHeader;
        private Label lblTitle;
        private Label lblSubtitle;
        private Panel pnlStockInInfo;
        private Label lblSectionInfoTitle;
        private Label lblStockInId;
        private TextBox txtStockInId;
        private Label lblImportDate;
        private DateTimePicker dtpImportDate;
        private Label lblSupplier;
        private ComboBox cboSupplier;
        private Label lblStaffName;
        private TextBox txtStaffName;
        private Panel pnlProductSelector;
        private Label lblSearchProduct;
        private TextBox txtSearchProduct;
        private Label lblSelectProduct;
        private ComboBox cboSelectProduct;
        private Label lblImei;
        private TextBox txtImei;
        private Label lblUnitPrice;
        private TextBox txtUnitPrice;
        private Button btnAddProduct;
        private Button btnRemoveLine;
        private Panel pnlDetailsGridCard;
        private Label lblSectionDetailTitle;
        private DataGridView dgvStockInItems;
        private DataGridViewTextBoxColumn colStockProductId;
        private DataGridViewTextBoxColumn colStockProductName;
        private DataGridViewTextBoxColumn colStockImei;
        private DataGridViewTextBoxColumn colStockQty;
        private DataGridViewTextBoxColumn colStockUnitPrice;
        private DataGridViewTextBoxColumn colStockLineTotal;
        private Panel pnlSummaryFooter;
        private Label lblTotalQtyTitle;
        private Label lblTotalQtyValue;
        private Label lblTotalAmountTitle;
        private Label lblTotalAmountValue;
        private Button btnCancelReceipt;
        private Button btnSaveReceipt;
    }
}
