namespace _6551071031_TranTienHop_QLDienThoaiLaptop.UserControls
{
    partial class UcEmployee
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
            DataGridViewCellStyle headerStyle = new DataGridViewCellStyle();
            DataGridViewCellStyle rowStyle = new DataGridViewCellStyle();
            pnlToolbar = new Panel();
            btnRefresh = new Button();
            btnDeleteEmployee = new Button();
            btnEditEmployee = new Button();
            btnAddEmployee = new Button();
            cboRoleFilter = new ComboBox();
            lblRoleFilter = new Label();
            txtSearch = new TextBox();
            lblSearch = new Label();
            pnlGridContainer = new Panel();
            dgvEmployees = new DataGridView();
            colEmployeeId = new DataGridViewTextBoxColumn();
            colFullName = new DataGridViewTextBoxColumn();
            colUsername = new DataGridViewTextBoxColumn();
            colRole = new DataGridViewTextBoxColumn();
            colPhone = new DataGridViewTextBoxColumn();
            colEmail = new DataGridViewTextBoxColumn();
            colStatus = new DataGridViewTextBoxColumn();
            pnlToolbar.SuspendLayout();
            pnlGridContainer.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvEmployees).BeginInit();
            SuspendLayout();
            // 
            // pnlToolbar
            // 
            pnlToolbar.BackColor = Color.White;
            pnlToolbar.BorderStyle = BorderStyle.FixedSingle;
            pnlToolbar.Controls.Add(btnRefresh);
            pnlToolbar.Controls.Add(btnDeleteEmployee);
            pnlToolbar.Controls.Add(btnEditEmployee);
            pnlToolbar.Controls.Add(btnAddEmployee);
            pnlToolbar.Controls.Add(cboRoleFilter);
            pnlToolbar.Controls.Add(lblRoleFilter);
            pnlToolbar.Controls.Add(txtSearch);
            pnlToolbar.Controls.Add(lblSearch);
            pnlToolbar.Dock = DockStyle.Top;
            pnlToolbar.Location = new Point(16, 16);
            pnlToolbar.Name = "pnlToolbar";
            pnlToolbar.Size = new Size(928, 76);
            pnlToolbar.TabIndex = 0;
            // 
            // lblSearch
            // 
            lblSearch.AutoSize = true;
            lblSearch.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblSearch.ForeColor = Color.FromArgb(51, 65, 85);
            lblSearch.Location = new Point(16, 12);
            lblSearch.Name = "lblSearch";
            lblSearch.Size = new Size(138, 20);
            lblSearch.TabIndex = 0;
            lblSearch.Text = "Tìm kiếm nhân viên";
            // 
            // txtSearch
            // 
            txtSearch.Font = new Font("Segoe UI", 9.5F);
            txtSearch.Location = new Point(16, 36);
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "Mã NV, họ tên, tài khoản, SĐT...";
            txtSearch.Size = new Size(260, 29);
            txtSearch.TabIndex = 1;
            // 
            // lblRoleFilter
            // 
            lblRoleFilter.AutoSize = true;
            lblRoleFilter.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblRoleFilter.ForeColor = Color.FromArgb(51, 65, 85);
            lblRoleFilter.Location = new Point(292, 12);
            lblRoleFilter.Name = "lblRoleFilter";
            lblRoleFilter.Size = new Size(55, 20);
            lblRoleFilter.TabIndex = 2;
            lblRoleFilter.Text = "Vai trò";
            // 
            // cboRoleFilter
            // 
            cboRoleFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            cboRoleFilter.Font = new Font("Segoe UI", 9.5F);
            cboRoleFilter.FormattingEnabled = true;
            cboRoleFilter.Items.AddRange(new object[] { "Tất cả", "Quản trị viên", "Nhân viên bán hàng", "Nhân viên kho" });
            cboRoleFilter.Location = new Point(292, 36);
            cboRoleFilter.Name = "cboRoleFilter";
            cboRoleFilter.Size = new Size(180, 29);
            cboRoleFilter.TabIndex = 3;
            // 
            // btnAddEmployee
            // 
            btnAddEmployee.BackColor = Color.FromArgb(37, 99, 235);
            btnAddEmployee.Cursor = Cursors.Hand;
            btnAddEmployee.FlatAppearance.BorderSize = 0;
            btnAddEmployee.FlatStyle = FlatStyle.Flat;
            btnAddEmployee.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnAddEmployee.ForeColor = Color.White;
            btnAddEmployee.Location = new Point(512, 26);
            btnAddEmployee.Name = "btnAddEmployee";
            btnAddEmployee.Size = new Size(105, 36);
            btnAddEmployee.TabIndex = 4;
            btnAddEmployee.Text = "+ Thêm mới";
            btnAddEmployee.UseVisualStyleBackColor = false;
            // 
            // btnEditEmployee
            // 
            btnEditEmployee.BackColor = Color.FromArgb(245, 158, 11);
            btnEditEmployee.Cursor = Cursors.Hand;
            btnEditEmployee.FlatAppearance.BorderSize = 0;
            btnEditEmployee.FlatStyle = FlatStyle.Flat;
            btnEditEmployee.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnEditEmployee.ForeColor = Color.White;
            btnEditEmployee.Location = new Point(625, 26);
            btnEditEmployee.Name = "btnEditEmployee";
            btnEditEmployee.Size = new Size(92, 36);
            btnEditEmployee.TabIndex = 5;
            btnEditEmployee.Text = "Sửa";
            btnEditEmployee.UseVisualStyleBackColor = false;
            // 
            // btnDeleteEmployee
            // 
            btnDeleteEmployee.BackColor = Color.FromArgb(220, 38, 38);
            btnDeleteEmployee.Cursor = Cursors.Hand;
            btnDeleteEmployee.FlatAppearance.BorderSize = 0;
            btnDeleteEmployee.FlatStyle = FlatStyle.Flat;
            btnDeleteEmployee.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnDeleteEmployee.ForeColor = Color.White;
            btnDeleteEmployee.Location = new Point(725, 26);
            btnDeleteEmployee.Name = "btnDeleteEmployee";
            btnDeleteEmployee.Size = new Size(92, 36);
            btnDeleteEmployee.TabIndex = 6;
            btnDeleteEmployee.Text = "Xóa";
            btnDeleteEmployee.UseVisualStyleBackColor = false;
            // 
            // btnRefresh
            // 
            btnRefresh.BackColor = Color.FromArgb(100, 116, 139);
            btnRefresh.Cursor = Cursors.Hand;
            btnRefresh.FlatAppearance.BorderSize = 0;
            btnRefresh.FlatStyle = FlatStyle.Flat;
            btnRefresh.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnRefresh.ForeColor = Color.White;
            btnRefresh.Location = new Point(825, 26);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(88, 36);
            btnRefresh.TabIndex = 7;
            btnRefresh.Text = "Làm mới";
            btnRefresh.UseVisualStyleBackColor = false;
            // 
            // pnlGridContainer
            // 
            pnlGridContainer.BackColor = Color.White;
            pnlGridContainer.BorderStyle = BorderStyle.FixedSingle;
            pnlGridContainer.Controls.Add(dgvEmployees);
            pnlGridContainer.Dock = DockStyle.Fill;
            pnlGridContainer.Location = new Point(16, 92);
            pnlGridContainer.Name = "pnlGridContainer";
            pnlGridContainer.Padding = new Padding(10);
            pnlGridContainer.Size = new Size(928, 532);
            pnlGridContainer.TabIndex = 1;
            // 
            // dgvEmployees
            // 
            dgvEmployees.AllowUserToAddRows = false;
            dgvEmployees.AllowUserToDeleteRows = false;
            dgvEmployees.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvEmployees.BackgroundColor = Color.White;
            dgvEmployees.BorderStyle = BorderStyle.None;
            dgvEmployees.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            headerStyle.BackColor = Color.FromArgb(27, 54, 93);
            headerStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            headerStyle.ForeColor = Color.White;
            headerStyle.Padding = new Padding(6, 8, 6, 8);
            dgvEmployees.ColumnHeadersDefaultCellStyle = headerStyle;
            dgvEmployees.ColumnHeadersHeight = 40;
            dgvEmployees.Columns.AddRange(new DataGridViewColumn[]
            {
                colEmployeeId,
                colFullName,
                colUsername,
                colRole,
                colPhone,
                colEmail,
                colStatus
            });
            rowStyle.BackColor = Color.White;
            rowStyle.Font = new Font("Segoe UI", 9.5F);
            rowStyle.ForeColor = Color.FromArgb(30, 41, 59);
            rowStyle.Padding = new Padding(4);
            rowStyle.SelectionBackColor = Color.FromArgb(219, 234, 254);
            rowStyle.SelectionForeColor = Color.FromArgb(15, 23, 42);
            dgvEmployees.DefaultCellStyle = rowStyle;
            dgvEmployees.Dock = DockStyle.Fill;
            dgvEmployees.EnableHeadersVisualStyles = false;
            dgvEmployees.GridColor = Color.FromArgb(226, 232, 240);
            dgvEmployees.Location = new Point(10, 10);
            dgvEmployees.MultiSelect = false;
            dgvEmployees.Name = "dgvEmployees";
            dgvEmployees.ReadOnly = true;
            dgvEmployees.RowHeadersVisible = false;
            dgvEmployees.RowTemplate.Height = 36;
            dgvEmployees.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvEmployees.Size = new Size(906, 510);
            dgvEmployees.TabIndex = 0;
            // 
            // Columns
            // 
            colEmployeeId.FillWeight = 65F;
            colEmployeeId.HeaderText = "Mã NV";
            colEmployeeId.Name = "colEmployeeId";
            colEmployeeId.ReadOnly = true;

            colFullName.FillWeight = 135F;
            colFullName.HeaderText = "Họ và tên";
            colFullName.Name = "colFullName";
            colFullName.ReadOnly = true;

            colUsername.FillWeight = 95F;
            colUsername.HeaderText = "Tài khoản";
            colUsername.Name = "colUsername";
            colUsername.ReadOnly = true;

            colRole.FillWeight = 120F;
            colRole.HeaderText = "Vai trò";
            colRole.Name = "colRole";
            colRole.ReadOnly = true;

            colPhone.FillWeight = 95F;
            colPhone.HeaderText = "Số điện thoại";
            colPhone.Name = "colPhone";
            colPhone.ReadOnly = true;

            colEmail.FillWeight = 135F;
            colEmail.HeaderText = "Email";
            colEmail.Name = "colEmail";
            colEmail.ReadOnly = true;

            colStatus.FillWeight = 95F;
            colStatus.HeaderText = "Trạng thái";
            colStatus.Name = "colStatus";
            colStatus.ReadOnly = true;
            // 
            // UcEmployee
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(241, 245, 249);
            Controls.Add(pnlGridContainer);
            Controls.Add(pnlToolbar);
            Name = "UcEmployee";
            Padding = new Padding(16);
            Size = new Size(960, 640);
            pnlToolbar.ResumeLayout(false);
            pnlToolbar.PerformLayout();
            pnlGridContainer.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvEmployees).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlToolbar;
        private Label lblSearch;
        private TextBox txtSearch;
        private Label lblRoleFilter;
        private ComboBox cboRoleFilter;
        private Button btnAddEmployee;
        private Button btnEditEmployee;
        private Button btnDeleteEmployee;
        private Button btnRefresh;
        private Panel pnlGridContainer;
        private DataGridView dgvEmployees;
        private DataGridViewTextBoxColumn colEmployeeId;
        private DataGridViewTextBoxColumn colFullName;
        private DataGridViewTextBoxColumn colUsername;
        private DataGridViewTextBoxColumn colRole;
        private DataGridViewTextBoxColumn colPhone;
        private DataGridViewTextBoxColumn colEmail;
        private DataGridViewTextBoxColumn colStatus;
    }
}
