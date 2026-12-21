using _6551071031_TranTienHop_QLDienThoaiLaptop.Helpers;

namespace _6551071031_TranTienHop_QLDienThoaiLaptop.Forms
{
    public partial class FrmLogin : Form
    {
        private readonly CheckBox _chkShowPassword = new()
        {
            AutoSize = true,
            Font = new Font("Segoe UI", 9.5F),
            ForeColor = Color.FromArgb(51, 65, 85),
            Location = new Point(295, 243),
            Text = "Hiện mật khẩu",
            UseVisualStyleBackColor = true
        };

        private readonly Label _lblAccountHint = new()
        {
            Font = new Font("Segoe UI", 8.5F, FontStyle.Italic),
            ForeColor = Color.FromArgb(100, 116, 139),
            Location = new Point(30, 448),
            Size = new Size(420, 28),
            Text = "Tài khoản mẫu: admin / 123  |  nhanvien / 123",
            TextAlign = ContentAlignment.MiddleCenter
        };

        public FrmLogin()
        {
            InitializeComponent();
            grpLogin.Controls.Add(_chkShowPassword);
            grpLogin.Controls.Add(_lblAccountHint);
            LoadImages();
            RegisterEvents();
        }

        private void LoadImages()
        {
            var logo = ProductCatalog.LoadImage("mkproM4.png");
            if (logo != null)
            {
                picLogo.BackColor = Color.White;
                picLogo.Image = logo;
            }

            var illustration = ProductCatalog.LoadImage("ip16promax.png");
            if (illustration != null)
            {
                picIllustration.BackColor = Color.White;
                picIllustration.Image = illustration;
                lblIllustrationHint.Visible = false;
            }
        }

        private void RegisterEvents()
        {
            AcceptButton = btnLogin;
            Shown += (_, _) => txtUsername.Focus();
            btnLogin.Click += BtnLogin_Click;
            txtUsername.TextChanged += (_, _) => ResetMessage();
            txtPassword.TextChanged += (_, _) => ResetMessage();
            _chkShowPassword.CheckedChanged += (_, _) =>
                txtPassword.PasswordChar = _chkShowPassword.Checked ? '\0' : '*';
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

            var (account, authError) = EmployeeStore.Authenticate(username, password);
            if (account == null)
            {
                ShowError(authError ?? "Tên đăng nhập hoặc mật khẩu không đúng.");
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
