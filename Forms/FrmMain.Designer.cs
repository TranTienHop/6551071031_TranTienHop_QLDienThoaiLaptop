using _6551071031_TranTienHop_QLDienThoaiLaptop.UserControls;

namespace _6551071031_TranTienHop_QLDienThoaiLaptop.Forms
{
    partial class FrmMain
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

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            pnlSidebar = new Panel();
            pnlSidebarMenu = new Panel();
            btnNavEmployee = new Button();
            btnNavReport = new Button();
            btnNavCustomer = new Button();
            btnNavSales = new Button();
            btnNavStockIn = new Button();
            btnNavProduct = new Button();
            btnNavOverview = new Button();
            pnlSidebarBottom = new Panel();
            btnLogout = new Button();
            pnlSidebarDivider = new Panel();
            pnlSidebarLogo = new Panel();
            lblSidebarSub = new Label();
            lblSidebarBrand = new Label();
            picSidebarLogo = new PictureBox();
            pnlMainWrapper = new Panel();
            pnlContent = new Panel();
            ucDashboard = new UcDashboard();
            pnlHeader = new Panel();
            pnlHeaderLine = new Panel();
            pnlUserInfo = new Panel();
            lblUserRole = new Label();
            lblUserName = new Label();
            lblBreadcrumb = new Label();
            lblPageTitle = new Label();
            pnlSidebar.SuspendLayout();
            pnlSidebarMenu.SuspendLayout();
            pnlSidebarBottom.SuspendLayout();
            pnlSidebarLogo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picSidebarLogo).BeginInit();
            pnlMainWrapper.SuspendLayout();
            pnlContent.SuspendLayout();
            pnlHeader.SuspendLayout();
            pnlUserInfo.SuspendLayout();
            SuspendLayout();

            // pnlSidebar
            pnlSidebar.BackColor = Color.FromArgb(27, 54, 93);
            pnlSidebar.Controls.Add(pnlSidebarMenu);
            pnlSidebar.Controls.Add(pnlSidebarBottom);
            pnlSidebar.Controls.Add(pnlSidebarDivider);
            pnlSidebar.Controls.Add(pnlSidebarLogo);
            pnlSidebar.Dock = DockStyle.Left;
            pnlSidebar.Location = new Point(0, 0);
            pnlSidebar.Name = "pnlSidebar";
            pnlSidebar.Size = new Size(230, 740);
            pnlSidebar.TabIndex = 0;

            // pnlSidebarLogo
            pnlSidebarLogo.BackColor = Color.FromArgb(22, 44, 77);
            pnlSidebarLogo.Controls.Add(lblSidebarSub);
            pnlSidebarLogo.Controls.Add(lblSidebarBrand);
            pnlSidebarLogo.Controls.Add(picSidebarLogo);
            pnlSidebarLogo.Dock = DockStyle.Top;
            pnlSidebarLogo.Location = new Point(0, 0);
            pnlSidebarLogo.Name = "pnlSidebarLogo";
            pnlSidebarLogo.Size = new Size(230, 70);
            pnlSidebarLogo.TabIndex = 0;

            picSidebarLogo.BackColor = Color.FromArgb(37, 99, 235);
            picSidebarLogo.BorderStyle = BorderStyle.FixedSingle;
            picSidebarLogo.Location = new Point(14, 15);
            picSidebarLogo.Name = "picSidebarLogo";
            picSidebarLogo.Size = new Size(40, 40);
            picSidebarLogo.SizeMode = PictureBoxSizeMode.Zoom;
            picSidebarLogo.TabIndex = 0;
            picSidebarLogo.TabStop = false;

            lblSidebarBrand.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblSidebarBrand.ForeColor = Color.White;
            lblSidebarBrand.Location = new Point(62, 15);
            lblSidebarBrand.Name = "lblSidebarBrand";
            lblSidebarBrand.Size = new Size(158, 24);
            lblSidebarBrand.TabIndex = 1;
            lblSidebarBrand.Text = "TECHSTORE";

            lblSidebarSub.Font = new Font("Segoe UI", 8.5F);
            lblSidebarSub.ForeColor = Color.FromArgb(191, 219, 254);
            lblSidebarSub.Location = new Point(62, 39);
            lblSidebarSub.Name = "lblSidebarSub";
            lblSidebarSub.Size = new Size(158, 18);
            lblSidebarSub.TabIndex = 2;
            lblSidebarSub.Text = "Điện thoại & Laptop";

            // pnlSidebarDivider
            pnlSidebarDivider.BackColor = Color.FromArgb(45, 78, 125);
            pnlSidebarDivider.Dock = DockStyle.Top;
            pnlSidebarDivider.Location = new Point(0, 70);
            pnlSidebarDivider.Name = "pnlSidebarDivider";
            pnlSidebarDivider.Size = new Size(230, 1);
            pnlSidebarDivider.TabIndex = 1;

            // pnlSidebarMenu
            pnlSidebarMenu.BackColor = Color.FromArgb(27, 54, 93);
            pnlSidebarMenu.Controls.Add(btnNavEmployee);
            pnlSidebarMenu.Controls.Add(btnNavReport);
            pnlSidebarMenu.Controls.Add(btnNavCustomer);
            pnlSidebarMenu.Controls.Add(btnNavSales);
            pnlSidebarMenu.Controls.Add(btnNavStockIn);
            pnlSidebarMenu.Controls.Add(btnNavProduct);
            pnlSidebarMenu.Controls.Add(btnNavOverview);
            pnlSidebarMenu.Dock = DockStyle.Fill;
            pnlSidebarMenu.Location = new Point(0, 71);
            pnlSidebarMenu.Name = "pnlSidebarMenu";
            pnlSidebarMenu.Size = new Size(230, 603);
            pnlSidebarMenu.TabIndex = 3;

            btnNavOverview.BackColor = Color.FromArgb(37, 99, 235);
            btnNavOverview.Cursor = Cursors.Hand;
            btnNavOverview.FlatAppearance.BorderSize = 0;
            btnNavOverview.FlatStyle = FlatStyle.Flat;
            btnNavOverview.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnNavOverview.ForeColor = Color.White;
            btnNavOverview.Location = new Point(12, 18);
            btnNavOverview.Name = "btnNavOverview";
            btnNavOverview.Padding = new Padding(12, 0, 0, 0);
            btnNavOverview.Size = new Size(206, 42);
            btnNavOverview.TabIndex = 0;
            btnNavOverview.Text = "Tổng quan";
            btnNavOverview.TextAlign = ContentAlignment.MiddleLeft;
            btnNavOverview.UseVisualStyleBackColor = false;

            btnNavProduct.BackColor = Color.FromArgb(27, 54, 93);
            btnNavProduct.Cursor = Cursors.Hand;
            btnNavProduct.FlatAppearance.BorderSize = 0;
            btnNavProduct.FlatStyle = FlatStyle.Flat;
            btnNavProduct.Font = new Font("Segoe UI", 10F);
            btnNavProduct.ForeColor = Color.FromArgb(226, 232, 240);
            btnNavProduct.Location = new Point(12, 66);
            btnNavProduct.Name = "btnNavProduct";
            btnNavProduct.Padding = new Padding(12, 0, 0, 0);
            btnNavProduct.Size = new Size(206, 42);
            btnNavProduct.TabIndex = 1;
            btnNavProduct.Text = "Quản lý sản phẩm";
            btnNavProduct.TextAlign = ContentAlignment.MiddleLeft;
            btnNavProduct.UseVisualStyleBackColor = false;

            btnNavStockIn.BackColor = Color.FromArgb(27, 54, 93);
            btnNavStockIn.Cursor = Cursors.Hand;
            btnNavStockIn.FlatAppearance.BorderSize = 0;
            btnNavStockIn.FlatStyle = FlatStyle.Flat;
            btnNavStockIn.Font = new Font("Segoe UI", 10F);
            btnNavStockIn.ForeColor = Color.FromArgb(226, 232, 240);
            btnNavStockIn.Location = new Point(12, 114);
            btnNavStockIn.Name = "btnNavStockIn";
            btnNavStockIn.Padding = new Padding(12, 0, 0, 0);
            btnNavStockIn.Size = new Size(206, 42);
            btnNavStockIn.TabIndex = 2;
            btnNavStockIn.Text = "Quản lý nhập kho";
            btnNavStockIn.TextAlign = ContentAlignment.MiddleLeft;
            btnNavStockIn.UseVisualStyleBackColor = false;

            btnNavSales.BackColor = Color.FromArgb(27, 54, 93);
            btnNavSales.Cursor = Cursors.Hand;
            btnNavSales.FlatAppearance.BorderSize = 0;
            btnNavSales.FlatStyle = FlatStyle.Flat;
            btnNavSales.Font = new Font("Segoe UI", 10F);
            btnNavSales.ForeColor = Color.FromArgb(226, 232, 240);
            btnNavSales.Location = new Point(12, 162);
            btnNavSales.Name = "btnNavSales";
            btnNavSales.Padding = new Padding(12, 0, 0, 0);
            btnNavSales.Size = new Size(206, 42);
            btnNavSales.TabIndex = 3;
            btnNavSales.Text = "Bán hàng";
            btnNavSales.TextAlign = ContentAlignment.MiddleLeft;
            btnNavSales.UseVisualStyleBackColor = false;

            btnNavCustomer.BackColor = Color.FromArgb(27, 54, 93);
            btnNavCustomer.Cursor = Cursors.Hand;
            btnNavCustomer.FlatAppearance.BorderSize = 0;
            btnNavCustomer.FlatStyle = FlatStyle.Flat;
            btnNavCustomer.Font = new Font("Segoe UI", 10F);
            btnNavCustomer.ForeColor = Color.FromArgb(226, 232, 240);
            btnNavCustomer.Location = new Point(12, 210);
            btnNavCustomer.Name = "btnNavCustomer";
            btnNavCustomer.Padding = new Padding(12, 0, 0, 0);
            btnNavCustomer.Size = new Size(206, 42);
            btnNavCustomer.TabIndex = 4;
            btnNavCustomer.Text = "Quản lý khách hàng";
            btnNavCustomer.TextAlign = ContentAlignment.MiddleLeft;
            btnNavCustomer.UseVisualStyleBackColor = false;

            btnNavReport.BackColor = Color.FromArgb(27, 54, 93);
            btnNavReport.Cursor = Cursors.Hand;
            btnNavReport.FlatAppearance.BorderSize = 0;
            btnNavReport.FlatStyle = FlatStyle.Flat;
            btnNavReport.Font = new Font("Segoe UI", 10F);
            btnNavReport.ForeColor = Color.FromArgb(226, 232, 240);
            btnNavReport.Location = new Point(12, 258);
            btnNavReport.Name = "btnNavReport";
            btnNavReport.Padding = new Padding(12, 0, 0, 0);
            btnNavReport.Size = new Size(206, 42);
            btnNavReport.TabIndex = 5;
            btnNavReport.Text = "Thống kê báo cáo";
            btnNavReport.TextAlign = ContentAlignment.MiddleLeft;
            btnNavReport.UseVisualStyleBackColor = false;

            btnNavEmployee.BackColor = Color.FromArgb(27, 54, 93);
            btnNavEmployee.Cursor = Cursors.Hand;
            btnNavEmployee.FlatAppearance.BorderSize = 0;
            btnNavEmployee.FlatStyle = FlatStyle.Flat;
            btnNavEmployee.Font = new Font("Segoe UI", 10F);
            btnNavEmployee.ForeColor = Color.FromArgb(226, 232, 240);
            btnNavEmployee.Location = new Point(12, 306);
            btnNavEmployee.Name = "btnNavEmployee";
            btnNavEmployee.Padding = new Padding(12, 0, 0, 0);
            btnNavEmployee.Size = new Size(206, 42);
            btnNavEmployee.TabIndex = 6;
            btnNavEmployee.Text = "Quản lý nhân viên";
            btnNavEmployee.TextAlign = ContentAlignment.MiddleLeft;
            btnNavEmployee.UseVisualStyleBackColor = false;

            // pnlSidebarBottom
            pnlSidebarBottom.BackColor = Color.FromArgb(22, 44, 77);
            pnlSidebarBottom.Controls.Add(btnLogout);
            pnlSidebarBottom.Dock = DockStyle.Bottom;
            pnlSidebarBottom.Location = new Point(0, 674);
            pnlSidebarBottom.Name = "pnlSidebarBottom";
            pnlSidebarBottom.Padding = new Padding(12);
            pnlSidebarBottom.Size = new Size(230, 66);
            pnlSidebarBottom.TabIndex = 2;

            btnLogout.BackColor = Color.FromArgb(185, 28, 28);
            btnLogout.Cursor = Cursors.Hand;
            btnLogout.Dock = DockStyle.Fill;
            btnLogout.FlatAppearance.BorderSize = 0;
            btnLogout.FlatStyle = FlatStyle.Flat;
            btnLogout.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnLogout.ForeColor = Color.White;
            btnLogout.Location = new Point(12, 12);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(206, 42);
            btnLogout.TabIndex = 0;
            btnLogout.Text = "Đăng xuất";
            btnLogout.UseVisualStyleBackColor = false;

            // pnlMainWrapper
            pnlMainWrapper.BackColor = Color.FromArgb(240, 242, 245);
            pnlMainWrapper.Controls.Add(pnlContent);
            pnlMainWrapper.Controls.Add(pnlHeader);
            pnlMainWrapper.Dock = DockStyle.Fill;
            pnlMainWrapper.Location = new Point(230, 0);
            pnlMainWrapper.Name = "pnlMainWrapper";
            pnlMainWrapper.Size = new Size(1110, 740);
            pnlMainWrapper.TabIndex = 1;

            // pnlHeader
            pnlHeader.BackColor = Color.White;
            pnlHeader.Controls.Add(pnlHeaderLine);
            pnlHeader.Controls.Add(pnlUserInfo);
            pnlHeader.Controls.Add(lblBreadcrumb);
            pnlHeader.Controls.Add(lblPageTitle);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(1110, 64);
            pnlHeader.TabIndex = 0;

            lblPageTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblPageTitle.ForeColor = Color.FromArgb(27, 54, 93);
            lblPageTitle.Location = new Point(18, 10);
            lblPageTitle.Name = "lblPageTitle";
            lblPageTitle.Size = new Size(460, 26);
            lblPageTitle.TabIndex = 0;
            lblPageTitle.Text = "TỔNG QUAN HỆ THỐNG";

            lblBreadcrumb.Font = new Font("Segoe UI", 8.5F);
            lblBreadcrumb.ForeColor = Color.Gray;
            lblBreadcrumb.Location = new Point(20, 36);
            lblBreadcrumb.Name = "lblBreadcrumb";
            lblBreadcrumb.Size = new Size(420, 18);
            lblBreadcrumb.TabIndex = 1;
            lblBreadcrumb.Text = "Trang chủ / Tổng quan";

            pnlUserInfo.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            pnlUserInfo.BackColor = Color.FromArgb(248, 250, 252);
            pnlUserInfo.BorderStyle = BorderStyle.FixedSingle;
            pnlUserInfo.Controls.Add(lblUserRole);
            pnlUserInfo.Controls.Add(lblUserName);
            pnlUserInfo.Location = new Point(850, 10);
            pnlUserInfo.Name = "pnlUserInfo";
            pnlUserInfo.Size = new Size(242, 44);
            pnlUserInfo.TabIndex = 2;

            lblUserName.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblUserName.ForeColor = Color.FromArgb(27, 54, 93);
            lblUserName.Location = new Point(10, 4);
            lblUserName.Name = "lblUserName";
            lblUserName.Size = new Size(220, 18);
            lblUserName.TabIndex = 0;
            lblUserName.Text = "Nhân viên: Trần Tiến Hợp";

            lblUserRole.Font = new Font("Segoe UI", 8.5F);
            lblUserRole.ForeColor = Color.Gray;
            lblUserRole.Location = new Point(10, 22);
            lblUserRole.Name = "lblUserRole";
            lblUserRole.Size = new Size(220, 16);
            lblUserRole.TabIndex = 1;
            lblUserRole.Text = "Vai trò: Quản trị viên";

            pnlHeaderLine.BackColor = Color.FromArgb(226, 232, 240);
            pnlHeaderLine.Dock = DockStyle.Bottom;
            pnlHeaderLine.Location = new Point(0, 63);
            pnlHeaderLine.Name = "pnlHeaderLine";
            pnlHeaderLine.Size = new Size(1110, 1);
            pnlHeaderLine.TabIndex = 3;

            // pnlContent
            pnlContent.BackColor = Color.FromArgb(240, 242, 245);
            pnlContent.Controls.Add(ucDashboard);
            pnlContent.Dock = DockStyle.Fill;
            pnlContent.Location = new Point(0, 64);
            pnlContent.Name = "pnlContent";
            pnlContent.Padding = new Padding(16);
            pnlContent.Size = new Size(1110, 676);
            pnlContent.TabIndex = 1;

            // ucDashboard
            ucDashboard.BackColor = Color.FromArgb(240, 242, 245);
            ucDashboard.Dock = DockStyle.Fill;
            ucDashboard.Location = new Point(16, 16);
            ucDashboard.Name = "ucDashboard";
            ucDashboard.Size = new Size(1078, 644);
            ucDashboard.TabIndex = 0;

            // FrmMain
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(240, 242, 245);
            ClientSize = new Size(1340, 740);
            Controls.Add(pnlMainWrapper);
            Controls.Add(pnlSidebar);
            MinimumSize = new Size(1200, 680);
            Name = "FrmMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Phần mềm Quản lý Cửa hàng Điện thoại & Laptop";
            pnlSidebar.ResumeLayout(false);
            pnlSidebarMenu.ResumeLayout(false);
            pnlSidebarBottom.ResumeLayout(false);
            pnlSidebarLogo.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)picSidebarLogo).EndInit();
            pnlMainWrapper.ResumeLayout(false);
            pnlContent.ResumeLayout(false);
            pnlHeader.ResumeLayout(false);
            pnlUserInfo.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlSidebar;
        private Panel pnlSidebarLogo;
        private PictureBox picSidebarLogo;
        private Label lblSidebarBrand;
        private Label lblSidebarSub;
        private Panel pnlSidebarDivider;
        private Panel pnlSidebarBottom;
        private Button btnLogout;
        private Panel pnlSidebarMenu;
        private Button btnNavOverview;
        private Button btnNavProduct;
        private Button btnNavStockIn;
        private Button btnNavSales;
        private Button btnNavCustomer;
        private Button btnNavReport;
        private Button btnNavEmployee;
        private Panel pnlMainWrapper;
        private Panel pnlHeader;
        private Label lblPageTitle;
        private Label lblBreadcrumb;
        private Panel pnlUserInfo;
        private Label lblUserName;
        private Label lblUserRole;
        private Panel pnlHeaderLine;
        private Panel pnlContent;
        private UcDashboard ucDashboard;
    }
}
