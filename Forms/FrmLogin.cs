namespace _6551071031_TranTienHop_QLDienThoaiLaptop.Forms
{
    public partial class FrmLogin : Form
    {
        private static readonly Dictionary<string, (string Password, string FullName, string Role)> Accounts = new(StringComparer.OrdinalIgnoreCase)
        {
            ["admin"] = ("123", "Trần Tiến Hợp", "Quản trị viên"),
            ["nhanvien"] = ("123", "Nguyễn Văn An", "Nhân viên bán hàng")
        };

        public FrmLogin()
        {
            InitializeComponent();
            RegisterEvents();
        }

        private void RegisterEvents()
        {
            AcceptButton = btnLogin;
            Shown += (_, _) => txtUsername.Focus();
            btnLogin.Click += BtnLogin_Click;
            txtUsername.TextChanged += (_, _) => ResetMessage();
            txtPassword.TextChanged += (_, _) => ResetMessage();
        }

        private void BtnLogin_Click(object? sender, EventArgs e)
        {
            var username = txtUsername.Text.Trim();
            var password = txtPassword.Text;

            if (string.IsNullOrEmpty(username))
            {
                ShowError("Vui lòng nhập tên đăng nhập.");
                txtUsername.Focus();
                return;
            }

            if (string.IsNullOrEmpty(password))
            {
                ShowError("Vui lòng nhập mật khẩu.");
                txtPassword.Focus();
                return;
            }

            if (!Accounts.TryGetValue(username, out var account) || account.Password != password)
            {
                ShowError("Tên đăng nhập hoặc mật khẩu không đúng.");
                txtPassword.SelectAll();
                txtPassword.Focus();
                return;
            }

            Hide();
            using (var frmMain = new FrmMain(account.FullName, account.Role))
            {
                frmMain.ShowDialog();
                if (!frmMain.IsLoggedOut)
                {
                    Close();
                    return;
                }
            }

            txtPassword.Clear();
            if (!chkRememberMe.Checked)
            {
                txtUsername.Clear();
            }
            ResetMessage();
            Show();
            (chkRememberMe.Checked ? txtPassword : txtUsername).Focus();
        }

        private void ShowError(string message)
        {
            lblMessage.BackColor = Color.FromArgb(254, 242, 242);
            lblMessage.ForeColor = Color.FromArgb(185, 28, 28);
            lblMessage.Text = message;
        }

        private void ResetMessage()
        {
            lblMessage.BackColor = Color.FromArgb(239, 246, 255);
            lblMessage.ForeColor = Color.FromArgb(29, 78, 216);
            lblMessage.Text = "Vui lòng nhập tài khoản để đăng nhập hệ thống.";
        }
    }
}
