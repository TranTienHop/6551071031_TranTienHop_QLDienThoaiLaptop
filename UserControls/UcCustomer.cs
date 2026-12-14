using System.Globalization;
using System.Text.RegularExpressions;
using _6551071031_TranTienHop_QLDienThoaiLaptop.Helpers;

namespace _6551071031_TranTienHop_QLDienThoaiLaptop.UserControls
{
    public partial class UcCustomer : UserControl
    {
        public UcCustomer()
        {
            InitializeComponent();
            LoadSampleDisplayRows();
            RegisterEvents();
        }

        private void LoadSampleDisplayRows()
        {
            dgvCustomers.Rows.Add("KH001", "Nguyễn Minh Tuấn", "0909 123 456", "tuan.nguyen@gmail.com", "12/05/2026");
            dgvCustomers.Rows.Add("KH002", "Trần Thị Lan Anh", "0912 345 678", "lananh.tran@gmail.com", "24/06/2026");
            dgvCustomers.Rows.Add("KH003", "Lê Hoàng Nam", "0988 776 655", "nam.le@outlook.com", "08/08/2026");
            dgvCustomers.Rows.Add("KH004", "Phạm Quốc Bảo", "0934 555 222", "bao.pham@yahoo.com", "19/10/2026");
            dgvCustomers.Rows.Add("KH005", "Võ Ngọc Hân", "0977 889 900", "han.vo@gmail.com", "02/12/2026");

            // Hiển thị mẫu theo IMEI đã seed (KH001)
            FillWarrantyGrid(ImeiStore.GetSoldByPhone("0909123456"));
            lblWNameValue.Text = "Nguyễn Minh Tuấn";
            lblWPhoneValue.Text = "0909 123 456";
            lblWEmailValue.Text = "tuan.nguyen@gmail.com";
            lblWInvoiceValue.Text = "Theo IMEI đã bán";
        }

        private void RegisterEvents()
        {
            txtSearchCustomer.TextChanged += (_, _) => FilterCustomers();
            btnAddCustomer.Click += BtnAddCustomer_Click;
            btnEditCustomer.Click += BtnEditCustomer_Click;
            btnDeleteCustomer.Click += BtnDeleteCustomer_Click;
            btnDetailCustomer.Click += BtnDetailCustomer_Click;
            dgvCustomers.CellDoubleClick += (_, e) => { if (e.RowIndex >= 0) BtnEditCustomer_Click(this, e); };
            dgvCustomers.KeyDown += DgvCustomers_KeyDown;

            btnLookupWarranty.Click += BtnLookupWarranty_Click;
            txtWarrantySearch.KeyDown += TxtWarrantySearch_KeyDown;
        }

        private void FilterCustomers()
        {
            var keyword = txtSearchCustomer.Text.Trim();
            var keywordDigits = DigitsOnly(keyword);

            dgvCustomers.CurrentCell = null;
            foreach (DataGridViewRow row in dgvCustomers.Rows)
            {
                var id = row.Cells[colCustId.Index].Value?.ToString() ?? string.Empty;
                var name = row.Cells[colCustName.Index].Value?.ToString() ?? string.Empty;
                var phone = DigitsOnly(row.Cells[colCustPhone.Index].Value?.ToString());

                row.Visible = keyword.Length == 0
                    || id.Contains(keyword, StringComparison.OrdinalIgnoreCase)
                    || name.Contains(keyword, StringComparison.OrdinalIgnoreCase)
                    || (keywordDigits.Length > 0 && phone.Contains(keywordDigits));
            }
        }

        private void BtnAddCustomer_Click(object? sender, EventArgs e)
        {
            var values = ShowCustomerDialog("Thêm khách hàng", null);
            if (values == null)
            {
                return;
            }

            var index = dgvCustomers.Rows.Add(GenerateCustomerId(), values.Value.Name, values.Value.Phone, values.Value.Email, DateTime.Today.ToString("dd/MM/yyyy"));
            FilterCustomers();
            if (dgvCustomers.Rows[index].Visible)
            {
                dgvCustomers.ClearSelection();
                dgvCustomers.Rows[index].Selected = true;
            }
            MessageBox.Show("Thêm khách hàng thành công.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BtnEditCustomer_Click(object? sender, EventArgs e)
        {
            var row = GetSelectedRow("sửa");
            if (row == null)
            {
                return;
            }

            var current = (
                row.Cells[colCustName.Index].Value?.ToString() ?? string.Empty,
                row.Cells[colCustPhone.Index].Value?.ToString() ?? string.Empty,
                row.Cells[colCustEmail.Index].Value?.ToString() ?? string.Empty);

            var values = ShowCustomerDialog("Cập nhật khách hàng", current, row);
            if (values == null)
            {
                return;
            }

            row.Cells[colCustName.Index].Value = values.Value.Name;
            row.Cells[colCustPhone.Index].Value = values.Value.Phone;
            row.Cells[colCustEmail.Index].Value = values.Value.Email;
            FilterCustomers();
            MessageBox.Show("Cập nhật khách hàng thành công.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BtnDeleteCustomer_Click(object? sender, EventArgs e)
        {
            var row = GetSelectedRow("xóa");
            if (row == null)
            {
                return;
            }

            var message = $"Bạn có chắc chắn muốn xóa khách hàng \"{row.Cells[colCustName.Index].Value}\"?";
            if (MessageBox.Show(message, "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                dgvCustomers.Rows.Remove(row);
            }
        }

        private void BtnDetailCustomer_Click(object? sender, EventArgs e)
        {
            var row = GetSelectedRow("xem chi tiết");
            if (row == null)
            {
                return;
            }

            tabCustomerMain.SelectedTab = tabWarrantyLookup;
            txtWarrantySearch.Text = row.Cells[colCustPhone.Index].Value?.ToString();
            LookupWarranty();
        }

        private void DgvCustomers_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Delete)
            {
                BtnDeleteCustomer_Click(sender, e);
                e.Handled = true;
            }
        }

        private void BtnLookupWarranty_Click(object? sender, EventArgs e) => LookupWarranty();

        private void TxtWarrantySearch_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                LookupWarranty();
                e.SuppressKeyPress = true;
            }
        }

        private void LookupWarranty()
        {
            var keyword = txtWarrantySearch.Text.Trim();
            if (keyword.Length == 0)
            {
                MessageBox.Show("Vui lòng nhập IMEI/Serial, mã hóa đơn hoặc số điện thoại.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtWarrantySearch.Focus();
                return;
            }

            // 1) Tra theo IMEI/Serial — còn/hết hạn theo ngày mua
            var byImei = ImeiStore.Find(keyword);
            if (byImei != null)
            {
                if (byImei.Status != DeviceUnitStatus.Sold || byImei.SoldDate is null)
                {
                    ClearWarrantyInfo();
                    MessageBox.Show($"IMEI/Serial \"{byImei.Imei}\" đang trong kho, chưa bán nên chưa có bảo hành theo ngày mua.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                lblWNameValue.Text = byImei.CustomerName ?? "-";
                lblWPhoneValue.Text = byImei.CustomerPhone ?? "-";
                lblWEmailValue.Text = FindCustomerEmailByPhone(byImei.CustomerPhone) ?? "-";
                lblWInvoiceValue.Text = byImei.InvoiceId ?? "-";
                FillWarrantyGrid(new[] { byImei });
                return;
            }

            // 2) Tra theo mã hóa đơn
            var byInvoice = ImeiStore.GetSoldByInvoice(keyword);
            if (byInvoice.Count > 0)
            {
                var first = byInvoice[0];
                lblWNameValue.Text = first.CustomerName ?? "-";
                lblWPhoneValue.Text = first.CustomerPhone ?? "-";
                lblWEmailValue.Text = FindCustomerEmailByPhone(first.CustomerPhone) ?? "-";
                lblWInvoiceValue.Text = first.InvoiceId ?? keyword;
                FillWarrantyGrid(byInvoice);
                return;
            }

            // 3) Tra theo SĐT khách hàng
            var phoneDigits = DigitsOnly(keyword);
            if (phoneDigits.Length >= 9)
            {
                var byPhone = ImeiStore.GetSoldByPhone(phoneDigits);
                var customerRow = FindCustomerByPhone(keyword);
                if (byPhone.Count > 0 || customerRow != null)
                {
                    if (customerRow != null)
                    {
                        lblWNameValue.Text = customerRow.Cells[colCustName.Index].Value?.ToString();
                        lblWPhoneValue.Text = customerRow.Cells[colCustPhone.Index].Value?.ToString();
                        lblWEmailValue.Text = customerRow.Cells[colCustEmail.Index].Value?.ToString();
                    }
                    else
                    {
                        var first = byPhone[0];
                        lblWNameValue.Text = first.CustomerName ?? "-";
                        lblWPhoneValue.Text = first.CustomerPhone ?? "-";
                        lblWEmailValue.Text = "-";
                    }

                    lblWInvoiceValue.Text = byPhone.FirstOrDefault()?.InvoiceId ?? "Chưa có hóa đơn IMEI";
                    FillWarrantyGrid(byPhone);
                    if (byPhone.Count == 0)
                    {
                        MessageBox.Show("Khách hàng chưa có máy nào được bán theo IMEI.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    return;
                }
            }

            ClearWarrantyInfo();
            MessageBox.Show("Không tìm thấy thông tin bảo hành với dữ liệu đã nhập.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void FillWarrantyGrid(IEnumerable<DeviceUnit> units)
        {
            dgvWarrantyHistory.Rows.Clear();
            foreach (var item in units)
            {
                if (item.SoldDate is null)
                {
                    continue;
                }

                var expiryDate = item.SoldDate.Value.AddMonths(item.WarrantyMonths);
                dgvWarrantyHistory.Rows.Add(
                    item.ProductName,
                    item.Imei,
                    item.SoldDate.Value.ToString("dd/MM/yyyy"),
                    $"{item.WarrantyMonths} tháng",
                    expiryDate.ToString("dd/MM/yyyy"),
                    item.WarrantyStatusText);
            }
        }

        private void ClearWarrantyInfo()
        {
            lblWNameValue.Text = "-";
            lblWPhoneValue.Text = "-";
            lblWEmailValue.Text = "-";
            lblWInvoiceValue.Text = "-";
            dgvWarrantyHistory.Rows.Clear();
        }

        private string? FindCustomerEmailByPhone(string? phone)
        {
            var row = FindCustomerByPhone(phone ?? string.Empty);
            return row?.Cells[colCustEmail.Index].Value?.ToString();
        }

        private DataGridViewRow? FindCustomerByPhone(string phone)
        {
            var digits = DigitsOnly(phone);
            if (digits.Length == 0)
            {
                return null;
            }

            return dgvCustomers.Rows.Cast<DataGridViewRow>()
                .FirstOrDefault(r => DigitsOnly(r.Cells[colCustPhone.Index].Value?.ToString()) == digits);
        }

        private DataGridViewRow? GetSelectedRow(string action)
        {
            var row = dgvCustomers.SelectedRows.Cast<DataGridViewRow>().FirstOrDefault(r => r.Visible);
            if (row == null)
            {
                MessageBox.Show($"Vui lòng chọn khách hàng cần {action}.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            return row;
        }

        private string GenerateCustomerId()
        {
            var maxNumber = dgvCustomers.Rows.Cast<DataGridViewRow>()
                .Select(r => int.TryParse(r.Cells[colCustId.Index].Value?.ToString()?.Replace("KH", ""), out var n) ? n : 0)
                .DefaultIfEmpty(0)
                .Max();
            return $"KH{maxNumber + 1:000}";
        }

        private static string DigitsOnly(string? text) => new((text ?? string.Empty).Where(char.IsDigit).ToArray());

        private (string Name, string Phone, string Email)? ShowCustomerDialog(string title, (string Name, string Phone, string Email)? current, DataGridViewRow? editingRow = null)
        {
            using var dialog = new Form
            {
                Text = title,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                StartPosition = FormStartPosition.CenterParent,
                MaximizeBox = false,
                MinimizeBox = false,
                ClientSize = new Size(380, 230),
                Font = new Font("Segoe UI", 9.5F)
            };

            var txtName = AddField(dialog, "Họ tên khách hàng", 16, current?.Name);
            var txtPhone = AddField(dialog, "Số điện thoại", 72, current?.Phone);
            var txtEmail = AddField(dialog, "Email", 128, current?.Email);

            var btnOk = new Button { Text = "Lưu", Location = new Point(196, 186), Size = new Size(80, 32) };
            var btnCancel = new Button { Text = "Hủy", Location = new Point(284, 186), Size = new Size(80, 32), DialogResult = DialogResult.Cancel };
            dialog.Controls.Add(btnOk);
            dialog.Controls.Add(btnCancel);
            dialog.AcceptButton = btnOk;
            dialog.CancelButton = btnCancel;

            btnOk.Click += (_, _) =>
            {
                var error = ValidateCustomer(txtName.Text, txtPhone.Text, txtEmail.Text, editingRow);
                if (error != null)
                {
                    MessageBox.Show(error, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                dialog.DialogResult = DialogResult.OK;
            };

            if (dialog.ShowDialog(FindForm()) != DialogResult.OK)
            {
                return null;
            }

            return (CultureInfo.CurrentCulture.TextInfo.ToTitleCase(txtName.Text.Trim().ToLower()), txtPhone.Text.Trim(), txtEmail.Text.Trim());
        }

        private static TextBox AddField(Form dialog, string label, int top, string? value)
        {
            dialog.Controls.Add(new Label { Text = label, Location = new Point(16, top), AutoSize = true });
            var textBox = new TextBox { Location = new Point(16, top + 22), Size = new Size(348, 24), Text = value ?? string.Empty };
            dialog.Controls.Add(textBox);
            return textBox;
        }

        private string? ValidateCustomer(string name, string phone, string email, DataGridViewRow? editingRow)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                return "Vui lòng nhập họ tên khách hàng.";
            }

            var phoneDigits = DigitsOnly(phone);
            if (!Regex.IsMatch(phone.Trim(), @"^[0-9 ]+$") || phoneDigits.Length < 10 || phoneDigits.Length > 11 || phoneDigits[0] != '0')
            {
                return "Số điện thoại không hợp lệ (10-11 chữ số, bắt đầu bằng 0).";
            }

            var duplicate = FindCustomerByPhone(phone);
            if (duplicate != null && duplicate != editingRow)
            {
                return "Số điện thoại đã được sử dụng bởi khách hàng khác.";
            }

            if (!string.IsNullOrWhiteSpace(email) && !Regex.IsMatch(email.Trim(), @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                return "Email không hợp lệ.";
            }

            return null;
        }
    }
}
