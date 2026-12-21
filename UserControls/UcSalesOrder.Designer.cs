namespace _6551071031_TranTienHop_QLDienThoaiLaptop.UserControls
{
    partial class UcSalesOrder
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

            tlpSalesRoot = new TableLayoutPanel();
            pnlCatalogArea = new Panel();
            flpProductCards = new FlowLayoutPanel();

            pnlCard1 = new Panel();
            picCard1 = new PictureBox();
            lblCardName1 = new Label();
            lblCardPrice1 = new Label();
            lblCardStock1 = new Label();
            btnCardAdd1 = new Button();

            pnlCard2 = new Panel();
            picCard2 = new PictureBox();
            lblCardName2 = new Label();
            lblCardPrice2 = new Label();
            lblCardStock2 = new Label();
            btnCardAdd2 = new Button();

            pnlCard3 = new Panel();
            picCard3 = new PictureBox();
            lblCardName3 = new Label();
            lblCardPrice3 = new Label();
            lblCardStock3 = new Label();
            btnCardAdd3 = new Button();

            pnlCard4 = new Panel();
            picCard4 = new PictureBox();
            lblCardName4 = new Label();
            lblCardPrice4 = new Label();
            lblCardStock4 = new Label();
            btnCardAdd4 = new Button();

            pnlCard5 = new Panel();
            picCard5 = new PictureBox();
            lblCardName5 = new Label();
            lblCardPrice5 = new Label();
            lblCardStock5 = new Label();
            btnCardAdd5 = new Button();

            pnlCard6 = new Panel();
            picCard6 = new PictureBox();
            lblCardName6 = new Label();
            lblCardPrice6 = new Label();
            lblCardStock6 = new Label();
            btnCardAdd6 = new Button();

            pnlCatalogFilter = new Panel();
            cboDeviceType = new ComboBox();
            txtSearchProduct = new TextBox();
            lblCatalogTitle = new Label();
            pnlCartArea = new Panel();
            pnlCartControls = new Panel();
            btnRemoveCartItem = new Button();
            btnIncreaseQty = new Button();
            txtSelectedQty = new TextBox();
            btnDecreaseQty = new Button();
            lblSelectedQtyLabel = new Label();
            dgvCart = new DataGridView();
            colCartProductName = new DataGridViewTextBoxColumn();
            colCartImei = new DataGridViewTextBoxColumn();
            colCartQty = new DataGridViewTextBoxColumn();
            colCartUnitPrice = new DataGridViewTextBoxColumn();
            colCartLineTotal = new DataGridViewTextBoxColumn();
            pnlCartHeader = new Panel();
            lblCartCountBadge = new Label();
            lblCartTitle = new Label();
            pnlCheckoutArea = new Panel();
            btnCancelOrder = new Button();
            btnPrintInvoice = new Button();
            btnPay = new Button();
            cboPaymentMethod = new ComboBox();
            lblPaymentMethod = new Label();
            pnlTotalHighlight = new Panel();
            lblGrandTotalValue = new Label();
            lblGrandTotalTitle = new Label();
            txtDiscount = new TextBox();
            lblDiscount = new Label();
            lblSubTotalValue = new Label();
            lblSubTotalTitle = new Label();
            pnlDivider1 = new Panel();
            txtCustomerPhone = new TextBox();
            lblCustomerPhone = new Label();
            txtCustomerName = new TextBox();
            lblCustomerName = new Label();
            lblCheckoutTitle = new Label();

            tlpSalesRoot.SuspendLayout();
            pnlCatalogArea.SuspendLayout();
            flpProductCards.SuspendLayout();
            pnlCard1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picCard1).BeginInit();
            pnlCard2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picCard2).BeginInit();
            pnlCard3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picCard3).BeginInit();
            pnlCard4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picCard4).BeginInit();
            pnlCard5.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picCard5).BeginInit();
            pnlCard6.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picCard6).BeginInit();
            pnlCatalogFilter.SuspendLayout();
            pnlCartArea.SuspendLayout();
            pnlCartControls.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCart).BeginInit();
            pnlCartHeader.SuspendLayout();
            pnlCheckoutArea.SuspendLayout();
            pnlTotalHighlight.SuspendLayout();
            SuspendLayout();

            // tlpSalesRoot
            tlpSalesRoot.BackColor = Color.FromArgb(241, 245, 249);
            tlpSalesRoot.ColumnCount = 3;
            tlpSalesRoot.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 42F));
            tlpSalesRoot.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 32F));
            tlpSalesRoot.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 26F));
            tlpSalesRoot.Controls.Add(pnlCatalogArea, 0, 0);
            tlpSalesRoot.Controls.Add(pnlCartArea, 1, 0);
            tlpSalesRoot.Controls.Add(pnlCheckoutArea, 2, 0);
            tlpSalesRoot.Dock = DockStyle.Fill;
            tlpSalesRoot.Location = new Point(0, 0);
            tlpSalesRoot.Name = "tlpSalesRoot";
            tlpSalesRoot.RowCount = 1;
            tlpSalesRoot.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpSalesRoot.Size = new Size(1078, 644);
            tlpSalesRoot.TabIndex = 0;

            // pnlCatalogArea
            pnlCatalogArea.BackColor = Color.White;
            pnlCatalogArea.BorderStyle = BorderStyle.FixedSingle;
            pnlCatalogArea.Controls.Add(flpProductCards);
            pnlCatalogArea.Controls.Add(pnlCatalogFilter);
            pnlCatalogArea.Controls.Add(lblCatalogTitle);
            pnlCatalogArea.Dock = DockStyle.Fill;
            pnlCatalogArea.Location = new Point(0, 0);
            pnlCatalogArea.Margin = new Padding(0, 0, 10, 0);
            pnlCatalogArea.Name = "pnlCatalogArea";
            pnlCatalogArea.Padding = new Padding(12);
            pnlCatalogArea.Size = new Size(442, 644);
            pnlCatalogArea.TabIndex = 0;

            lblCatalogTitle.Dock = DockStyle.Top;
            lblCatalogTitle.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            lblCatalogTitle.ForeColor = Color.FromArgb(30, 58, 95);
            lblCatalogTitle.Location = new Point(12, 12);
            lblCatalogTitle.Name = "lblCatalogTitle";
            lblCatalogTitle.Size = new Size(416, 28);
            lblCatalogTitle.TabIndex = 0;
            lblCatalogTitle.Text = "DANH SÁCH SẢN PHẨM";

            pnlCatalogFilter.BackColor = Color.White;
            pnlCatalogFilter.Controls.Add(cboDeviceType);
            pnlCatalogFilter.Controls.Add(txtSearchProduct);
            pnlCatalogFilter.Dock = DockStyle.Top;
            pnlCatalogFilter.Location = new Point(12, 40);
            pnlCatalogFilter.Name = "pnlCatalogFilter";
            pnlCatalogFilter.Size = new Size(416, 42);
            pnlCatalogFilter.TabIndex = 1;

            txtSearchProduct.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtSearchProduct.Font = new Font("Segoe UI", 9.5F);
            txtSearchProduct.Location = new Point(0, 6);
            txtSearchProduct.Name = "txtSearchProduct";
            txtSearchProduct.PlaceholderText = "Tìm tên hoặc mã sản phẩm...";
            txtSearchProduct.Size = new Size(266, 24);
            txtSearchProduct.TabIndex = 0;

            cboDeviceType.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            cboDeviceType.DropDownStyle = ComboBoxStyle.DropDownList;
            cboDeviceType.Font = new Font("Segoe UI", 9.5F);
            cboDeviceType.FormattingEnabled = true;
            cboDeviceType.Items.AddRange(new object[] { "Tất cả thiết bị", "Điện thoại", "Laptop" });
            cboDeviceType.Location = new Point(276, 6);
            cboDeviceType.Name = "cboDeviceType";
            cboDeviceType.Size = new Size(140, 24);
            cboDeviceType.TabIndex = 1;

            flpProductCards.AutoScroll = true;
            flpProductCards.BackColor = Color.FromArgb(248, 250, 252);
            flpProductCards.Controls.Add(pnlCard1);
            flpProductCards.Controls.Add(pnlCard2);
            flpProductCards.Controls.Add(pnlCard3);
            flpProductCards.Controls.Add(pnlCard4);
            flpProductCards.Controls.Add(pnlCard5);
            flpProductCards.Controls.Add(pnlCard6);
            flpProductCards.Dock = DockStyle.Fill;
            flpProductCards.Location = new Point(12, 82);
            flpProductCards.Name = "flpProductCards";
            flpProductCards.Padding = new Padding(6, 8, 2, 6);
            flpProductCards.Size = new Size(416, 548);
            flpProductCards.TabIndex = 2;

            // Card 1
            pnlCard1.BackColor = Color.White;
            pnlCard1.BorderStyle = BorderStyle.FixedSingle;
            pnlCard1.Controls.Add(btnCardAdd1);
            pnlCard1.Controls.Add(lblCardStock1);
            pnlCard1.Controls.Add(lblCardPrice1);
            pnlCard1.Controls.Add(lblCardName1);
            pnlCard1.Controls.Add(picCard1);
            pnlCard1.Location = new Point(6, 8);
            pnlCard1.Margin = new Padding(0, 0, 8, 8);
            pnlCard1.Name = "pnlCard1";
            pnlCard1.Size = new Size(184, 226);
            pnlCard1.TabIndex = 0;

            picCard1.BackColor = Color.FromArgb(248, 250, 252);
            picCard1.Location = new Point(10, 10);
            picCard1.Name = "picCard1";
            picCard1.Size = new Size(162, 82);
            picCard1.SizeMode = PictureBoxSizeMode.Zoom;
            picCard1.TabIndex = 0;
            picCard1.TabStop = false;

            lblCardName1.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblCardName1.ForeColor = Color.FromArgb(15, 23, 42);
            lblCardName1.Location = new Point(10, 98);
            lblCardName1.Name = "lblCardName1";
            lblCardName1.Size = new Size(162, 36);
            lblCardName1.TabIndex = 1;
            lblCardName1.Text = "iPhone 16 Pro Max 256GB";

            lblCardPrice1.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblCardPrice1.ForeColor = Color.FromArgb(37, 99, 235);
            lblCardPrice1.Location = new Point(10, 136);
            lblCardPrice1.Name = "lblCardPrice1";
            lblCardPrice1.Size = new Size(162, 20);
            lblCardPrice1.TabIndex = 2;
            lblCardPrice1.Text = "32.990.000 đ";

            lblCardStock1.Font = new Font("Segoe UI", 8.5F);
            lblCardStock1.ForeColor = Color.FromArgb(100, 116, 139);
            lblCardStock1.Location = new Point(10, 158);
            lblCardStock1.Name = "lblCardStock1";
            lblCardStock1.Size = new Size(162, 18);
            lblCardStock1.TabIndex = 3;
            lblCardStock1.Text = "Tồn kho: 18 máy";

            btnCardAdd1.BackColor = Color.FromArgb(30, 58, 95);
            btnCardAdd1.Cursor = Cursors.Hand;
            btnCardAdd1.FlatAppearance.BorderSize = 0;
            btnCardAdd1.FlatStyle = FlatStyle.Flat;
            btnCardAdd1.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnCardAdd1.ForeColor = Color.White;
            btnCardAdd1.Location = new Point(10, 182);
            btnCardAdd1.Name = "btnCardAdd1";
            btnCardAdd1.Size = new Size(162, 32);
            btnCardAdd1.TabIndex = 4;
            btnCardAdd1.Text = "+ Thêm vào giỏ";
            btnCardAdd1.UseVisualStyleBackColor = false;

            // Card 2
            pnlCard2.BackColor = Color.White;
            pnlCard2.BorderStyle = BorderStyle.FixedSingle;
            pnlCard2.Controls.Add(btnCardAdd2);
            pnlCard2.Controls.Add(lblCardStock2);
            pnlCard2.Controls.Add(lblCardPrice2);
            pnlCard2.Controls.Add(lblCardName2);
            pnlCard2.Controls.Add(picCard2);
            pnlCard2.Location = new Point(198, 8);
            pnlCard2.Margin = new Padding(0, 0, 8, 8);
            pnlCard2.Name = "pnlCard2";
            pnlCard2.Size = new Size(184, 226);
            pnlCard2.TabIndex = 1;

            picCard2.BackColor = Color.FromArgb(248, 250, 252);
            picCard2.Location = new Point(10, 10);
            picCard2.Name = "picCard2";
            picCard2.Size = new Size(162, 82);
            picCard2.SizeMode = PictureBoxSizeMode.Zoom;
            picCard2.TabIndex = 0;
            picCard2.TabStop = false;

            lblCardName2.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblCardName2.ForeColor = Color.FromArgb(15, 23, 42);
            lblCardName2.Location = new Point(10, 98);
            lblCardName2.Name = "lblCardName2";
            lblCardName2.Size = new Size(162, 36);
            lblCardName2.TabIndex = 1;
            lblCardName2.Text = "Samsung Galaxy S24 Ultra";

            lblCardPrice2.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblCardPrice2.ForeColor = Color.FromArgb(37, 99, 235);
            lblCardPrice2.Location = new Point(10, 136);
            lblCardPrice2.Name = "lblCardPrice2";
            lblCardPrice2.Size = new Size(162, 20);
            lblCardPrice2.TabIndex = 2;
            lblCardPrice2.Text = "27.490.000 đ";

            lblCardStock2.Font = new Font("Segoe UI", 8.5F);
            lblCardStock2.ForeColor = Color.FromArgb(100, 116, 139);
            lblCardStock2.Location = new Point(10, 158);
            lblCardStock2.Name = "lblCardStock2";
            lblCardStock2.Size = new Size(162, 18);
            lblCardStock2.TabIndex = 3;
            lblCardStock2.Text = "Tồn kho: 12 máy";

            btnCardAdd2.BackColor = Color.FromArgb(30, 58, 95);
            btnCardAdd2.Cursor = Cursors.Hand;
            btnCardAdd2.FlatAppearance.BorderSize = 0;
            btnCardAdd2.FlatStyle = FlatStyle.Flat;
            btnCardAdd2.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnCardAdd2.ForeColor = Color.White;
            btnCardAdd2.Location = new Point(10, 182);
            btnCardAdd2.Name = "btnCardAdd2";
            btnCardAdd2.Size = new Size(162, 32);
            btnCardAdd2.TabIndex = 4;
            btnCardAdd2.Text = "+ Thêm vào giỏ";
            btnCardAdd2.UseVisualStyleBackColor = false;

            // Card 3
            pnlCard3.BackColor = Color.White;
            pnlCard3.BorderStyle = BorderStyle.FixedSingle;
            pnlCard3.Controls.Add(btnCardAdd3);
            pnlCard3.Controls.Add(lblCardStock3);
            pnlCard3.Controls.Add(lblCardPrice3);
            pnlCard3.Controls.Add(lblCardName3);
            pnlCard3.Controls.Add(picCard3);
            pnlCard3.Location = new Point(6, 242);
            pnlCard3.Margin = new Padding(0, 0, 8, 8);
            pnlCard3.Name = "pnlCard3";
            pnlCard3.Size = new Size(184, 226);
            pnlCard3.TabIndex = 2;

            picCard3.BackColor = Color.FromArgb(248, 250, 252);
            picCard3.Location = new Point(10, 10);
            picCard3.Name = "picCard3";
            picCard3.Size = new Size(162, 82);
            picCard3.SizeMode = PictureBoxSizeMode.Zoom;
            picCard3.TabIndex = 0;
            picCard3.TabStop = false;

            lblCardName3.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblCardName3.ForeColor = Color.FromArgb(15, 23, 42);
            lblCardName3.Location = new Point(10, 98);
            lblCardName3.Name = "lblCardName3";
            lblCardName3.Size = new Size(162, 36);
            lblCardName3.TabIndex = 1;
            lblCardName3.Text = "MacBook Pro 14 M3 Pro";

            lblCardPrice3.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblCardPrice3.ForeColor = Color.FromArgb(37, 99, 235);
            lblCardPrice3.Location = new Point(10, 136);
            lblCardPrice3.Name = "lblCardPrice3";
            lblCardPrice3.Size = new Size(162, 20);
            lblCardPrice3.TabIndex = 2;
            lblCardPrice3.Text = "48.990.000 đ";

            lblCardStock3.Font = new Font("Segoe UI", 8.5F);
            lblCardStock3.ForeColor = Color.FromArgb(100, 116, 139);
            lblCardStock3.Location = new Point(10, 158);
            lblCardStock3.Name = "lblCardStock3";
            lblCardStock3.Size = new Size(162, 18);
            lblCardStock3.TabIndex = 3;
            lblCardStock3.Text = "Tồn kho: 6 máy";

            btnCardAdd3.BackColor = Color.FromArgb(30, 58, 95);
            btnCardAdd3.Cursor = Cursors.Hand;
            btnCardAdd3.FlatAppearance.BorderSize = 0;
            btnCardAdd3.FlatStyle = FlatStyle.Flat;
            btnCardAdd3.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnCardAdd3.ForeColor = Color.White;
            btnCardAdd3.Location = new Point(10, 182);
            btnCardAdd3.Name = "btnCardAdd3";
            btnCardAdd3.Size = new Size(162, 32);
            btnCardAdd3.TabIndex = 4;
            btnCardAdd3.Text = "+ Thêm vào giỏ";
            btnCardAdd3.UseVisualStyleBackColor = false;

            // Card 4
            pnlCard4.BackColor = Color.White;
            pnlCard4.BorderStyle = BorderStyle.FixedSingle;
            pnlCard4.Controls.Add(btnCardAdd4);
            pnlCard4.Controls.Add(lblCardStock4);
            pnlCard4.Controls.Add(lblCardPrice4);
            pnlCard4.Controls.Add(lblCardName4);
            pnlCard4.Controls.Add(picCard4);
            pnlCard4.Location = new Point(198, 242);
            pnlCard4.Margin = new Padding(0, 0, 8, 8);
            pnlCard4.Name = "pnlCard4";
            pnlCard4.Size = new Size(184, 226);
            pnlCard4.TabIndex = 3;

            picCard4.BackColor = Color.FromArgb(248, 250, 252);
            picCard4.Location = new Point(10, 10);
            picCard4.Name = "picCard4";
            picCard4.Size = new Size(162, 82);
            picCard4.SizeMode = PictureBoxSizeMode.Zoom;
            picCard4.TabIndex = 0;
            picCard4.TabStop = false;

            lblCardName4.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblCardName4.ForeColor = Color.FromArgb(15, 23, 42);
            lblCardName4.Location = new Point(10, 98);
            lblCardName4.Name = "lblCardName4";
            lblCardName4.Size = new Size(162, 36);
            lblCardName4.TabIndex = 1;
            lblCardName4.Text = "MacBook Air M3 13\" 16GB";

            lblCardPrice4.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblCardPrice4.ForeColor = Color.FromArgb(37, 99, 235);
            lblCardPrice4.Location = new Point(10, 136);
            lblCardPrice4.Name = "lblCardPrice4";
            lblCardPrice4.Size = new Size(162, 20);
            lblCardPrice4.TabIndex = 2;
            lblCardPrice4.Text = "32.490.000 đ";

            lblCardStock4.Font = new Font("Segoe UI", 8.5F);
            lblCardStock4.ForeColor = Color.FromArgb(100, 116, 139);
            lblCardStock4.Location = new Point(10, 158);
            lblCardStock4.Name = "lblCardStock4";
            lblCardStock4.Size = new Size(162, 18);
            lblCardStock4.TabIndex = 3;
            lblCardStock4.Text = "Tồn kho: 2 máy";

            btnCardAdd4.BackColor = Color.FromArgb(30, 58, 95);
            btnCardAdd4.Cursor = Cursors.Hand;
            btnCardAdd4.FlatAppearance.BorderSize = 0;
            btnCardAdd4.FlatStyle = FlatStyle.Flat;
            btnCardAdd4.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnCardAdd4.ForeColor = Color.White;
            btnCardAdd4.Location = new Point(10, 182);
            btnCardAdd4.Name = "btnCardAdd4";
            btnCardAdd4.Size = new Size(162, 32);
            btnCardAdd4.TabIndex = 4;
            btnCardAdd4.Text = "+ Thêm vào giỏ";
            btnCardAdd4.UseVisualStyleBackColor = false;

            // Card 5
            pnlCard5.BackColor = Color.White;
            pnlCard5.BorderStyle = BorderStyle.FixedSingle;
            pnlCard5.Controls.Add(btnCardAdd5);
            pnlCard5.Controls.Add(lblCardStock5);
            pnlCard5.Controls.Add(lblCardPrice5);
            pnlCard5.Controls.Add(lblCardName5);
            pnlCard5.Controls.Add(picCard5);
            pnlCard5.Location = new Point(6, 476);
            pnlCard5.Margin = new Padding(0, 0, 8, 8);
            pnlCard5.Name = "pnlCard5";
            pnlCard5.Size = new Size(184, 226);
            pnlCard5.TabIndex = 4;

            picCard5.BackColor = Color.FromArgb(248, 250, 252);
            picCard5.Location = new Point(10, 10);
            picCard5.Name = "picCard5";
            picCard5.Size = new Size(162, 82);
            picCard5.SizeMode = PictureBoxSizeMode.Zoom;
            picCard5.TabIndex = 0;
            picCard5.TabStop = false;

            lblCardName5.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblCardName5.ForeColor = Color.FromArgb(15, 23, 42);
            lblCardName5.Location = new Point(10, 98);
            lblCardName5.Name = "lblCardName5";
            lblCardName5.Size = new Size(162, 36);
            lblCardName5.TabIndex = 1;
            lblCardName5.Text = "Dell XPS 13 9340 OLED";

            lblCardPrice5.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblCardPrice5.ForeColor = Color.FromArgb(37, 99, 235);
            lblCardPrice5.Location = new Point(10, 136);
            lblCardPrice5.Name = "lblCardPrice5";
            lblCardPrice5.Size = new Size(162, 20);
            lblCardPrice5.TabIndex = 2;
            lblCardPrice5.Text = "42.500.000 đ";

            lblCardStock5.Font = new Font("Segoe UI", 8.5F);
            lblCardStock5.ForeColor = Color.FromArgb(100, 116, 139);
            lblCardStock5.Location = new Point(10, 158);
            lblCardStock5.Name = "lblCardStock5";
            lblCardStock5.Size = new Size(162, 18);
            lblCardStock5.TabIndex = 3;
            lblCardStock5.Text = "Tồn kho: 2 máy";

            btnCardAdd5.BackColor = Color.FromArgb(30, 58, 95);
            btnCardAdd5.Cursor = Cursors.Hand;
            btnCardAdd5.FlatAppearance.BorderSize = 0;
            btnCardAdd5.FlatStyle = FlatStyle.Flat;
            btnCardAdd5.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnCardAdd5.ForeColor = Color.White;
            btnCardAdd5.Location = new Point(10, 182);
            btnCardAdd5.Name = "btnCardAdd5";
            btnCardAdd5.Size = new Size(162, 32);
            btnCardAdd5.TabIndex = 4;
            btnCardAdd5.Text = "+ Thêm vào giỏ";
            btnCardAdd5.UseVisualStyleBackColor = false;

            // Card 6
            pnlCard6.BackColor = Color.White;
            pnlCard6.BorderStyle = BorderStyle.FixedSingle;
            pnlCard6.Controls.Add(btnCardAdd6);
            pnlCard6.Controls.Add(lblCardStock6);
            pnlCard6.Controls.Add(lblCardPrice6);
            pnlCard6.Controls.Add(lblCardName6);
            pnlCard6.Controls.Add(picCard6);
            pnlCard6.Location = new Point(198, 476);
            pnlCard6.Margin = new Padding(0, 0, 8, 8);
            pnlCard6.Name = "pnlCard6";
            pnlCard6.Size = new Size(184, 226);
            pnlCard6.TabIndex = 5;

            picCard6.BackColor = Color.FromArgb(248, 250, 252);
            picCard6.Location = new Point(10, 10);
            picCard6.Name = "picCard6";
            picCard6.Size = new Size(162, 82);
            picCard6.SizeMode = PictureBoxSizeMode.Zoom;
            picCard6.TabIndex = 0;
            picCard6.TabStop = false;

            lblCardName6.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblCardName6.ForeColor = Color.FromArgb(15, 23, 42);
            lblCardName6.Location = new Point(10, 98);
            lblCardName6.Name = "lblCardName6";
            lblCardName6.Size = new Size(162, 36);
            lblCardName6.TabIndex = 1;
            lblCardName6.Text = "Xiaomi 14 Ultra 5G 512GB";

            lblCardPrice6.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblCardPrice6.ForeColor = Color.FromArgb(37, 99, 235);
            lblCardPrice6.Location = new Point(10, 136);
            lblCardPrice6.Name = "lblCardPrice6";
            lblCardPrice6.Size = new Size(162, 20);
            lblCardPrice6.TabIndex = 2;
            lblCardPrice6.Text = "24.990.000 đ";

            lblCardStock6.Font = new Font("Segoe UI", 8.5F);
            lblCardStock6.ForeColor = Color.FromArgb(100, 116, 139);
            lblCardStock6.Location = new Point(10, 158);
            lblCardStock6.Name = "lblCardStock6";
            lblCardStock6.Size = new Size(162, 18);
            lblCardStock6.TabIndex = 3;
            lblCardStock6.Text = "Tồn kho: 9 máy";

            btnCardAdd6.BackColor = Color.FromArgb(30, 58, 95);
            btnCardAdd6.Cursor = Cursors.Hand;
            btnCardAdd6.FlatAppearance.BorderSize = 0;
            btnCardAdd6.FlatStyle = FlatStyle.Flat;
            btnCardAdd6.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnCardAdd6.ForeColor = Color.White;
            btnCardAdd6.Location = new Point(10, 182);
            btnCardAdd6.Name = "btnCardAdd6";
            btnCardAdd6.Size = new Size(162, 32);
            btnCardAdd6.TabIndex = 4;
            btnCardAdd6.Text = "+ Thêm vào giỏ";
            btnCardAdd6.UseVisualStyleBackColor = false;

            // pnlCartArea
            pnlCartArea.BackColor = Color.White;
            pnlCartArea.BorderStyle = BorderStyle.FixedSingle;
            pnlCartArea.Controls.Add(dgvCart);
            pnlCartArea.Controls.Add(pnlCartControls);
            pnlCartArea.Controls.Add(pnlCartHeader);
            pnlCartArea.Dock = DockStyle.Fill;
            pnlCartArea.Location = new Point(452, 0);
            pnlCartArea.Margin = new Padding(0, 0, 10, 0);
            pnlCartArea.Name = "pnlCartArea";
            pnlCartArea.Padding = new Padding(12);
            pnlCartArea.Size = new Size(334, 644);
            pnlCartArea.TabIndex = 1;

            pnlCartHeader.BackColor = Color.White;
            pnlCartHeader.Controls.Add(lblCartCountBadge);
            pnlCartHeader.Controls.Add(lblCartTitle);
            pnlCartHeader.Dock = DockStyle.Top;
            pnlCartHeader.Location = new Point(12, 12);
            pnlCartHeader.Name = "pnlCartHeader";
            pnlCartHeader.Size = new Size(308, 32);
            pnlCartHeader.TabIndex = 0;

            lblCartTitle.AutoSize = true;
            lblCartTitle.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            lblCartTitle.ForeColor = Color.FromArgb(30, 58, 95);
            lblCartTitle.Location = new Point(0, 2);
            lblCartTitle.Name = "lblCartTitle";
            lblCartTitle.Size = new Size(87, 19);
            lblCartTitle.TabIndex = 0;
            lblCartTitle.Text = "GIỎ HÀNG";

            lblCartCountBadge.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblCartCountBadge.BackColor = Color.FromArgb(219, 234, 254);
            lblCartCountBadge.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblCartCountBadge.ForeColor = Color.FromArgb(29, 78, 216);
            lblCartCountBadge.Location = new Point(224, 2);
            lblCartCountBadge.Name = "lblCartCountBadge";
            lblCartCountBadge.Size = new Size(84, 22);
            lblCartCountBadge.TabIndex = 1;
            lblCartCountBadge.Text = "2 sản phẩm";
            lblCartCountBadge.TextAlign = ContentAlignment.MiddleCenter;

            pnlCartControls.BackColor = Color.FromArgb(248, 250, 252);
            pnlCartControls.Controls.Add(btnRemoveCartItem);
            pnlCartControls.Controls.Add(btnIncreaseQty);
            pnlCartControls.Controls.Add(txtSelectedQty);
            pnlCartControls.Controls.Add(btnDecreaseQty);
            pnlCartControls.Controls.Add(lblSelectedQtyLabel);
            pnlCartControls.Dock = DockStyle.Bottom;
            pnlCartControls.Location = new Point(12, 576);
            pnlCartControls.Name = "pnlCartControls";
            pnlCartControls.Size = new Size(308, 54);
            pnlCartControls.TabIndex = 2;

            lblSelectedQtyLabel.AutoSize = true;
            lblSelectedQtyLabel.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblSelectedQtyLabel.ForeColor = Color.FromArgb(71, 85, 105);
            lblSelectedQtyLabel.Location = new Point(8, 19);
            lblSelectedQtyLabel.Name = "lblSelectedQtyLabel";
            lblSelectedQtyLabel.Size = new Size(58, 15);
            lblSelectedQtyLabel.TabIndex = 0;
            lblSelectedQtyLabel.Text = "Số lượng:";

            btnDecreaseQty.BackColor = Color.FromArgb(226, 232, 240);
            btnDecreaseQty.Cursor = Cursors.Hand;
            btnDecreaseQty.FlatAppearance.BorderSize = 0;
            btnDecreaseQty.FlatStyle = FlatStyle.Flat;
            btnDecreaseQty.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnDecreaseQty.ForeColor = Color.FromArgb(15, 23, 42);
            btnDecreaseQty.Location = new Point(70, 10);
            btnDecreaseQty.Name = "btnDecreaseQty";
            btnDecreaseQty.Size = new Size(34, 34);
            btnDecreaseQty.TabIndex = 1;
            btnDecreaseQty.Text = "-";
            btnDecreaseQty.UseVisualStyleBackColor = false;

            txtSelectedQty.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            txtSelectedQty.Location = new Point(110, 14);
            txtSelectedQty.Name = "txtSelectedQty";
            txtSelectedQty.Size = new Size(42, 25);
            txtSelectedQty.TabIndex = 2;
            txtSelectedQty.Text = "1";
            txtSelectedQty.TextAlign = HorizontalAlignment.Center;

            btnIncreaseQty.BackColor = Color.FromArgb(37, 99, 235);
            btnIncreaseQty.Cursor = Cursors.Hand;
            btnIncreaseQty.FlatAppearance.BorderSize = 0;
            btnIncreaseQty.FlatStyle = FlatStyle.Flat;
            btnIncreaseQty.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnIncreaseQty.ForeColor = Color.White;
            btnIncreaseQty.Location = new Point(158, 10);
            btnIncreaseQty.Name = "btnIncreaseQty";
            btnIncreaseQty.Size = new Size(34, 34);
            btnIncreaseQty.TabIndex = 3;
            btnIncreaseQty.Text = "+";
            btnIncreaseQty.UseVisualStyleBackColor = false;

            btnRemoveCartItem.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnRemoveCartItem.BackColor = Color.FromArgb(220, 38, 38);
            btnRemoveCartItem.Cursor = Cursors.Hand;
            btnRemoveCartItem.FlatAppearance.BorderSize = 0;
            btnRemoveCartItem.FlatStyle = FlatStyle.Flat;
            btnRemoveCartItem.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            btnRemoveCartItem.ForeColor = Color.White;
            btnRemoveCartItem.Location = new Point(204, 10);
            btnRemoveCartItem.Name = "btnRemoveCartItem";
            btnRemoveCartItem.Size = new Size(96, 34);
            btnRemoveCartItem.TabIndex = 4;
            btnRemoveCartItem.Text = "Xóa sản phẩm";
            btnRemoveCartItem.UseVisualStyleBackColor = false;

            // dgvCart
            dgvCart.AllowUserToAddRows = false;
            dgvCart.AllowUserToDeleteRows = false;
            dgvCart.AllowUserToResizeRows = false;
            dgvAltCellStyle.BackColor = Color.FromArgb(248, 250, 252);
            dgvAltCellStyle.ForeColor = Color.FromArgb(15, 23, 42);
            dgvAltCellStyle.SelectionBackColor = Color.FromArgb(219, 234, 254);
            dgvAltCellStyle.SelectionForeColor = Color.FromArgb(15, 23, 42);
            dgvCart.AlternatingRowsDefaultCellStyle = dgvAltCellStyle;
            dgvCart.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCart.BackgroundColor = Color.White;
            dgvCart.BorderStyle = BorderStyle.None;
            dgvCart.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvCart.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgvHeaderStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dgvHeaderStyle.BackColor = Color.FromArgb(30, 58, 95);
            dgvHeaderStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            dgvHeaderStyle.ForeColor = Color.White;
            dgvHeaderStyle.Padding = new Padding(6, 0, 6, 0);
            dgvCart.ColumnHeadersDefaultCellStyle = dgvHeaderStyle;
            dgvCart.ColumnHeadersHeight = 38;
            dgvCart.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvCart.Columns.AddRange(new DataGridViewColumn[] { colCartProductName, colCartImei, colCartQty, colCartUnitPrice, colCartLineTotal });
            dgvCellStyle.BackColor = Color.White;
            dgvCellStyle.Font = new Font("Segoe UI", 9.5F);
            dgvCellStyle.ForeColor = Color.FromArgb(15, 23, 42);
            dgvCellStyle.Padding = new Padding(6, 0, 6, 0);
            dgvCellStyle.SelectionBackColor = Color.FromArgb(219, 234, 254);
            dgvCellStyle.SelectionForeColor = Color.FromArgb(15, 23, 42);
            dgvCart.DefaultCellStyle = dgvCellStyle;
            dgvCart.Dock = DockStyle.Fill;
            dgvCart.EnableHeadersVisualStyles = false;
            dgvCart.GridColor = Color.FromArgb(226, 232, 240);
            dgvCart.Location = new Point(12, 44);
            dgvCart.Name = "dgvCart";
            dgvCart.ReadOnly = true;
            dgvCart.RowHeadersVisible = false;
            dgvCart.RowTemplate.Height = 36;
            dgvCart.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCart.Size = new Size(308, 532);
            dgvCart.TabIndex = 1;

            colCenterStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colRightStyle.Alignment = DataGridViewContentAlignment.MiddleRight;

            colCartProductName.FillWeight = 110F;
            colCartProductName.HeaderText = "Sản phẩm";
            colCartProductName.Name = "colCartProductName";
            colCartProductName.ReadOnly = true;

            colCartImei.DefaultCellStyle = colCenterStyle;
            colCartImei.FillWeight = 95F;
            colCartImei.HeaderText = "IMEI/Serial";
            colCartImei.Name = "colCartImei";
            colCartImei.ReadOnly = true;

            colCartQty.DefaultCellStyle = colCenterStyle;
            colCartQty.FillWeight = 30F;
            colCartQty.HeaderText = "SL";
            colCartQty.Name = "colCartQty";
            colCartQty.ReadOnly = true;
            colCartQty.Visible = false;

            colCartUnitPrice.DefaultCellStyle = colRightStyle;
            colCartUnitPrice.FillWeight = 70F;
            colCartUnitPrice.HeaderText = "Đơn giá";
            colCartUnitPrice.Name = "colCartUnitPrice";
            colCartUnitPrice.ReadOnly = true;

            colCartLineTotal.DefaultCellStyle = colRightStyle;
            colCartLineTotal.FillWeight = 75F;
            colCartLineTotal.HeaderText = "Thành tiền";
            colCartLineTotal.Name = "colCartLineTotal";
            colCartLineTotal.ReadOnly = true;

            // pnlCheckoutArea
            pnlCheckoutArea.BackColor = Color.White;
            pnlCheckoutArea.BorderStyle = BorderStyle.FixedSingle;
            pnlCheckoutArea.Controls.Add(btnCancelOrder);
            pnlCheckoutArea.Controls.Add(btnPrintInvoice);
            pnlCheckoutArea.Controls.Add(btnPay);
            pnlCheckoutArea.Controls.Add(cboPaymentMethod);
            pnlCheckoutArea.Controls.Add(lblPaymentMethod);
            pnlCheckoutArea.Controls.Add(pnlTotalHighlight);
            pnlCheckoutArea.Controls.Add(txtDiscount);
            pnlCheckoutArea.Controls.Add(lblDiscount);
            pnlCheckoutArea.Controls.Add(lblSubTotalValue);
            pnlCheckoutArea.Controls.Add(lblSubTotalTitle);
            pnlCheckoutArea.Controls.Add(pnlDivider1);
            pnlCheckoutArea.Controls.Add(txtCustomerPhone);
            pnlCheckoutArea.Controls.Add(lblCustomerPhone);
            pnlCheckoutArea.Controls.Add(txtCustomerName);
            pnlCheckoutArea.Controls.Add(lblCustomerName);
            pnlCheckoutArea.Controls.Add(lblCheckoutTitle);
            pnlCheckoutArea.Dock = DockStyle.Fill;
            pnlCheckoutArea.Location = new Point(796, 0);
            pnlCheckoutArea.Margin = new Padding(0);
            pnlCheckoutArea.Name = "pnlCheckoutArea";
            pnlCheckoutArea.Padding = new Padding(14);
            pnlCheckoutArea.Size = new Size(282, 644);
            pnlCheckoutArea.TabIndex = 2;

            lblCheckoutTitle.AutoSize = true;
            lblCheckoutTitle.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            lblCheckoutTitle.ForeColor = Color.FromArgb(30, 58, 95);
            lblCheckoutTitle.Location = new Point(14, 16);
            lblCheckoutTitle.Name = "lblCheckoutTitle";
            lblCheckoutTitle.Size = new Size(110, 19);
            lblCheckoutTitle.TabIndex = 0;
            lblCheckoutTitle.Text = "THANH TOÁN";

            lblCustomerName.AutoSize = true;
            lblCustomerName.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblCustomerName.ForeColor = Color.FromArgb(71, 85, 105);
            lblCustomerName.Location = new Point(14, 60);
            lblCustomerName.Name = "lblCustomerName";
            lblCustomerName.Size = new Size(127, 15);
            lblCustomerName.TabIndex = 1;
            lblCustomerName.Text = "Thông tin khách hàng";

            txtCustomerName.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtCustomerName.Font = new Font("Segoe UI", 9.5F);
            txtCustomerName.Location = new Point(14, 80);
            txtCustomerName.Name = "txtCustomerName";
            txtCustomerName.PlaceholderText = "Nhập tên khách hàng...";
            txtCustomerName.Size = new Size(252, 24);
            txtCustomerName.TabIndex = 2;
            txtCustomerName.Text = "Nguyễn Minh Tuấn";

            lblCustomerPhone.AutoSize = true;
            lblCustomerPhone.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblCustomerPhone.ForeColor = Color.FromArgb(71, 85, 105);
            lblCustomerPhone.Location = new Point(14, 122);
            lblCustomerPhone.Name = "lblCustomerPhone";
            lblCustomerPhone.Size = new Size(78, 15);
            lblCustomerPhone.TabIndex = 3;
            lblCustomerPhone.Text = "Số điện thoại";

            txtCustomerPhone.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtCustomerPhone.Font = new Font("Segoe UI", 9.5F);
            txtCustomerPhone.Location = new Point(14, 142);
            txtCustomerPhone.Name = "txtCustomerPhone";
            txtCustomerPhone.PlaceholderText = "Nhập SĐT khách hàng...";
            txtCustomerPhone.Size = new Size(252, 24);
            txtCustomerPhone.TabIndex = 4;
            txtCustomerPhone.Text = "0909 123 456";

            pnlDivider1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlDivider1.BackColor = Color.FromArgb(226, 232, 240);
            pnlDivider1.Location = new Point(14, 184);
            pnlDivider1.Name = "pnlDivider1";
            pnlDivider1.Size = new Size(252, 1);
            pnlDivider1.TabIndex = 5;

            lblSubTotalTitle.AutoSize = true;
            lblSubTotalTitle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblSubTotalTitle.ForeColor = Color.FromArgb(71, 85, 105);
            lblSubTotalTitle.Location = new Point(14, 206);
            lblSubTotalTitle.Name = "lblSubTotalTitle";
            lblSubTotalTitle.Size = new Size(96, 15);
            lblSubTotalTitle.TabIndex = 6;
            lblSubTotalTitle.Text = "Tổng tiền hàng:";

            lblSubTotalValue.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblSubTotalValue.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            lblSubTotalValue.ForeColor = Color.FromArgb(15, 23, 42);
            lblSubTotalValue.Location = new Point(130, 204);
            lblSubTotalValue.Name = "lblSubTotalValue";
            lblSubTotalValue.Size = new Size(136, 22);
            lblSubTotalValue.TabIndex = 7;
            lblSubTotalValue.Text = "65.480.000 đ";
            lblSubTotalValue.TextAlign = ContentAlignment.MiddleRight;

            lblDiscount.AutoSize = true;
            lblDiscount.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblDiscount.ForeColor = Color.FromArgb(71, 85, 105);
            lblDiscount.Location = new Point(14, 246);
            lblDiscount.Name = "lblDiscount";
            lblDiscount.Size = new Size(92, 15);
            lblDiscount.TabIndex = 8;
            lblDiscount.Text = "Giảm giá (VNĐ)";

            txtDiscount.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtDiscount.Font = new Font("Segoe UI", 9.5F);
            txtDiscount.Location = new Point(14, 266);
            txtDiscount.Name = "txtDiscount";
            txtDiscount.Size = new Size(252, 24);
            txtDiscount.TabIndex = 9;
            txtDiscount.Text = "1.000.000";
            txtDiscount.TextAlign = HorizontalAlignment.Right;

            pnlTotalHighlight.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlTotalHighlight.BackColor = Color.FromArgb(239, 246, 255);
            pnlTotalHighlight.BorderStyle = BorderStyle.FixedSingle;
            pnlTotalHighlight.Controls.Add(lblGrandTotalValue);
            pnlTotalHighlight.Controls.Add(lblGrandTotalTitle);
            pnlTotalHighlight.Location = new Point(14, 308);
            pnlTotalHighlight.Name = "pnlTotalHighlight";
            pnlTotalHighlight.Padding = new Padding(12, 10, 12, 10);
            pnlTotalHighlight.Size = new Size(252, 78);
            pnlTotalHighlight.TabIndex = 10;

            lblGrandTotalTitle.Dock = DockStyle.Top;
            lblGrandTotalTitle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblGrandTotalTitle.ForeColor = Color.FromArgb(30, 58, 95);
            lblGrandTotalTitle.Location = new Point(12, 10);
            lblGrandTotalTitle.Name = "lblGrandTotalTitle";
            lblGrandTotalTitle.Size = new Size(226, 20);
            lblGrandTotalTitle.TabIndex = 0;
            lblGrandTotalTitle.Text = "TỔNG THANH TOÁN";

            lblGrandTotalValue.Dock = DockStyle.Bottom;
            lblGrandTotalValue.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblGrandTotalValue.ForeColor = Color.FromArgb(29, 78, 216);
            lblGrandTotalValue.Location = new Point(12, 34);
            lblGrandTotalValue.Name = "lblGrandTotalValue";
            lblGrandTotalValue.Size = new Size(226, 32);
            lblGrandTotalValue.TabIndex = 1;
            lblGrandTotalValue.Text = "64.480.000 đ";
            lblGrandTotalValue.TextAlign = ContentAlignment.MiddleRight;

            lblPaymentMethod.AutoSize = true;
            lblPaymentMethod.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblPaymentMethod.ForeColor = Color.FromArgb(71, 85, 105);
            lblPaymentMethod.Location = new Point(14, 404);
            lblPaymentMethod.Name = "lblPaymentMethod";
            lblPaymentMethod.Size = new Size(141, 15);
            lblPaymentMethod.TabIndex = 11;
            lblPaymentMethod.Text = "Phương thức thanh toán";

            cboPaymentMethod.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            cboPaymentMethod.DropDownStyle = ComboBoxStyle.DropDownList;
            cboPaymentMethod.Font = new Font("Segoe UI", 9.5F);
            cboPaymentMethod.FormattingEnabled = true;
            cboPaymentMethod.Items.AddRange(new object[] { "Tiền mặt", "Chuyển khoản QR", "Thẻ ngân hàng / POS", "Trả góp 0%" });
            cboPaymentMethod.Location = new Point(14, 424);
            cboPaymentMethod.Name = "cboPaymentMethod";
            cboPaymentMethod.Size = new Size(252, 24);
            cboPaymentMethod.TabIndex = 12;

            btnPay.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            btnPay.BackColor = Color.FromArgb(22, 163, 74);
            btnPay.Cursor = Cursors.Hand;
            btnPay.FlatAppearance.BorderSize = 0;
            btnPay.FlatStyle = FlatStyle.Flat;
            btnPay.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnPay.ForeColor = Color.White;
            btnPay.Location = new Point(14, 484);
            btnPay.Name = "btnPay";
            btnPay.Size = new Size(252, 46);
            btnPay.TabIndex = 13;
            btnPay.Text = "THANH TOÁN";
            btnPay.UseVisualStyleBackColor = false;

            btnPrintInvoice.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            btnPrintInvoice.BackColor = Color.FromArgb(30, 58, 95);
            btnPrintInvoice.Cursor = Cursors.Hand;
            btnPrintInvoice.FlatAppearance.BorderSize = 0;
            btnPrintInvoice.FlatStyle = FlatStyle.Flat;
            btnPrintInvoice.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnPrintInvoice.ForeColor = Color.White;
            btnPrintInvoice.Location = new Point(14, 540);
            btnPrintInvoice.Name = "btnPrintInvoice";
            btnPrintInvoice.Size = new Size(252, 40);
            btnPrintInvoice.TabIndex = 14;
            btnPrintInvoice.Text = "In hóa đơn";
            btnPrintInvoice.UseVisualStyleBackColor = false;

            btnCancelOrder.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            btnCancelOrder.BackColor = Color.White;
            btnCancelOrder.Cursor = Cursors.Hand;
            btnCancelOrder.FlatAppearance.BorderColor = Color.FromArgb(220, 38, 38);
            btnCancelOrder.FlatAppearance.BorderSize = 1;
            btnCancelOrder.FlatStyle = FlatStyle.Flat;
            btnCancelOrder.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnCancelOrder.ForeColor = Color.FromArgb(220, 38, 38);
            btnCancelOrder.Location = new Point(14, 588);
            btnCancelOrder.Name = "btnCancelOrder";
            btnCancelOrder.Size = new Size(252, 38);
            btnCancelOrder.TabIndex = 15;
            btnCancelOrder.Text = "Hủy đơn";
            btnCancelOrder.UseVisualStyleBackColor = false;

            // UcSalesOrder
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            // Events
            txtSearchProduct.TextChanged += TxtSearchProduct_TextChanged;
            cboDeviceType.SelectedIndexChanged += CboDeviceType_SelectedIndexChanged;
            btnCardAdd1.Click += BtnCardAdd_Click;
            btnCardAdd2.Click += BtnCardAdd_Click;
            btnCardAdd3.Click += BtnCardAdd_Click;
            btnCardAdd4.Click += BtnCardAdd_Click;
            btnCardAdd5.Click += BtnCardAdd_Click;
            btnCardAdd6.Click += BtnCardAdd_Click;
            dgvCart.SelectionChanged += DgvCart_SelectionChanged;
            dgvCart.KeyDown += DgvCart_KeyDown;
            btnIncreaseQty.Click += BtnIncreaseQty_Click;
            btnDecreaseQty.Click += BtnDecreaseQty_Click;
            btnRemoveCartItem.Click += BtnRemoveCartItem_Click;
            txtCustomerPhone.KeyPress += TxtCustomerPhone_KeyPress;
            txtDiscount.TextChanged += TxtDiscount_TextChanged;
            btnPay.Click += BtnPay_Click;
            btnPrintInvoice.Click += BtnPrintInvoice_Click;
            btnCancelOrder.Click += BtnCancelOrder_Click;
            VisibleChanged += UcSalesOrder_VisibleChanged;

            BackColor = Color.FromArgb(241, 245, 249);
            Controls.Add(tlpSalesRoot);
            Name = "UcSalesOrder";
            Size = new Size(1078, 644);
            tlpSalesRoot.ResumeLayout(false);
            pnlCatalogArea.ResumeLayout(false);
            flpProductCards.ResumeLayout(false);
            pnlCard1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)picCard1).EndInit();
            pnlCard2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)picCard2).EndInit();
            pnlCard3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)picCard3).EndInit();
            pnlCard4.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)picCard4).EndInit();
            pnlCard5.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)picCard5).EndInit();
            pnlCard6.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)picCard6).EndInit();
            pnlCatalogFilter.ResumeLayout(false);
            pnlCatalogFilter.PerformLayout();
            pnlCartArea.ResumeLayout(false);
            pnlCartControls.ResumeLayout(false);
            pnlCartControls.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCart).EndInit();
            pnlCartHeader.ResumeLayout(false);
            pnlCartHeader.PerformLayout();
            pnlCheckoutArea.ResumeLayout(false);
            pnlCheckoutArea.PerformLayout();
            pnlTotalHighlight.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tlpSalesRoot;
        private Panel pnlCatalogArea;
        private Label lblCatalogTitle;
        private Panel pnlCatalogFilter;
        private TextBox txtSearchProduct;
        private ComboBox cboDeviceType;
        private FlowLayoutPanel flpProductCards;
        private Panel pnlCard1;
        private PictureBox picCard1;
        private Label lblCardName1;
        private Label lblCardPrice1;
        private Label lblCardStock1;
        private Button btnCardAdd1;
        private Panel pnlCard2;
        private PictureBox picCard2;
        private Label lblCardName2;
        private Label lblCardPrice2;
        private Label lblCardStock2;
        private Button btnCardAdd2;
        private Panel pnlCard3;
        private PictureBox picCard3;
        private Label lblCardName3;
        private Label lblCardPrice3;
        private Label lblCardStock3;
        private Button btnCardAdd3;
        private Panel pnlCard4;
        private PictureBox picCard4;
        private Label lblCardName4;
        private Label lblCardPrice4;
        private Label lblCardStock4;
        private Button btnCardAdd4;
        private Panel pnlCard5;
        private PictureBox picCard5;
        private Label lblCardName5;
        private Label lblCardPrice5;
        private Label lblCardStock5;
        private Button btnCardAdd5;
        private Panel pnlCard6;
        private PictureBox picCard6;
        private Label lblCardName6;
        private Label lblCardPrice6;
        private Label lblCardStock6;
        private Button btnCardAdd6;
        private Panel pnlCartArea;
        private Panel pnlCartHeader;
        private Label lblCartTitle;
        private Label lblCartCountBadge;
        private DataGridView dgvCart;
        private DataGridViewTextBoxColumn colCartProductName;
        private DataGridViewTextBoxColumn colCartImei;
        private DataGridViewTextBoxColumn colCartQty;
        private DataGridViewTextBoxColumn colCartUnitPrice;
        private DataGridViewTextBoxColumn colCartLineTotal;
        private Panel pnlCartControls;
        private Label lblSelectedQtyLabel;
        private Button btnDecreaseQty;
        private TextBox txtSelectedQty;
        private Button btnIncreaseQty;
        private Button btnRemoveCartItem;
        private Panel pnlCheckoutArea;
        private Label lblCheckoutTitle;
        private Label lblCustomerName;
        private TextBox txtCustomerName;
        private Label lblCustomerPhone;
        private TextBox txtCustomerPhone;
        private Panel pnlDivider1;
        private Label lblSubTotalTitle;
        private Label lblSubTotalValue;
        private Label lblDiscount;
        private TextBox txtDiscount;
        private Panel pnlTotalHighlight;
        private Label lblGrandTotalTitle;
        private Label lblGrandTotalValue;
        private Label lblPaymentMethod;
        private ComboBox cboPaymentMethod;
        private Button btnPay;
        private Button btnPrintInvoice;
        private Button btnCancelOrder;
    }
}
