namespace _6551071031_TranTienHop_QLDienThoaiLaptop.UserControls
{
    partial class UcProductList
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
            DataGridViewCellStyle colRightStyle = new DataGridViewCellStyle();
            DataGridViewCellStyle colCenterStyle = new DataGridViewCellStyle();

            pnlTopHeader = new Panel();
            btnRefresh = new Button();
            btnDeleteProduct = new Button();
            btnEditProduct = new Button();
            btnAddProduct = new Button();
            lblSubtitle = new Label();
            lblTitle = new Label();
            pnlFilterBar = new Panel();
            cboStockStatus = new ComboBox();
            lblStockFilter = new Label();
            cboBrand = new ComboBox();
            lblBrandFilter = new Label();
            cboCategory = new ComboBox();
            lblCategoryFilter = new Label();
            txtSearch = new TextBox();
            lblSearchLabel = new Label();
            pnlGridCard = new Panel();
            dgvProducts = new DataGridView();
            colProductId = new DataGridViewTextBoxColumn();
            colProductName = new DataGridViewTextBoxColumn();
            colDeviceType = new DataGridViewTextBoxColumn();
            colBrand = new DataGridViewTextBoxColumn();
            colCpu = new DataGridViewTextBoxColumn();
            colRam = new DataGridViewTextBoxColumn();
            colSsd = new DataGridViewTextBoxColumn();
            colImportPrice = new DataGridViewTextBoxColumn();
            colSellingPrice = new DataGridViewTextBoxColumn();
            colStockQty = new DataGridViewTextBoxColumn();
            colWarranty = new DataGridViewTextBoxColumn();
            colStatus = new DataGridViewTextBoxColumn();

            pnlTopHeader.SuspendLayout();
            pnlFilterBar.SuspendLayout();
            pnlGridCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvProducts).BeginInit();
            SuspendLayout();

            // pnlTopHeader
            pnlTopHeader.BackColor = Color.FromArgb(241, 245, 249);
            pnlTopHeader.Controls.Add(btnRefresh);
            pnlTopHeader.Controls.Add(btnDeleteProduct);
            pnlTopHeader.Controls.Add(btnEditProduct);
            pnlTopHeader.Controls.Add(btnAddProduct);
            pnlTopHeader.Controls.Add(lblSubtitle);
            pnlTopHeader.Controls.Add(lblTitle);
            pnlTopHeader.Dock = DockStyle.Top;
            pnlTopHeader.Location = new Point(0, 0);
            pnlTopHeader.Name = "pnlTopHeader";
            pnlTopHeader.Size = new Size(1078, 58);
            pnlTopHeader.TabIndex = 0;

            lblTitle.Font = new Font("Segoe UI", 14.5F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(15, 23, 42);
            lblTitle.Location = new Point(0, 2);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(420, 28);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "QUẢN LÝ SẢN PHẨM";

            lblSubtitle.Font = new Font("Segoe UI", 9F);
            lblSubtitle.ForeColor = Color.FromArgb(100, 116, 139);
            lblSubtitle.Location = new Point(2, 31);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(480, 20);
            lblSubtitle.TabIndex = 1;
            lblSubtitle.Text = "Danh mục điện thoại, laptop, cấu hình kỹ thuật và giá niêm yết";

            btnAddProduct.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnAddProduct.BackColor = Color.FromArgb(37, 99, 235);
            btnAddProduct.Cursor = Cursors.Hand;
            btnAddProduct.FlatAppearance.BorderSize = 0;
            btnAddProduct.FlatStyle = FlatStyle.Flat;
            btnAddProduct.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnAddProduct.ForeColor = Color.White;
            btnAddProduct.Location = new Point(636, 10);
            btnAddProduct.Name = "btnAddProduct";
            btnAddProduct.Size = new Size(142, 38);
            btnAddProduct.TabIndex = 2;
            btnAddProduct.Text = "+ Thêm sản phẩm";
            btnAddProduct.UseVisualStyleBackColor = false;

            btnEditProduct.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnEditProduct.BackColor = Color.FromArgb(30, 58, 95);
            btnEditProduct.Cursor = Cursors.Hand;
            btnEditProduct.FlatAppearance.BorderSize = 0;
            btnEditProduct.FlatStyle = FlatStyle.Flat;
            btnEditProduct.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnEditProduct.ForeColor = Color.White;
            btnEditProduct.Location = new Point(788, 10);
            btnEditProduct.Name = "btnEditProduct";
            btnEditProduct.Size = new Size(86, 38);
            btnEditProduct.TabIndex = 3;
            btnEditProduct.Text = "Sửa";
            btnEditProduct.UseVisualStyleBackColor = false;

            btnDeleteProduct.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnDeleteProduct.BackColor = Color.FromArgb(220, 38, 38);
            btnDeleteProduct.Cursor = Cursors.Hand;
            btnDeleteProduct.FlatAppearance.BorderSize = 0;
            btnDeleteProduct.FlatStyle = FlatStyle.Flat;
            btnDeleteProduct.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnDeleteProduct.ForeColor = Color.White;
            btnDeleteProduct.Location = new Point(884, 10);
            btnDeleteProduct.Name = "btnDeleteProduct";
            btnDeleteProduct.Size = new Size(86, 38);
            btnDeleteProduct.TabIndex = 4;
            btnDeleteProduct.Text = "Xóa";
            btnDeleteProduct.UseVisualStyleBackColor = false;

            btnRefresh.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnRefresh.BackColor = Color.White;
            btnRefresh.Cursor = Cursors.Hand;
            btnRefresh.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btnRefresh.FlatAppearance.BorderSize = 1;
            btnRefresh.FlatStyle = FlatStyle.Flat;
            btnRefresh.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnRefresh.ForeColor = Color.FromArgb(51, 65, 85);
            btnRefresh.Location = new Point(980, 10);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(98, 38);
            btnRefresh.TabIndex = 5;
            btnRefresh.Text = "Làm mới";
            btnRefresh.UseVisualStyleBackColor = false;

            // pnlFilterBar
            pnlFilterBar.BackColor = Color.White;
            pnlFilterBar.BorderStyle = BorderStyle.FixedSingle;
            pnlFilterBar.Controls.Add(cboStockStatus);
            pnlFilterBar.Controls.Add(lblStockFilter);
            pnlFilterBar.Controls.Add(cboBrand);
            pnlFilterBar.Controls.Add(lblBrandFilter);
            pnlFilterBar.Controls.Add(cboCategory);
            pnlFilterBar.Controls.Add(lblCategoryFilter);
            pnlFilterBar.Controls.Add(txtSearch);
            pnlFilterBar.Controls.Add(lblSearchLabel);
            pnlFilterBar.Dock = DockStyle.Top;
            pnlFilterBar.Location = new Point(0, 58);
            pnlFilterBar.Name = "pnlFilterBar";
            pnlFilterBar.Size = new Size(1078, 76);
            pnlFilterBar.TabIndex = 1;

            lblSearchLabel.AutoSize = true;
            lblSearchLabel.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblSearchLabel.ForeColor = Color.FromArgb(71, 85, 105);
            lblSearchLabel.Location = new Point(16, 12);
            lblSearchLabel.Name = "lblSearchLabel";
            lblSearchLabel.Size = new Size(105, 15);
            lblSearchLabel.TabIndex = 0;
            lblSearchLabel.Text = "Tìm kiếm sản phẩm";

            txtSearch.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtSearch.BackColor = Color.FromArgb(248, 250, 252);
            txtSearch.BorderStyle = BorderStyle.FixedSingle;
            txtSearch.Font = new Font("Segoe UI", 10F);
            txtSearch.ForeColor = Color.FromArgb(15, 23, 42);
            txtSearch.Location = new Point(16, 32);
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "Nhập mã sản phẩm, tên điện thoại hoặc laptop...";
            txtSearch.Size = new Size(484, 25);
            txtSearch.TabIndex = 1;

            lblCategoryFilter.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblCategoryFilter.AutoSize = true;
            lblCategoryFilter.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblCategoryFilter.ForeColor = Color.FromArgb(71, 85, 105);
            lblCategoryFilter.Location = new Point(520, 12);
            lblCategoryFilter.Name = "lblCategoryFilter";
            lblCategoryFilter.Size = new Size(83, 15);
            lblCategoryFilter.TabIndex = 2;
            lblCategoryFilter.Text = "Loại sản phẩm";

            cboCategory.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            cboCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            cboCategory.Font = new Font("Segoe UI", 9.5F);
            cboCategory.FormattingEnabled = true;
            cboCategory.Items.AddRange(new object[] { "Tất cả loại", "Điện thoại", "Laptop" });
            cboCategory.Location = new Point(520, 32);
            cboCategory.Name = "cboCategory";
            cboCategory.Size = new Size(164, 24);
            cboCategory.TabIndex = 3;

            lblBrandFilter.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblBrandFilter.AutoSize = true;
            lblBrandFilter.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblBrandFilter.ForeColor = Color.FromArgb(71, 85, 105);
            lblBrandFilter.Location = new Point(700, 12);
            lblBrandFilter.Name = "lblBrandFilter";
            lblBrandFilter.Size = new Size(85, 15);
            lblBrandFilter.TabIndex = 4;
            lblBrandFilter.Text = "Hãng sản xuất";

            cboBrand.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            cboBrand.DropDownStyle = ComboBoxStyle.DropDownList;
            cboBrand.Font = new Font("Segoe UI", 9.5F);
            cboBrand.FormattingEnabled = true;
            cboBrand.Items.AddRange(new object[] { "Tất cả hãng", "Apple", "Samsung", "Dell", "Asus", "Lenovo", "Xiaomi" });
            cboBrand.Location = new Point(700, 32);
            cboBrand.Name = "cboBrand";
            cboBrand.Size = new Size(164, 24);
            cboBrand.TabIndex = 5;

            lblStockFilter.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblStockFilter.AutoSize = true;
            lblStockFilter.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblStockFilter.ForeColor = Color.FromArgb(71, 85, 105);
            lblStockFilter.Location = new Point(880, 12);
            lblStockFilter.Name = "lblStockFilter";
            lblStockFilter.Size = new Size(113, 15);
            lblStockFilter.TabIndex = 6;
            lblStockFilter.Text = "Tình trạng tồn kho";

            cboStockStatus.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            cboStockStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cboStockStatus.Font = new Font("Segoe UI", 9.5F);
            cboStockStatus.FormattingEnabled = true;
            cboStockStatus.Items.AddRange(new object[] { "Tất cả trạng thái", "Còn hàng", "Sắp hết", "Hết hàng" });
            cboStockStatus.Location = new Point(880, 32);
            cboStockStatus.Name = "cboStockStatus";
            cboStockStatus.Size = new Size(182, 24);
            cboStockStatus.TabIndex = 7;

            // pnlGridCard
            pnlGridCard.BackColor = Color.White;
            pnlGridCard.BorderStyle = BorderStyle.FixedSingle;
            pnlGridCard.Controls.Add(dgvProducts);
            pnlGridCard.Dock = DockStyle.Fill;
            pnlGridCard.Location = new Point(0, 134);
            pnlGridCard.Name = "pnlGridCard";
            pnlGridCard.Padding = new Padding(14);
            pnlGridCard.Size = new Size(1078, 510);
            pnlGridCard.TabIndex = 2;

            // dgvProducts
            dgvProducts.AllowUserToAddRows = false;
            dgvProducts.AllowUserToDeleteRows = false;
            dgvProducts.AllowUserToResizeRows = false;
            dgvAltCellStyle.BackColor = Color.FromArgb(248, 250, 252);
            dgvAltCellStyle.ForeColor = Color.FromArgb(15, 23, 42);
            dgvAltCellStyle.SelectionBackColor = Color.FromArgb(219, 234, 254);
            dgvAltCellStyle.SelectionForeColor = Color.FromArgb(15, 23, 42);
            dgvProducts.AlternatingRowsDefaultCellStyle = dgvAltCellStyle;
            dgvProducts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvProducts.BackgroundColor = Color.White;
            dgvProducts.BorderStyle = BorderStyle.None;
            dgvProducts.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvProducts.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgvHeaderStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dgvHeaderStyle.BackColor = Color.FromArgb(30, 58, 95);
            dgvHeaderStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            dgvHeaderStyle.ForeColor = Color.White;
            dgvHeaderStyle.Padding = new Padding(6, 0, 6, 0);
            dgvProducts.ColumnHeadersDefaultCellStyle = dgvHeaderStyle;
            dgvProducts.ColumnHeadersHeight = 40;
            dgvProducts.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvProducts.Columns.AddRange(new DataGridViewColumn[] { colProductId, colProductName, colDeviceType, colBrand, colCpu, colRam, colSsd, colImportPrice, colSellingPrice, colStockQty, colWarranty, colStatus });
            dgvCellStyle.BackColor = Color.White;
            dgvCellStyle.Font = new Font("Segoe UI", 9.5F);
            dgvCellStyle.ForeColor = Color.FromArgb(15, 23, 42);
            dgvCellStyle.Padding = new Padding(6, 0, 6, 0);
            dgvCellStyle.SelectionBackColor = Color.FromArgb(219, 234, 254);
            dgvCellStyle.SelectionForeColor = Color.FromArgb(15, 23, 42);
            dgvProducts.DefaultCellStyle = dgvCellStyle;
            dgvProducts.Dock = DockStyle.Fill;
            dgvProducts.EnableHeadersVisualStyles = false;
            dgvProducts.GridColor = Color.FromArgb(226, 232, 240);
            dgvProducts.Location = new Point(14, 14);
            dgvProducts.Name = "dgvProducts";
            dgvProducts.ReadOnly = true;
            dgvProducts.RowHeadersVisible = false;
            dgvProducts.RowTemplate.Height = 38;
            dgvProducts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvProducts.Size = new Size(1048, 480);
            dgvProducts.TabIndex = 0;

            colRightStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            colCenterStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            colProductId.FillWeight = 62F;
            colProductId.HeaderText = "Mã SP";
            colProductId.Name = "colProductId";
            colProductId.ReadOnly = true;

            colProductName.FillWeight = 145F;
            colProductName.HeaderText = "Tên sản phẩm";
            colProductName.Name = "colProductName";
            colProductName.ReadOnly = true;

            colDeviceType.FillWeight = 78F;
            colDeviceType.HeaderText = "Loại thiết bị";
            colDeviceType.Name = "colDeviceType";
            colDeviceType.ReadOnly = true;

            colBrand.FillWeight = 68F;
            colBrand.HeaderText = "Hãng";
            colBrand.Name = "colBrand";
            colBrand.ReadOnly = true;

            colCpu.FillWeight = 110F;
            colCpu.HeaderText = "CPU";
            colCpu.Name = "colCpu";
            colCpu.ReadOnly = true;

            colRam.FillWeight = 56F;
            colRam.HeaderText = "RAM";
            colRam.Name = "colRam";
            colRam.ReadOnly = true;

            colSsd.FillWeight = 58F;
            colSsd.HeaderText = "SSD";
            colSsd.Name = "colSsd";
            colSsd.ReadOnly = true;

            colImportPrice.DefaultCellStyle = colRightStyle;
            colImportPrice.FillWeight = 92F;
            colImportPrice.HeaderText = "Giá nhập";
            colImportPrice.Name = "colImportPrice";
            colImportPrice.ReadOnly = true;

            colSellingPrice.DefaultCellStyle = colRightStyle;
            colSellingPrice.FillWeight = 92F;
            colSellingPrice.HeaderText = "Giá bán";
            colSellingPrice.Name = "colSellingPrice";
            colSellingPrice.ReadOnly = true;

            colStockQty.DefaultCellStyle = colCenterStyle;
            colStockQty.FillWeight = 62F;
            colStockQty.HeaderText = "Tồn kho";
            colStockQty.Name = "colStockQty";
            colStockQty.ReadOnly = true;

            colWarranty.DefaultCellStyle = colCenterStyle;
            colWarranty.FillWeight = 72F;
            colWarranty.HeaderText = "Bảo hành";
            colWarranty.Name = "colWarranty";
            colWarranty.ReadOnly = true;

            colStatus.DefaultCellStyle = colCenterStyle;
            colStatus.FillWeight = 78F;
            colStatus.HeaderText = "Trạng thái";
            colStatus.Name = "colStatus";
            colStatus.ReadOnly = true;

            // UcProductList
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(241, 245, 249);
            Controls.Add(pnlGridCard);
            Controls.Add(pnlFilterBar);
            Controls.Add(pnlTopHeader);
            Name = "UcProductList";
            Size = new Size(1078, 644);
            pnlTopHeader.ResumeLayout(false);
            pnlFilterBar.ResumeLayout(false);
            pnlFilterBar.PerformLayout();
            pnlGridCard.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvProducts).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlTopHeader;
        private Label lblTitle;
        private Label lblSubtitle;
        private Button btnAddProduct;
        private Button btnEditProduct;
        private Button btnDeleteProduct;
        private Button btnRefresh;
        private Panel pnlFilterBar;
        private Label lblSearchLabel;
        private TextBox txtSearch;
        private Label lblCategoryFilter;
        private ComboBox cboCategory;
        private Label lblBrandFilter;
        private ComboBox cboBrand;
        private Label lblStockFilter;
        private ComboBox cboStockStatus;
        private Panel pnlGridCard;
        private DataGridView dgvProducts;
        private DataGridViewTextBoxColumn colProductId;
        private DataGridViewTextBoxColumn colProductName;
        private DataGridViewTextBoxColumn colDeviceType;
        private DataGridViewTextBoxColumn colBrand;
        private DataGridViewTextBoxColumn colCpu;
        private DataGridViewTextBoxColumn colRam;
        private DataGridViewTextBoxColumn colSsd;
        private DataGridViewTextBoxColumn colImportPrice;
        private DataGridViewTextBoxColumn colSellingPrice;
        private DataGridViewTextBoxColumn colStockQty;
        private DataGridViewTextBoxColumn colWarranty;
        private DataGridViewTextBoxColumn colStatus;
    }
}
