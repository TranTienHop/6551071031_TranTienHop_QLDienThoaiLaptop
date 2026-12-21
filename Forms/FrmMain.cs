using _6551071031_TranTienHop_QLDienThoaiLaptop.UserControls;

namespace _6551071031_TranTienHop_QLDienThoaiLaptop.Forms
{
    public partial class FrmMain : Form
    {
        private static readonly Color NavActiveBackColor = Color.FromArgb(37, 99, 235);
        private static readonly Color NavNormalBackColor = Color.FromArgb(27, 54, 93);
        private static readonly Color NavHoverBackColor = Color.FromArgb(45, 78, 125);
        private static readonly Color NavNormalForeColor = Color.FromArgb(226, 232, 240);

        private readonly Dictionary<Button, (string Title, string Breadcrumb, Func<UserControl> Factory)> _pages = new();
        private readonly Dictionary<Button, UserControl> _loadedPages = new();
        private Button? _activeButton;

        public bool IsLoggedOut { get; private set; }

        public FrmMain()
        {
            InitializeComponent();
            RegisterEvents();
        }

        public FrmMain(string fullName, string role) : this()
        {
            lblUserName.Text = "Nhân viên: " + fullName;
            lblUserRole.Text = "Vai trò: " + role;
        }

        private void RegisterEvents()
        {
            _pages[btnNavOverview] = ("TỔNG QUAN HỆ THỐNG", "Trang chủ / Tổng quan", () => ucDashboard);
            _pages[btnNavProduct] = ("QUẢN LÝ SẢN PHẨM", "Trang chủ / Quản lý sản phẩm", () => new UcProductList());
            _pages[btnNavStockIn] = ("QUẢN LÝ NHẬP KHO", "Trang chủ / Quản lý nhập kho", () => new UcStockIn());
            _pages[btnNavSales] = ("BÁN HÀNG", "Trang chủ / Bán hàng", () => new UcSalesOrder());
            _pages[btnNavCustomer] = ("QUẢN LÝ KHÁCH HÀNG", "Trang chủ / Quản lý khách hàng", () => new UcCustomer());
            _pages[btnNavReport] = ("THỐNG KÊ BÁO CÁO", "Trang chủ / Thống kê báo cáo", () => new UcReport());
            _pages[btnNavEmployee] = ("QUẢN LÝ NHÂN VIÊN", "Trang chủ / Quản lý nhân viên", () => new UcEmployee());
            _loadedPages[btnNavOverview] = ucDashboard;
            _activeButton = btnNavOverview;

            foreach (var navButton in _pages.Keys.Append(btnNavEmployee))
            {
                navButton.Click += NavButton_Click;
                navButton.MouseEnter += NavButton_MouseEnter;
                navButton.MouseLeave += NavButton_MouseLeave;
            }

            btnLogout.Click += BtnLogout_Click;
            FormClosing += FrmMain_FormClosing;
        }

        private void NavButton_Click(object? sender, EventArgs e)
        {
            if (sender is not Button button || button == _activeButton)
            {
                return;
            }

            if (!_pages.TryGetValue(button, out var page))
            {
                MessageBox.Show("Chức năng \"" + button.Text + "\" đang được phát triển.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (!_loadedPages.TryGetValue(button, out var control))
            {
                control = page.Factory();
                control.Dock = DockStyle.Fill;
                _loadedPages[button] = control;
            }

            pnlContent.SuspendLayout();
            pnlContent.Controls.Clear();
            pnlContent.Controls.Add(control);
            pnlContent.ResumeLayout();

            lblPageTitle.Text = page.Title;
            lblBreadcrumb.Text = page.Breadcrumb;
            SetActiveButton(button);
        }

        private void SetActiveButton(Button button)
        {
            if (_activeButton != null)
            {
                _activeButton.BackColor = NavNormalBackColor;
                _activeButton.ForeColor = NavNormalForeColor;
                _activeButton.Font = new Font(_activeButton.Font, FontStyle.Regular);
            }

            button.BackColor = NavActiveBackColor;
            button.ForeColor = Color.White;
            button.Font = new Font(button.Font, FontStyle.Bold);
            _activeButton = button;
        }

        private void NavButton_MouseEnter(object? sender, EventArgs e)
        {
            if (sender is Button button && button != _activeButton)
            {
                button.BackColor = NavHoverBackColor;
            }
        }

        private void NavButton_MouseLeave(object? sender, EventArgs e)
        {
            if (sender is Button button && button != _activeButton)
            {
                button.BackColor = NavNormalBackColor;
            }
        }

        private void BtnLogout_Click(object? sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có chắc chắn muốn đăng xuất?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                IsLoggedOut = true;
                Close();
            }
        }

        private void FrmMain_FormClosing(object? sender, FormClosingEventArgs e)
        {
            if (IsLoggedOut || e.CloseReason != CloseReason.UserClosing)
            {
                return;
            }

            if (MessageBox.Show("Bạn có muốn thoát chương trình?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                e.Cancel = true;
            }
        }
    }
}
