using _6551071031_TranTienHop_QLDienThoaiLaptop.Helpers;

namespace _6551071031_TranTienHop_QLDienThoaiLaptop.UserControls
{
    public partial class UcEmployee : UserControl
    {
        public UcEmployee()
        {
            InitializeComponent();
            cboRoleFilter.SelectedIndex = 0;
            LoadEmployees();
            RegisterEvents();
        }

        private void RegisterEvents()
        {
            btnAddEmployee.Click += BtnAddEmployee_Click;
            btnEditEmployee.Click += BtnEditEmployee_Click;
            btnDeleteEmployee.Click += BtnDeleteEmployee_Click;
            btnRefresh.Click += BtnRefresh_Click;
            dgvEmployees.CellDoubleClick += (_, e) => { if (e.RowIndex >= 0) EditSelected(); };
            dgvEmployees.KeyDown += DgvEmployees_KeyDown;
            txtSearch.TextChanged += (_, _) => ApplyFilter();
            cboRoleFilter.SelectedIndexChanged += (_, _) => ApplyFilter();
        }

        private void LoadEmployees()
        {
            dgvEmployees.Rows.Clear();
            foreach (var emp in EmployeeStore.GetAll())
            {
                dgvEmployees.Rows.Add(
                    emp.Id,
                    emp.FullName,
                    emp.Username,
                    emp.Role,
                    emp.Phone,
                    emp.Email,
                    emp.StatusText);
            }
            ApplyFilter();
        }

        private void ApplyFilter()
        {
            var keyword = txtSearch.Text.Trim();
            var role = cboRoleFilter.SelectedIndex > 0 ? cboRoleFilter.Text : null;

            dgvEmployees.CurrentCell = null;
            foreach (DataGridViewRow row in dgvEmployees.Rows)
            {
                var id = row.Cells[colEmployeeId.Index].Value?.ToString() ?? string.Empty;
                var name = row.Cells[colFullName.Index].Value?.ToString() ?? string.Empty;
                var user = row.Cells[colUsername.Index].Value?.ToString() ?? string.Empty;
                var phone = row.Cells[colPhone.Index].Value?.ToString() ?? string.Empty;
                var rowRole = row.Cells[colRole.Index].Value?.ToString() ?? string.Empty;

                row.Visible =
                    (keyword.Length == 0
                        || id.Contains(keyword, StringComparison.OrdinalIgnoreCase)
                        || name.Contains(keyword, StringComparison.OrdinalIgnoreCase)
                        || user.Contains(keyword, StringComparison.OrdinalIgnoreCase)
                        || phone.Contains(keyword, StringComparison.OrdinalIgnoreCase))
                    && (role == null || string.Equals(rowRole, role, StringComparison.Ordinal));
            }
        }

        private DataGridViewRow? GetSelectedRow() =>
            dgvEmployees.SelectedRows.Cast<DataGridViewRow>().FirstOrDefault(r => r.Visible);

        private void BtnAddEmployee_Click(object? sender, EventArgs e)
        {
            var created = ShowEmployeeEditor(null);
            if (created == null)
            {
                return;
            }

            EmployeeStore.AddOrUpdate(created);
            LoadEmployees();
            MessageBox.Show("Thêm nhân viên thành công.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BtnEditEmployee_Click(object? sender, EventArgs e) => EditSelected();

        private void EditSelected()
        {
            var row = GetSelectedRow();
            if (row == null)
            {
                MessageBox.Show("Vui lòng chọn nhân viên cần sửa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var id = row.Cells[colEmployeeId.Index].Value?.ToString();
            var existing = EmployeeStore.FindById(id);
            if (existing == null)
            {
                return;
            }

            var updated = ShowEmployeeEditor(existing);
            if (updated == null)
            {
                return;
            }

            EmployeeStore.AddOrUpdate(updated);
            LoadEmployees();
            MessageBox.Show("Cập nhật thông tin nhân viên thành công.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BtnDeleteEmployee_Click(object? sender, EventArgs e)
        {
            var row = GetSelectedRow();
            if (row == null)
            {
                MessageBox.Show("Vui lòng chọn nhân viên cần xóa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var id = row.Cells[colEmployeeId.Index].Value?.ToString() ?? string.Empty;
            var username = row.Cells[colUsername.Index].Value?.ToString() ?? string.Empty;
            if (username.Equals("admin", StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show("Không thể xóa tài khoản quản trị mặc định (admin).", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var name = row.Cells[colFullName.Index].Value?.ToString() ?? id;
            if (MessageBox.Show($"Bạn có chắc chắn muốn xóa nhân viên \"{name}\"?", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                EmployeeStore.Remove(id);
                LoadEmployees();
            }
        }

        private void BtnRefresh_Click(object? sender, EventArgs e)
        {
            txtSearch.Clear();
            cboRoleFilter.SelectedIndex = 0;
            LoadEmployees();
        }

        private void DgvEmployees_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Delete)
            {
                BtnDeleteEmployee_Click(sender, e);
                e.Handled = true;
            }
            else if (e.KeyCode == Keys.Enter)
            {
                EditSelected();
                e.Handled = true;
            }
        }

        private EmployeeItem? ShowEmployeeEditor(EmployeeItem? existing)
        {
            using var dialog = new Form
            {
                Text = existing == null ? "Thêm nhân viên mới" : "Cập nhật thông tin nhân viên",
                Size = new Size(460, 445),
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false,
                BackColor = Color.White
            };

            var id = existing?.Id ?? EmployeeStore.NextId();
            var lblId = new Label { Text = "Mã nhân viên:", Location = new Point(24, 22), AutoSize = true, Font = new Font("Segoe UI", 9.5F, FontStyle.Bold) };
            var txtId = new TextBox { Text = id, ReadOnly = true, Location = new Point(160, 18), Size = new Size(260, 28), Font = new Font("Segoe UI", 9.5F) };

            var lblName = new Label { Text = "Họ và tên (*):", Location = new Point(24, 62), AutoSize = true, Font = new Font("Segoe UI", 9.5F, FontStyle.Bold) };
            var txtName = new TextBox { Text = existing?.FullName ?? string.Empty, Location = new Point(160, 58), Size = new Size(260, 28), Font = new Font("Segoe UI", 9.5F) };

            var lblUser = new Label { Text = "Tài khoản (*):", Location = new Point(24, 102), AutoSize = true, Font = new Font("Segoe UI", 9.5F, FontStyle.Bold) };
            var txtUser = new TextBox { Text = existing?.Username ?? string.Empty, ReadOnly = existing != null, Location = new Point(160, 98), Size = new Size(260, 28), Font = new Font("Segoe UI", 9.5F) };

            var lblPass = new Label { Text = "Mật khẩu (*):", Location = new Point(24, 142), AutoSize = true, Font = new Font("Segoe UI", 9.5F, FontStyle.Bold) };
            var txtPass = new TextBox { Text = existing?.Password ?? "123", PasswordChar = '*', Location = new Point(160, 138), Size = new Size(260, 28), Font = new Font("Segoe UI", 9.5F) };

            var lblRole = new Label { Text = "Vai trò:", Location = new Point(24, 182), AutoSize = true, Font = new Font("Segoe UI", 9.5F, FontStyle.Bold) };
            var cboRole = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Location = new Point(160, 178), Size = new Size(260, 28), Font = new Font("Segoe UI", 9.5F) };
            cboRole.Items.AddRange(new object[] { "Quản trị viên", "Nhân viên bán hàng", "Nhân viên kho" });
            cboRole.SelectedItem = existing?.Role ?? "Nhân viên bán hàng";
            if (cboRole.SelectedIndex < 0) cboRole.SelectedIndex = 1;

            var lblPhone = new Label { Text = "Số điện thoại:", Location = new Point(24, 222), AutoSize = true, Font = new Font("Segoe UI", 9.5F, FontStyle.Bold) };
            var txtPhone = new TextBox { Text = existing?.Phone ?? string.Empty, Location = new Point(160, 218), Size = new Size(260, 28), Font = new Font("Segoe UI", 9.5F) };

            var lblEmail = new Label { Text = "Email:", Location = new Point(24, 262), AutoSize = true, Font = new Font("Segoe UI", 9.5F, FontStyle.Bold) };
            var txtEmail = new TextBox { Text = existing?.Email ?? string.Empty, Location = new Point(160, 258), Size = new Size(260, 28), Font = new Font("Segoe UI", 9.5F) };

            var chkActive = new CheckBox
            {
                Text = "Tài khoản đang hoạt động",
                Checked = existing?.IsActive ?? true,
                AutoSize = true,
                Location = new Point(160, 300),
                Font = new Font("Segoe UI", 9.5F)
            };

            var btnSave = new Button
            {
                Text = existing == null ? "Thêm mới" : "Lưu thay đổi",
                BackColor = Color.FromArgb(37, 99, 235),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                Location = new Point(160, 345),
                Size = new Size(125, 36)
            };
            btnSave.FlatAppearance.BorderSize = 0;

            var btnCancel = new Button
            {
                Text = "Hủy",
                BackColor = Color.FromArgb(148, 163, 184),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                Location = new Point(295, 345),
                Size = new Size(125, 36),
                DialogResult = DialogResult.Cancel
            };
            btnCancel.FlatAppearance.BorderSize = 0;

            EmployeeItem? result = null;
            btnSave.Click += (_, _) =>
            {
                if (string.IsNullOrWhiteSpace(txtName.Text))
                {
                    MessageBox.Show("Vui lòng nhập họ tên nhân viên.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtName.Focus();
                    return;
                }

                var username = txtUser.Text.Trim();
                if (string.IsNullOrWhiteSpace(username))
                {
                    MessageBox.Show("Vui lòng nhập tên tài khoản.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtUser.Focus();
                    return;
                }

                if (existing == null && EmployeeStore.FindByUsername(username) != null)
                {
                    MessageBox.Show($"Tài khoản \"{username}\" đã tồn tại.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtUser.Focus();
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtPass.Text))
                {
                    MessageBox.Show("Vui lòng nhập mật khẩu.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtPass.Focus();
                    return;
                }

                result = new EmployeeItem
                {
                    Id = id,
                    FullName = txtName.Text.Trim(),
                    Username = username,
                    Password = txtPass.Text,
                    Role = cboRole.Text,
                    Phone = txtPhone.Text.Trim(),
                    Email = txtEmail.Text.Trim(),
                    IsActive = chkActive.Checked
                };

                dialog.DialogResult = DialogResult.OK;
                dialog.Close();
            };

            dialog.AcceptButton = btnSave;
            dialog.CancelButton = btnCancel;
            dialog.Controls.AddRange(new Control[]
            {
                lblId, txtId, lblName, txtName, lblUser, txtUser, lblPass, txtPass,
                lblRole, cboRole, lblPhone, txtPhone, lblEmail, txtEmail, chkActive, btnSave, btnCancel
            });

            return dialog.ShowDialog(FindForm()) == DialogResult.OK ? result : null;
        }
    }
}
