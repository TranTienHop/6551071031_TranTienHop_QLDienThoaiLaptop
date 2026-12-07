namespace _6551071031_TranTienHop_QLDienThoaiLaptop.Forms
{
    partial class FrmLogin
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
            pnlLeft = new Panel();
            lblIllustrationHint = new Label();
            picIllustration = new PictureBox();
            lblStoreSubtitle = new Label();
            lblStoreName = new Label();
            picLogo = new PictureBox();
            pnlRight = new Panel();
            grpLogin = new GroupBox();
            btnLogin = new Button();
            lblMessage = new Label();
            chkRememberMe = new CheckBox();
            txtPassword = new TextBox();
            lblPassword = new Label();
            txtUsername = new TextBox();
            lblUsername = new Label();
            lblSoftwareTitle = new Label();
            pnlLeft.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picIllustration).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picLogo).BeginInit();
            pnlRight.SuspendLayout();
            grpLogin.SuspendLayout();
            SuspendLayout();
            // 
            // pnlLeft
            // 
            pnlLeft.BackColor = Color.FromArgb(27, 54, 93);
            pnlLeft.Controls.Add(lblIllustrationHint);
            pnlLeft.Controls.Add(picIllustration);
            pnlLeft.Controls.Add(lblStoreSubtitle);
            pnlLeft.Controls.Add(lblStoreName);
            pnlLeft.Controls.Add(picLogo);
            pnlLeft.Dock = DockStyle.Left;
            pnlLeft.Location = new Point(0, 0);
            pnlLeft.Margin = new Padding(3, 4, 3, 4);
            pnlLeft.Name = "pnlLeft";
            pnlLeft.Size = new Size(423, 667);
            pnlLeft.TabIndex = 0;
            // 
            // lblIllustrationHint
            // 
            lblIllustrationHint.BackColor = Color.FromArgb(36, 68, 114);
            lblIllustrationHint.Font = new Font("Segoe UI", 9.5F, FontStyle.Italic);
            lblIllustrationHint.ForeColor = Color.FromArgb(219, 234, 254);
            lblIllustrationHint.Location = new Point(50, 285);
            lblIllustrationHint.Name = "lblIllustrationHint";
            lblIllustrationHint.Size = new Size(322, 72);
            lblIllustrationHint.TabIndex = 4;
            lblIllustrationHint.Text = "Hình minh họa\r\nĐiện thoại & Laptop";
            lblIllustrationHint.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // picIllustration
            // 
            picIllustration.BackColor = Color.FromArgb(36, 68, 114);
            picIllustration.BorderStyle = BorderStyle.FixedSingle;
            picIllustration.Location = new Point(32, 155);
            picIllustration.Margin = new Padding(3, 4, 3, 4);
            picIllustration.Name = "picIllustration";
            picIllustration.Size = new Size(359, 333);
            picIllustration.SizeMode = PictureBoxSizeMode.Zoom;
            picIllustration.TabIndex = 3;
            picIllustration.TabStop = false;
            // 
            // lblStoreSubtitle
            // 
            lblStoreSubtitle.Font = new Font("Segoe UI", 9.5F);
            lblStoreSubtitle.ForeColor = Color.FromArgb(191, 219, 254);
            lblStoreSubtitle.Location = new Point(110, 77);
            lblStoreSubtitle.Name = "lblStoreSubtitle";
            lblStoreSubtitle.Size = new Size(286, 29);
            lblStoreSubtitle.TabIndex = 2;
            lblStoreSubtitle.Text = "Cửa hàng Điện thoại & Laptop";
            // 
            // lblStoreName
            // 
            lblStoreName.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            lblStoreName.ForeColor = Color.White;
            lblStoreName.Location = new Point(110, 40);
            lblStoreName.Name = "lblStoreName";
            lblStoreName.Size = new Size(286, 37);
            lblStoreName.TabIndex = 1;
            lblStoreName.Text = "TECHSTORE";
            // 
            // picLogo
            // 
            picLogo.BackColor = Color.FromArgb(37, 99, 235);
            picLogo.BorderStyle = BorderStyle.FixedSingle;
            picLogo.Location = new Point(32, 37);
            picLogo.Margin = new Padding(3, 4, 3, 4);
            picLogo.Name = "picLogo";
            picLogo.Size = new Size(64, 74);
            picLogo.SizeMode = PictureBoxSizeMode.Zoom;
            picLogo.TabIndex = 0;
            picLogo.TabStop = false;
            // 
            // pnlRight
            // 
            pnlRight.BackColor = Color.White;
            pnlRight.Controls.Add(grpLogin);
            pnlRight.Controls.Add(lblSoftwareTitle);
            pnlRight.Dock = DockStyle.Fill;
            pnlRight.Location = new Point(423, 0);
            pnlRight.Margin = new Padding(3, 4, 3, 4);
            pnlRight.Name = "pnlRight";
            pnlRight.Size = new Size(560, 667);
            pnlRight.TabIndex = 1;
            // 
            // grpLogin
            // 
            grpLogin.Controls.Add(btnLogin);
            grpLogin.Controls.Add(lblMessage);
            grpLogin.Controls.Add(chkRememberMe);
            grpLogin.Controls.Add(txtPassword);
            grpLogin.Controls.Add(lblPassword);
            grpLogin.Controls.Add(txtUsername);
            grpLogin.Controls.Add(lblUsername);
            grpLogin.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            grpLogin.ForeColor = Color.FromArgb(27, 54, 93);
            grpLogin.Location = new Point(41, 131);
            grpLogin.Margin = new Padding(3, 4, 3, 4);
            grpLogin.Name = "grpLogin";
            grpLogin.Padding = new Padding(3, 4, 3, 4);
            grpLogin.Size = new Size(480, 491);
            grpLogin.TabIndex = 1;
            grpLogin.TabStop = false;
            grpLogin.Text = "Đăng nhập hệ thống";
            // 
            // btnLogin
            // 
            btnLogin.BackColor = Color.FromArgb(37, 99, 235);
            btnLogin.Cursor = Cursors.Hand;
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.FlatStyle = FlatStyle.Flat;
            btnLogin.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            btnLogin.ForeColor = Color.White;
            btnLogin.Location = new Point(30, 381);
            btnLogin.Margin = new Padding(3, 4, 3, 4);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(421, 59);
            btnLogin.TabIndex = 6;
            btnLogin.Text = "ĐĂNG NHẬP";
            btnLogin.UseVisualStyleBackColor = false;
            // 
            // lblMessage
            // 
            lblMessage.BackColor = Color.FromArgb(239, 246, 255);
            lblMessage.BorderStyle = BorderStyle.FixedSingle;
            lblMessage.Font = new Font("Segoe UI", 9F);
            lblMessage.ForeColor = Color.FromArgb(29, 78, 216);
            lblMessage.Location = new Point(30, 296);
            lblMessage.Name = "lblMessage";
            lblMessage.Size = new Size(420, 53);
            lblMessage.TabIndex = 5;
            lblMessage.Text = "Vui lòng nhập tài khoản để đăng nhập hệ thống.";
            lblMessage.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // chkRememberMe
            // 
            chkRememberMe.AutoSize = true;
            chkRememberMe.Font = new Font("Segoe UI", 9.5F);
            chkRememberMe.ForeColor = Color.FromArgb(51, 65, 85);
            chkRememberMe.Location = new Point(30, 243);
            chkRememberMe.Margin = new Padding(3, 4, 3, 4);
            chkRememberMe.Name = "chkRememberMe";
            chkRememberMe.Size = new Size(166, 25);
            chkRememberMe.TabIndex = 4;
            chkRememberMe.Text = "Ghi nhớ đăng nhập";
            chkRememberMe.UseVisualStyleBackColor = true;
            // 
            // txtPassword
            // 
            txtPassword.Font = new Font("Segoe UI", 10.5F);
            txtPassword.Location = new Point(30, 181);
            txtPassword.Margin = new Padding(3, 4, 3, 4);
            txtPassword.Name = "txtPassword";
            txtPassword.PasswordChar = '*';
            txtPassword.Size = new Size(420, 31);
            txtPassword.TabIndex = 3;
            // 
            // lblPassword
            // 
            lblPassword.AutoSize = true;
            lblPassword.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblPassword.ForeColor = Color.FromArgb(30, 41, 59);
            lblPassword.Location = new Point(30, 149);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(86, 21);
            lblPassword.TabIndex = 2;
            lblPassword.Text = "Mật khẩu:";
            // 
            // txtUsername
            // 
            txtUsername.Font = new Font("Segoe UI", 10.5F);
            txtUsername.Location = new Point(30, 88);
            txtUsername.Margin = new Padding(3, 4, 3, 4);
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new Size(420, 31);
            txtUsername.TabIndex = 1;
            // 
            // lblUsername
            // 
            lblUsername.AutoSize = true;
            lblUsername.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblUsername.ForeColor = Color.FromArgb(30, 41, 59);
            lblUsername.Location = new Point(30, 56);
            lblUsername.Name = "lblUsername";
            lblUsername.Size = new Size(127, 21);
            lblUsername.TabIndex = 0;
            lblUsername.Text = "Tên đăng nhập:";
            // 
            // lblSoftwareTitle
            // 
            lblSoftwareTitle.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblSoftwareTitle.ForeColor = Color.FromArgb(27, 54, 93);
            lblSoftwareTitle.Location = new Point(41, 40);
            lblSoftwareTitle.Name = "lblSoftwareTitle";
            lblSoftwareTitle.Size = new Size(480, 69);
            lblSoftwareTitle.TabIndex = 0;
            lblSoftwareTitle.Text = "PHẦN MỀM QUẢN LÝ\r\nCỬA HÀNG ĐIỆN THOẠI VÀ LAPTOP";
            lblSoftwareTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // FrmLogin
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(983, 667);
            Controls.Add(pnlRight);
            Controls.Add(pnlLeft);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(3, 4, 3, 4);
            MaximizeBox = false;
            Name = "FrmLogin";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Đăng nhập - Quản lý Cửa hàng Điện thoại & Laptop";
            pnlLeft.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)picIllustration).EndInit();
            ((System.ComponentModel.ISupportInitialize)picLogo).EndInit();
            pnlRight.ResumeLayout(false);
            grpLogin.ResumeLayout(false);
            grpLogin.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlLeft;
        private PictureBox picLogo;
        private Label lblStoreName;
        private Label lblStoreSubtitle;
        private PictureBox picIllustration;
        private Label lblIllustrationHint;
        private Panel pnlRight;
        private Label lblSoftwareTitle;
        private GroupBox grpLogin;
        private Label lblUsername;
        private TextBox txtUsername;
        private Label lblPassword;
        private TextBox txtPassword;
        private CheckBox chkRememberMe;
        private Label lblMessage;
        private Button btnLogin;
    }
}
