namespace _6551071031_TranTienHop_QLDienThoaiLaptop.UserControls
{
    partial class UcDashboard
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
            DataGridViewCellStyle headerStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle altStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle totalColStyle = new DataGridViewCellStyle();
            DataGridViewCellStyle statusColStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle headerStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle altStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle qtyColStyle = new DataGridViewCellStyle();
            DataGridViewCellStyle statusColStyle2 = new DataGridViewCellStyle();

            tlpRoot = new TableLayoutPanel();
            tlpCards = new TableLayoutPanel();
            pnlCardProducts = new Panel();
            lblProductsTitle = new Label();
            lblProductsValue = new Label();
            lblProductsSub = new Label();
            pnlCardOrders = new Panel();
            lblOrdersTitle = new Label();
            lblOrdersValue = new Label();
            lblOrdersSub = new Label();
            pnlCardRevenue = new Panel();
            lblRevenueTitle = new Label();
            lblRevenueValue = new Label();
            lblRevenueSub = new Label();
            pnlCardLowStock = new Panel();
            lblLowStockTitle = new Label();
            lblLowStockValue = new Label();
            lblLowStockSub = new Label();
            tlpBody = new TableLayoutPanel();
            grpRevenueChart = new GroupBox();
            tlpRevenueBars = new TableLayoutPanel();
            lblDayMon = new Label();
            pgbMon = new ProgressBar();
            lblValMon = new Label();
            lblDayTue = new Label();
            pgbTue = new ProgressBar();
            lblValTue = new Label();
            lblDayWed = new Label();
            pgbWed = new ProgressBar();
            lblValWed = new Label();
            lblDayThu = new Label();
            pgbThu = new ProgressBar();
            lblValThu = new Label();
            lblDayFri = new Label();
            pgbFri = new ProgressBar();
            lblValFri = new Label();
            lblDaySat = new Label();
            pgbSat = new ProgressBar();
            lblValSat = new Label();
            lblDaySun = new Label();
            pgbSun = new ProgressBar();
            lblValSun = new Label();
            tlpRight = new TableLayoutPanel();
            grpRecentOrders = new GroupBox();
            dgvRecentOrders = new DataGridView();
            colOrderId = new DataGridViewTextBoxColumn();
            colCustomer = new DataGridViewTextBoxColumn();
            colOrderTotal = new DataGridViewTextBoxColumn();
            colOrderStatus = new DataGridViewTextBoxColumn();
            grpLowStock = new GroupBox();
            dgvLowStockProducts = new DataGridView();
            colLowId = new DataGridViewTextBoxColumn();
            colLowName = new DataGridViewTextBoxColumn();
            colLowQty = new DataGridViewTextBoxColumn();
            colLowStatus = new DataGridViewTextBoxColumn();

            tlpRoot.SuspendLayout();
            tlpCards.SuspendLayout();
            pnlCardProducts.SuspendLayout();
            pnlCardOrders.SuspendLayout();
            pnlCardRevenue.SuspendLayout();
            pnlCardLowStock.SuspendLayout();
            tlpBody.SuspendLayout();
            grpRevenueChart.SuspendLayout();
            tlpRevenueBars.SuspendLayout();
            tlpRight.SuspendLayout();
            grpRecentOrders.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvRecentOrders).BeginInit();
            grpLowStock.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvLowStockProducts).BeginInit();
            SuspendLayout();

            // tlpRoot
            tlpRoot.BackColor = Color.FromArgb(240, 242, 245);
            tlpRoot.ColumnCount = 1;
            tlpRoot.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpRoot.Controls.Add(tlpCards, 0, 0);
            tlpRoot.Controls.Add(tlpBody, 0, 1);
            tlpRoot.Dock = DockStyle.Fill;
            tlpRoot.Location = new Point(0, 0);
            tlpRoot.Name = "tlpRoot";
            tlpRoot.RowCount = 2;
            tlpRoot.RowStyles.Add(new RowStyle(SizeType.Absolute, 118F));
            tlpRoot.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpRoot.Size = new Size(1078, 644);
            tlpRoot.TabIndex = 0;

            // tlpCards
            tlpCards.ColumnCount = 4;
            tlpCards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpCards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpCards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpCards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpCards.Controls.Add(pnlCardProducts, 0, 0);
            tlpCards.Controls.Add(pnlCardOrders, 1, 0);
            tlpCards.Controls.Add(pnlCardRevenue, 2, 0);
            tlpCards.Controls.Add(pnlCardLowStock, 3, 0);
            tlpCards.Dock = DockStyle.Fill;
            tlpCards.Location = new Point(0, 0);
            tlpCards.Margin = new Padding(0, 0, 0, 10);
            tlpCards.Name = "tlpCards";
            tlpCards.RowCount = 1;
            tlpCards.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpCards.Size = new Size(1078, 108);
            tlpCards.TabIndex = 0;

            // pnlCardProducts
            pnlCardProducts.BackColor = Color.White;
            pnlCardProducts.BorderStyle = BorderStyle.FixedSingle;
            pnlCardProducts.Controls.Add(lblProductsSub);
            pnlCardProducts.Controls.Add(lblProductsValue);
            pnlCardProducts.Controls.Add(lblProductsTitle);
            pnlCardProducts.Dock = DockStyle.Fill;
            pnlCardProducts.Location = new Point(0, 0);
            pnlCardProducts.Margin = new Padding(0, 0, 10, 0);
            pnlCardProducts.Name = "pnlCardProducts";
            pnlCardProducts.Size = new Size(259, 108);
            pnlCardProducts.TabIndex = 0;

            lblProductsTitle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblProductsTitle.ForeColor = Color.FromArgb(27, 54, 93);
            lblProductsTitle.Location = new Point(14, 12);
            lblProductsTitle.Name = "lblProductsTitle";
            lblProductsTitle.Size = new Size(230, 20);
            lblProductsTitle.TabIndex = 0;
            lblProductsTitle.Text = "TỔNG SẢN PHẨM";

            lblProductsValue.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblProductsValue.ForeColor = Color.FromArgb(37, 99, 235);
            lblProductsValue.Location = new Point(14, 34);
            lblProductsValue.Name = "lblProductsValue";
            lblProductsValue.Size = new Size(230, 38);
            lblProductsValue.TabIndex = 1;
            lblProductsValue.Text = "1,248";

            lblProductsSub.Font = new Font("Segoe UI", 8.5F);
            lblProductsSub.ForeColor = Color.Gray;
            lblProductsSub.Location = new Point(14, 78);
            lblProductsSub.Name = "lblProductsSub";
            lblProductsSub.Size = new Size(230, 18);
            lblProductsSub.TabIndex = 2;
            lblProductsSub.Text = "Điện thoại: 782 | Laptop: 466";

            // pnlCardOrders
            pnlCardOrders.BackColor = Color.White;
            pnlCardOrders.BorderStyle = BorderStyle.FixedSingle;
            pnlCardOrders.Controls.Add(lblOrdersSub);
            pnlCardOrders.Controls.Add(lblOrdersValue);
            pnlCardOrders.Controls.Add(lblOrdersTitle);
            pnlCardOrders.Dock = DockStyle.Fill;
            pnlCardOrders.Location = new Point(269, 0);
            pnlCardOrders.Margin = new Padding(0, 0, 10, 0);
            pnlCardOrders.Name = "pnlCardOrders";
            pnlCardOrders.Size = new Size(259, 108);
            pnlCardOrders.TabIndex = 1;

            lblOrdersTitle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblOrdersTitle.ForeColor = Color.FromArgb(27, 54, 93);
            lblOrdersTitle.Location = new Point(14, 12);
            lblOrdersTitle.Name = "lblOrdersTitle";
            lblOrdersTitle.Size = new Size(230, 20);
            lblOrdersTitle.TabIndex = 0;
            lblOrdersTitle.Text = "SỐ ĐƠN HÀNG HÔM NAY";

            lblOrdersValue.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblOrdersValue.ForeColor = Color.FromArgb(2, 132, 199);
            lblOrdersValue.Location = new Point(14, 34);
            lblOrdersValue.Name = "lblOrdersValue";
            lblOrdersValue.Size = new Size(230, 38);
            lblOrdersValue.TabIndex = 1;
            lblOrdersValue.Text = "38";

            lblOrdersSub.Font = new Font("Segoe UI", 8.5F);
            lblOrdersSub.ForeColor = Color.Green;
            lblOrdersSub.Location = new Point(14, 78);
            lblOrdersSub.Name = "lblOrdersSub";
            lblOrdersSub.Size = new Size(230, 18);
            lblOrdersSub.TabIndex = 2;
            lblOrdersSub.Text = "+12% so với hôm qua";

            // pnlCardRevenue
            pnlCardRevenue.BackColor = Color.White;
            pnlCardRevenue.BorderStyle = BorderStyle.FixedSingle;
            pnlCardRevenue.Controls.Add(lblRevenueSub);
            pnlCardRevenue.Controls.Add(lblRevenueValue);
            pnlCardRevenue.Controls.Add(lblRevenueTitle);
            pnlCardRevenue.Dock = DockStyle.Fill;
            pnlCardRevenue.Location = new Point(538, 0);
            pnlCardRevenue.Margin = new Padding(0, 0, 10, 0);
            pnlCardRevenue.Name = "pnlCardRevenue";
            pnlCardRevenue.Size = new Size(259, 108);
            pnlCardRevenue.TabIndex = 2;

            lblRevenueTitle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblRevenueTitle.ForeColor = Color.FromArgb(27, 54, 93);
            lblRevenueTitle.Location = new Point(14, 12);
            lblRevenueTitle.Name = "lblRevenueTitle";
            lblRevenueTitle.Size = new Size(230, 20);
            lblRevenueTitle.TabIndex = 0;
            lblRevenueTitle.Text = "DOANH THU THÁNG";

            lblRevenueValue.Font = new Font("Segoe UI", 17F, FontStyle.Bold);
            lblRevenueValue.ForeColor = Color.FromArgb(22, 163, 74);
            lblRevenueValue.Location = new Point(14, 34);
            lblRevenueValue.Name = "lblRevenueValue";
            lblRevenueValue.Size = new Size(230, 38);
            lblRevenueValue.TabIndex = 1;
            lblRevenueValue.Text = "1.485.200.000 đ";

            lblRevenueSub.Font = new Font("Segoe UI", 8.5F);
            lblRevenueSub.ForeColor = Color.Gray;
            lblRevenueSub.Location = new Point(14, 78);
            lblRevenueSub.Name = "lblRevenueSub";
            lblRevenueSub.Size = new Size(230, 18);
            lblRevenueSub.TabIndex = 2;
            lblRevenueSub.Text = "Đạt 82% chỉ tiêu tháng";

            // pnlCardLowStock
            pnlCardLowStock.BackColor = Color.White;
            pnlCardLowStock.BorderStyle = BorderStyle.FixedSingle;
            pnlCardLowStock.Controls.Add(lblLowStockSub);
            pnlCardLowStock.Controls.Add(lblLowStockValue);
            pnlCardLowStock.Controls.Add(lblLowStockTitle);
            pnlCardLowStock.Dock = DockStyle.Fill;
            pnlCardLowStock.Location = new Point(807, 0);
            pnlCardLowStock.Margin = new Padding(0);
            pnlCardLowStock.Name = "pnlCardLowStock";
            pnlCardLowStock.Size = new Size(271, 108);
            pnlCardLowStock.TabIndex = 3;

            lblLowStockTitle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblLowStockTitle.ForeColor = Color.FromArgb(27, 54, 93);
            lblLowStockTitle.Location = new Point(14, 12);
            lblLowStockTitle.Name = "lblLowStockTitle";
            lblLowStockTitle.Size = new Size(242, 20);
            lblLowStockTitle.TabIndex = 0;
            lblLowStockTitle.Text = "SẢN PHẨM SẮP HẾT HÀNG";

            lblLowStockValue.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblLowStockValue.ForeColor = Color.FromArgb(217, 119, 6);
            lblLowStockValue.Location = new Point(14, 34);
            lblLowStockValue.Name = "lblLowStockValue";
            lblLowStockValue.Size = new Size(242, 38);
            lblLowStockValue.TabIndex = 1;
            lblLowStockValue.Text = "14";

            lblLowStockSub.Font = new Font("Segoe UI", 8.5F);
            lblLowStockSub.ForeColor = Color.FromArgb(217, 119, 6);
            lblLowStockSub.Location = new Point(14, 78);
            lblLowStockSub.Name = "lblLowStockSub";
            lblLowStockSub.Size = new Size(242, 18);
            lblLowStockSub.TabIndex = 2;
            lblLowStockSub.Text = "Số lượng tồn dưới 5 sản phẩm";

            // tlpBody
            tlpBody.ColumnCount = 2;
            tlpBody.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpBody.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpBody.Controls.Add(grpRevenueChart, 0, 0);
            tlpBody.Controls.Add(tlpRight, 1, 0);
            tlpBody.Dock = DockStyle.Fill;
            tlpBody.Location = new Point(0, 118);
            tlpBody.Margin = new Padding(0);
            tlpBody.Name = "tlpBody";
            tlpBody.RowCount = 1;
            tlpBody.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpBody.Size = new Size(1078, 526);
            tlpBody.TabIndex = 1;

            // grpRevenueChart
            grpRevenueChart.BackColor = Color.White;
            grpRevenueChart.Controls.Add(tlpRevenueBars);
            grpRevenueChart.Dock = DockStyle.Fill;
            grpRevenueChart.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            grpRevenueChart.ForeColor = Color.FromArgb(27, 54, 93);
            grpRevenueChart.Location = new Point(0, 4);
            grpRevenueChart.Margin = new Padding(0, 4, 10, 0);
            grpRevenueChart.Name = "grpRevenueChart";
            grpRevenueChart.Padding = new Padding(14);
            grpRevenueChart.Size = new Size(529, 522);
            grpRevenueChart.TabIndex = 0;
            grpRevenueChart.TabStop = false;
            grpRevenueChart.Text = "Biểu đồ doanh thu 7 ngày gần nhất (Triệu VNĐ)";

            // tlpRevenueBars (100% pure Toolbox Label + ProgressBar)
            tlpRevenueBars.ColumnCount = 3;
            tlpRevenueBars.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 90F));
            tlpRevenueBars.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpRevenueBars.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 85F));
            tlpRevenueBars.Controls.Add(lblDayMon, 0, 0);
            tlpRevenueBars.Controls.Add(pgbMon, 1, 0);
            tlpRevenueBars.Controls.Add(lblValMon, 2, 0);
            tlpRevenueBars.Controls.Add(lblDayTue, 0, 1);
            tlpRevenueBars.Controls.Add(pgbTue, 1, 1);
            tlpRevenueBars.Controls.Add(lblValTue, 2, 1);
            tlpRevenueBars.Controls.Add(lblDayWed, 0, 2);
            tlpRevenueBars.Controls.Add(pgbWed, 1, 2);
            tlpRevenueBars.Controls.Add(lblValWed, 2, 2);
            tlpRevenueBars.Controls.Add(lblDayThu, 0, 3);
            tlpRevenueBars.Controls.Add(pgbThu, 1, 3);
            tlpRevenueBars.Controls.Add(lblValThu, 2, 3);
            tlpRevenueBars.Controls.Add(lblDayFri, 0, 4);
            tlpRevenueBars.Controls.Add(pgbFri, 1, 4);
            tlpRevenueBars.Controls.Add(lblValFri, 2, 4);
            tlpRevenueBars.Controls.Add(lblDaySat, 0, 5);
            tlpRevenueBars.Controls.Add(pgbSat, 1, 5);
            tlpRevenueBars.Controls.Add(lblValSat, 2, 5);
            tlpRevenueBars.Controls.Add(lblDaySun, 0, 6);
            tlpRevenueBars.Controls.Add(pgbSun, 1, 6);
            tlpRevenueBars.Controls.Add(lblValSun, 2, 6);
            tlpRevenueBars.Dock = DockStyle.Fill;
            tlpRevenueBars.Location = new Point(14, 32);
            tlpRevenueBars.Name = "tlpRevenueBars";
            tlpRevenueBars.RowCount = 7;
            tlpRevenueBars.RowStyles.Add(new RowStyle(SizeType.Percent, 14.28571F));
            tlpRevenueBars.RowStyles.Add(new RowStyle(SizeType.Percent, 14.28571F));
            tlpRevenueBars.RowStyles.Add(new RowStyle(SizeType.Percent, 14.28571F));
            tlpRevenueBars.RowStyles.Add(new RowStyle(SizeType.Percent, 14.28571F));
            tlpRevenueBars.RowStyles.Add(new RowStyle(SizeType.Percent, 14.28571F));
            tlpRevenueBars.RowStyles.Add(new RowStyle(SizeType.Percent, 14.28571F));
            tlpRevenueBars.RowStyles.Add(new RowStyle(SizeType.Percent, 14.28574F));
            tlpRevenueBars.Size = new Size(501, 476);
            tlpRevenueBars.TabIndex = 0;

            lblDayMon.Dock = DockStyle.Fill;
            lblDayMon.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblDayMon.ForeColor = Color.FromArgb(51, 65, 85);
            lblDayMon.Name = "lblDayMon";
            lblDayMon.Text = "Thứ 2";
            lblDayMon.TextAlign = ContentAlignment.MiddleLeft;
            pgbMon.Dock = DockStyle.Fill;
            pgbMon.Margin = new Padding(6, 20, 6, 20);
            pgbMon.Name = "pgbMon";
            pgbMon.Style = ProgressBarStyle.Continuous;
            pgbMon.Value = 42;
            lblValMon.Dock = DockStyle.Fill;
            lblValMon.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblValMon.ForeColor = Color.FromArgb(27, 54, 93);
            lblValMon.Name = "lblValMon";
            lblValMon.Text = "42 triệu";
            lblValMon.TextAlign = ContentAlignment.MiddleRight;

            lblDayTue.Dock = DockStyle.Fill;
            lblDayTue.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblDayTue.ForeColor = Color.FromArgb(51, 65, 85);
            lblDayTue.Name = "lblDayTue";
            lblDayTue.Text = "Thứ 3";
            lblDayTue.TextAlign = ContentAlignment.MiddleLeft;
            pgbTue.Dock = DockStyle.Fill;
            pgbTue.Margin = new Padding(6, 20, 6, 20);
            pgbTue.Name = "pgbTue";
            pgbTue.Style = ProgressBarStyle.Continuous;
            pgbTue.Value = 58;
            lblValTue.Dock = DockStyle.Fill;
            lblValTue.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblValTue.ForeColor = Color.FromArgb(27, 54, 93);
            lblValTue.Name = "lblValTue";
            lblValTue.Text = "58 triệu";
            lblValTue.TextAlign = ContentAlignment.MiddleRight;

            lblDayWed.Dock = DockStyle.Fill;
            lblDayWed.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblDayWed.ForeColor = Color.FromArgb(51, 65, 85);
            lblDayWed.Name = "lblDayWed";
            lblDayWed.Text = "Thứ 4";
            lblDayWed.TextAlign = ContentAlignment.MiddleLeft;
            pgbWed.Dock = DockStyle.Fill;
            pgbWed.Margin = new Padding(6, 20, 6, 20);
            pgbWed.Name = "pgbWed";
            pgbWed.Style = ProgressBarStyle.Continuous;
            pgbWed.Value = 49;
            lblValWed.Dock = DockStyle.Fill;
            lblValWed.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblValWed.ForeColor = Color.FromArgb(27, 54, 93);
            lblValWed.Name = "lblValWed";
            lblValWed.Text = "49 triệu";
            lblValWed.TextAlign = ContentAlignment.MiddleRight;

            lblDayThu.Dock = DockStyle.Fill;
            lblDayThu.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblDayThu.ForeColor = Color.FromArgb(51, 65, 85);
            lblDayThu.Name = "lblDayThu";
            lblDayThu.Text = "Thứ 5";
            lblDayThu.TextAlign = ContentAlignment.MiddleLeft;
            pgbThu.Dock = DockStyle.Fill;
            pgbThu.Margin = new Padding(6, 20, 6, 20);
            pgbThu.Name = "pgbThu";
            pgbThu.Style = ProgressBarStyle.Continuous;
            pgbThu.Value = 67;
            lblValThu.Dock = DockStyle.Fill;
            lblValThu.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblValThu.ForeColor = Color.FromArgb(27, 54, 93);
            lblValThu.Name = "lblValThu";
            lblValThu.Text = "67 triệu";
            lblValThu.TextAlign = ContentAlignment.MiddleRight;

            lblDayFri.Dock = DockStyle.Fill;
            lblDayFri.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblDayFri.ForeColor = Color.FromArgb(51, 65, 85);
            lblDayFri.Name = "lblDayFri";
            lblDayFri.Text = "Thứ 6";
            lblDayFri.TextAlign = ContentAlignment.MiddleLeft;
            pgbFri.Dock = DockStyle.Fill;
            pgbFri.Margin = new Padding(6, 20, 6, 20);
            pgbFri.Name = "pgbFri";
            pgbFri.Style = ProgressBarStyle.Continuous;
            pgbFri.Value = 75;
            lblValFri.Dock = DockStyle.Fill;
            lblValFri.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblValFri.ForeColor = Color.FromArgb(27, 54, 93);
            lblValFri.Name = "lblValFri";
            lblValFri.Text = "75 triệu";
            lblValFri.TextAlign = ContentAlignment.MiddleRight;

            lblDaySat.Dock = DockStyle.Fill;
            lblDaySat.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblDaySat.ForeColor = Color.FromArgb(51, 65, 85);
            lblDaySat.Name = "lblDaySat";
            lblDaySat.Text = "Thứ 7";
            lblDaySat.TextAlign = ContentAlignment.MiddleLeft;
            pgbSat.Dock = DockStyle.Fill;
            pgbSat.Margin = new Padding(6, 20, 6, 20);
            pgbSat.Name = "pgbSat";
            pgbSat.Style = ProgressBarStyle.Continuous;
            pgbSat.Value = 92;
            lblValSat.Dock = DockStyle.Fill;
            lblValSat.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblValSat.ForeColor = Color.FromArgb(27, 54, 93);
            lblValSat.Name = "lblValSat";
            lblValSat.Text = "92 triệu";
            lblValSat.TextAlign = ContentAlignment.MiddleRight;

            lblDaySun.Dock = DockStyle.Fill;
            lblDaySun.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblDaySun.ForeColor = Color.FromArgb(51, 65, 85);
            lblDaySun.Name = "lblDaySun";
            lblDaySun.Text = "Chủ nhật";
            lblDaySun.TextAlign = ContentAlignment.MiddleLeft;
            pgbSun.Dock = DockStyle.Fill;
            pgbSun.Margin = new Padding(6, 20, 6, 20);
            pgbSun.Name = "pgbSun";
            pgbSun.Style = ProgressBarStyle.Continuous;
            pgbSun.Value = 84;
            lblValSun.Dock = DockStyle.Fill;
            lblValSun.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblValSun.ForeColor = Color.FromArgb(27, 54, 93);
            lblValSun.Name = "lblValSun";
            lblValSun.Text = "84 triệu";
            lblValSun.TextAlign = ContentAlignment.MiddleRight;

            // tlpRight
            tlpRight.ColumnCount = 1;
            tlpRight.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpRight.Controls.Add(grpRecentOrders, 0, 0);
            tlpRight.Controls.Add(grpLowStock, 0, 1);
            tlpRight.Dock = DockStyle.Fill;
            tlpRight.Location = new Point(539, 4);
            tlpRight.Margin = new Padding(0, 4, 0, 0);
            tlpRight.Name = "tlpRight";
            tlpRight.RowCount = 2;
            tlpRight.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tlpRight.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tlpRight.Size = new Size(539, 522);
            tlpRight.TabIndex = 1;

            // grpRecentOrders
            grpRecentOrders.BackColor = Color.White;
            grpRecentOrders.Controls.Add(dgvRecentOrders);
            grpRecentOrders.Dock = DockStyle.Fill;
            grpRecentOrders.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            grpRecentOrders.ForeColor = Color.FromArgb(27, 54, 93);
            grpRecentOrders.Location = new Point(0, 0);
            grpRecentOrders.Margin = new Padding(0, 0, 0, 6);
            grpRecentOrders.Name = "grpRecentOrders";
            grpRecentOrders.Padding = new Padding(10);
            grpRecentOrders.Size = new Size(539, 255);
            grpRecentOrders.TabIndex = 0;
            grpRecentOrders.TabStop = false;
            grpRecentOrders.Text = "Đơn hàng gần đây";

            dgvRecentOrders.AllowUserToAddRows = false;
            dgvRecentOrders.AllowUserToDeleteRows = false;
            dgvRecentOrders.AllowUserToResizeRows = false;
            altStyle1.BackColor = Color.FromArgb(248, 250, 252);
            dgvRecentOrders.AlternatingRowsDefaultCellStyle = altStyle1;
            dgvRecentOrders.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvRecentOrders.BackgroundColor = Color.White;
            dgvRecentOrders.BorderStyle = BorderStyle.FixedSingle;
            headerStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            headerStyle1.BackColor = Color.FromArgb(27, 54, 93);
            headerStyle1.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            headerStyle1.ForeColor = Color.White;
            dgvRecentOrders.ColumnHeadersDefaultCellStyle = headerStyle1;
            dgvRecentOrders.ColumnHeadersHeight = 34;
            dgvRecentOrders.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvRecentOrders.Columns.AddRange(new DataGridViewColumn[] { colOrderId, colCustomer, colOrderTotal, colOrderStatus });
            dgvRecentOrders.Dock = DockStyle.Fill;
            dgvRecentOrders.EnableHeadersVisualStyles = false;
            dgvRecentOrders.Font = new Font("Segoe UI", 9.5F);
            dgvRecentOrders.Location = new Point(10, 28);
            dgvRecentOrders.Name = "dgvRecentOrders";
            dgvRecentOrders.ReadOnly = true;
            dgvRecentOrders.RowHeadersVisible = false;
            dgvRecentOrders.RowTemplate.Height = 32;
            dgvRecentOrders.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvRecentOrders.Size = new Size(519, 217);
            dgvRecentOrders.TabIndex = 0;

            colOrderId.FillWeight = 85F;
            colOrderId.HeaderText = "Mã ĐH";
            colOrderId.Name = "colOrderId";
            colOrderId.ReadOnly = true;

            colCustomer.FillWeight = 120F;
            colCustomer.HeaderText = "Khách hàng";
            colCustomer.Name = "colCustomer";
            colCustomer.ReadOnly = true;

            totalColStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            colOrderTotal.DefaultCellStyle = totalColStyle;
            colOrderTotal.FillWeight = 95F;
            colOrderTotal.HeaderText = "Tổng tiền";
            colOrderTotal.Name = "colOrderTotal";
            colOrderTotal.ReadOnly = true;

            statusColStyle1.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colOrderStatus.DefaultCellStyle = statusColStyle1;
            colOrderStatus.FillWeight = 90F;
            colOrderStatus.HeaderText = "Trạng thái";
            colOrderStatus.Name = "colOrderStatus";
            colOrderStatus.ReadOnly = true;

            // grpLowStock
            grpLowStock.BackColor = Color.White;
            grpLowStock.Controls.Add(dgvLowStockProducts);
            grpLowStock.Dock = DockStyle.Fill;
            grpLowStock.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            grpLowStock.ForeColor = Color.FromArgb(27, 54, 93);
            grpLowStock.Location = new Point(0, 267);
            grpLowStock.Margin = new Padding(0, 6, 0, 0);
            grpLowStock.Name = "grpLowStock";
            grpLowStock.Padding = new Padding(10);
            grpLowStock.Size = new Size(539, 255);
            grpLowStock.TabIndex = 1;
            grpLowStock.TabStop = false;
            grpLowStock.Text = "Sản phẩm sắp hết hàng";

            dgvLowStockProducts.AllowUserToAddRows = false;
            dgvLowStockProducts.AllowUserToDeleteRows = false;
            dgvLowStockProducts.AllowUserToResizeRows = false;
            altStyle2.BackColor = Color.FromArgb(248, 250, 252);
            dgvLowStockProducts.AlternatingRowsDefaultCellStyle = altStyle2;
            dgvLowStockProducts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvLowStockProducts.BackgroundColor = Color.White;
            dgvLowStockProducts.BorderStyle = BorderStyle.FixedSingle;
            headerStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            headerStyle2.BackColor = Color.FromArgb(27, 54, 93);
            headerStyle2.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            headerStyle2.ForeColor = Color.White;
            dgvLowStockProducts.ColumnHeadersDefaultCellStyle = headerStyle2;
            dgvLowStockProducts.ColumnHeadersHeight = 34;
            dgvLowStockProducts.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvLowStockProducts.Columns.AddRange(new DataGridViewColumn[] { colLowId, colLowName, colLowQty, colLowStatus });
            dgvLowStockProducts.Dock = DockStyle.Fill;
            dgvLowStockProducts.EnableHeadersVisualStyles = false;
            dgvLowStockProducts.Font = new Font("Segoe UI", 9.5F);
            dgvLowStockProducts.Location = new Point(10, 28);
            dgvLowStockProducts.Name = "dgvLowStockProducts";
            dgvLowStockProducts.ReadOnly = true;
            dgvLowStockProducts.RowHeadersVisible = false;
            dgvLowStockProducts.RowTemplate.Height = 32;
            dgvLowStockProducts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvLowStockProducts.Size = new Size(519, 217);
            dgvLowStockProducts.TabIndex = 0;

            colLowId.FillWeight = 65F;
            colLowId.HeaderText = "Mã SP";
            colLowId.Name = "colLowId";
            colLowId.ReadOnly = true;

            colLowName.FillWeight = 160F;
            colLowName.HeaderText = "Tên sản phẩm";
            colLowName.Name = "colLowName";
            colLowName.ReadOnly = true;

            qtyColStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colLowQty.DefaultCellStyle = qtyColStyle;
            colLowQty.FillWeight = 55F;
            colLowQty.HeaderText = "Tồn";
            colLowQty.Name = "colLowQty";
            colLowQty.ReadOnly = true;

            statusColStyle2.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colLowStatus.DefaultCellStyle = statusColStyle2;
            colLowStatus.FillWeight = 80F;
            colLowStatus.HeaderText = "Trạng thái";
            colLowStatus.Name = "colLowStatus";
            colLowStatus.ReadOnly = true;

            // UcDashboard
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(240, 242, 245);
            Controls.Add(tlpRoot);
            Name = "UcDashboard";
            Size = new Size(1078, 644);
            tlpRoot.ResumeLayout(false);
            tlpCards.ResumeLayout(false);
            pnlCardProducts.ResumeLayout(false);
            pnlCardOrders.ResumeLayout(false);
            pnlCardRevenue.ResumeLayout(false);
            pnlCardLowStock.ResumeLayout(false);
            tlpBody.ResumeLayout(false);
            grpRevenueChart.ResumeLayout(false);
            tlpRevenueBars.ResumeLayout(false);
            tlpRight.ResumeLayout(false);
            grpRecentOrders.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvRecentOrders).EndInit();
            grpLowStock.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvLowStockProducts).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tlpRoot;
        private TableLayoutPanel tlpCards;
        private Panel pnlCardProducts;
        private Label lblProductsTitle;
        private Label lblProductsValue;
        private Label lblProductsSub;
        private Panel pnlCardOrders;
        private Label lblOrdersTitle;
        private Label lblOrdersValue;
        private Label lblOrdersSub;
        private Panel pnlCardRevenue;
        private Label lblRevenueTitle;
        private Label lblRevenueValue;
        private Label lblRevenueSub;
        private Panel pnlCardLowStock;
        private Label lblLowStockTitle;
        private Label lblLowStockValue;
        private Label lblLowStockSub;
        private TableLayoutPanel tlpBody;
        private GroupBox grpRevenueChart;
        private TableLayoutPanel tlpRevenueBars;
        private Label lblDayMon;
        private ProgressBar pgbMon;
        private Label lblValMon;
        private Label lblDayTue;
        private ProgressBar pgbTue;
        private Label lblValTue;
        private Label lblDayWed;
        private ProgressBar pgbWed;
        private Label lblValWed;
        private Label lblDayThu;
        private ProgressBar pgbThu;
        private Label lblValThu;
        private Label lblDayFri;
        private ProgressBar pgbFri;
        private Label lblValFri;
        private Label lblDaySat;
        private ProgressBar pgbSat;
        private Label lblValSat;
        private Label lblDaySun;
        private ProgressBar pgbSun;
        private Label lblValSun;
        private TableLayoutPanel tlpRight;
        private GroupBox grpRecentOrders;
        private DataGridView dgvRecentOrders;
        private DataGridViewTextBoxColumn colOrderId;
        private DataGridViewTextBoxColumn colCustomer;
        private DataGridViewTextBoxColumn colOrderTotal;
        private DataGridViewTextBoxColumn colOrderStatus;
        private GroupBox grpLowStock;
        private DataGridView dgvLowStockProducts;
        private DataGridViewTextBoxColumn colLowId;
        private DataGridViewTextBoxColumn colLowName;
        private DataGridViewTextBoxColumn colLowQty;
        private DataGridViewTextBoxColumn colLowStatus;
    }
}
