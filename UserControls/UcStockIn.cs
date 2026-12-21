using _6551071031_TranTienHop_QLDienThoaiLaptop.Helpers;

namespace _6551071031_TranTienHop_QLDienThoaiLaptop.UserControls
{
    public partial class UcStockIn : UserControl
    {
        private readonly List<string> _allProducts = new();
        private int _receiptSequence = 1;

        public UcStockIn()
        {
            InitializeComponent();
            RefreshProductChoices();
            LoadSampleDisplayRows();
            VisibleChanged += (_, _) => { if (Visible) RefreshProductChoices(); };
            txtUnitPrice.KeyPress += MoneyHelper.AllowDigitsOnly;
            txtUnitPrice.Leave += MoneyHelper.FormatOnLeave;
            RecalculateTotals();
        }

        private void RefreshProductChoices()
        {
            var currentId = ParseSelectedProduct().Id;
            _allProducts.Clear();
            _allProducts.AddRange(ProductCatalog.GetAll().Select(p => $"{p.Id} - {p.Name}"));

            var keyword = txtSearchProduct.Text.Trim();
            var matches = _allProducts
                .Where(p => keyword.Length == 0 || p.Contains(keyword, StringComparison.OrdinalIgnoreCase))
                .ToArray();

            cboSelectProduct.BeginUpdate();
            cboSelectProduct.Items.Clear();
            cboSelectProduct.Items.AddRange(matches);
            cboSelectProduct.EndUpdate();

            if (matches.Length > 0)
            {
                var idx = currentId != null ? Array.FindIndex(matches, m => m.StartsWith(currentId + " ", StringComparison.OrdinalIgnoreCase)) : 0;
                cboSelectProduct.SelectedIndex = idx >= 0 ? idx : 0;
            }
        }

        private void LoadSampleDisplayRows()
        {
            cboSupplier.SelectedIndex = 0;

            dgvStockInItems.Rows.Add("SP006", "iPhone 16 Pro Max 256GB", "356938103018801", "1", "29.500.000 đ", "29.500.000 đ");
            dgvStockInItems.Rows.Add("SP011", "MacBook Air M3 13 inch 16GB/512GB", "C02YQ0AIR801", "1", "28.900.000 đ", "28.900.000 đ");
            dgvStockInItems.Rows.Add("SP007", "iPhone 17 256GB", "861234567890801", "1", "21.900.000 đ", "21.900.000 đ");
        }

        private void TxtImei_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                BtnAddProduct_Click(sender, e);
                e.SuppressKeyPress = true;
            }
        }

        private void TxtSearchProduct_TextChanged(object? sender, EventArgs e)
        {
            var keyword = txtSearchProduct.Text.Trim();
            var matches = _allProducts
                .Where(p => keyword.Length == 0 || p.Contains(keyword, StringComparison.OrdinalIgnoreCase))
                .ToArray();

            cboSelectProduct.BeginUpdate();
            cboSelectProduct.Items.Clear();
            cboSelectProduct.Items.AddRange(matches);
            cboSelectProduct.EndUpdate();

            if (matches.Length > 0)
            {
                cboSelectProduct.SelectedIndex = 0;
            }
            else
            {
                txtUnitPrice.Clear();
            }
        }

        private void CboSelectProduct_SelectedIndexChanged(object? sender, EventArgs e)
        {
            var (productId, _) = ParseSelectedProduct();
            var product = ProductCatalog.FindById(productId);
            if (product != null)
            {
                txtUnitPrice.Text = MoneyHelper.ToNumber(product.ImportPrice);
            }
        }

        private (string? Id, string Name) ParseSelectedProduct()
        {
            if (cboSelectProduct.SelectedItem is not string item)
            {
                return (null, string.Empty);
            }

            var parts = item.Split(" - ", 2);
            return (parts[0].Trim(), parts.Length > 1 ? parts[1].Trim() : item);
        }

        private void BtnAddProduct_Click(object? sender, EventArgs e)
        {
            var (productId, productName) = ParseSelectedProduct();
            if (productId == null)
            {
                MessageBox.Show("Vui lòng chọn sản phẩm cần nhập.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cboSelectProduct.Focus();
                return;
            }

            var imei = ImeiStore.Normalize(txtImei.Text);
            if (!ImeiStore.IsValidFormat(imei))
            {
                MessageBox.Show("Vui lòng nhập IMEI/Serial hợp lệ (8-20 ký tự chữ/số).", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtImei.Focus();
                return;
            }

            if (ImeiStore.Exists(imei) || GridContainsImei(imei))
            {
                MessageBox.Show($"IMEI/Serial \"{imei}\" đã tồn tại. Mỗi máy chỉ được nhập một lần.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtImei.Focus();
                txtImei.SelectAll();
                return;
            }

            var unitPrice = MoneyHelper.Parse(txtUnitPrice.Text);
            if (unitPrice <= 0)
            {
                MessageBox.Show("Đơn giá nhập phải lớn hơn 0.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtUnitPrice.Focus();
                return;
            }

            dgvStockInItems.Rows.Add(productId, productName, imei, "1", MoneyHelper.ToMoney(unitPrice), MoneyHelper.ToMoney(unitPrice));
            txtImei.Clear();
            txtImei.Focus();
            RecalculateTotals();
        }

        private bool GridContainsImei(string imei)
        {
            return GetItemRows().Any(r =>
                string.Equals(r.Cells[colStockImei.Index].Value?.ToString(), imei, StringComparison.OrdinalIgnoreCase));
        }

        private void BtnRemoveLine_Click(object? sender, EventArgs e)
        {
            if (dgvStockInItems.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn dòng cần xóa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            foreach (DataGridViewRow row in dgvStockInItems.SelectedRows)
            {
                if (!row.IsNewRow)
                {
                    dgvStockInItems.Rows.Remove(row);
                }
            }
            RecalculateTotals();
        }

        private void DgvStockInItems_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Delete)
            {
                BtnRemoveLine_Click(sender, e);
                e.Handled = true;
            }
        }

        private void BtnSaveReceipt_Click(object? sender, EventArgs e)
        {
            if (cboSupplier.SelectedIndex < 0)
            {
                MessageBox.Show("Vui lòng chọn nhà cung cấp.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cboSupplier.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtStaffName.Text))
            {
                MessageBox.Show("Vui lòng nhập tên nhân viên lập phiếu.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtStaffName.Focus();
                return;
            }

            var rows = GetItemRows();
            if (rows.Count == 0)
            {
                MessageBox.Show("Phiếu nhập chưa có sản phẩm nào.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (dtpImportDate.Value.Date > DateTime.Today)
            {
                MessageBox.Show("Ngày nhập không được lớn hơn ngày hiện tại.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                dtpImportDate.Focus();
                return;
            }

            foreach (var row in rows)
            {
                var imei = row.Cells[colStockImei.Index].Value?.ToString() ?? string.Empty;
                if (ImeiStore.Exists(imei))
                {
                    MessageBox.Show($"IMEI/Serial \"{imei}\" đã có trong kho. Không thể lưu phiếu nhập trùng.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }

            var message = $"Lưu phiếu nhập {txtStockInId.Text}?\nTổng số máy (IMEI): {lblTotalQtyValue.Text}\nTổng tiền: {lblTotalAmountValue.Text}";
            if (MessageBox.Show(message, "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            foreach (var row in rows)
            {
                var productId = row.Cells[colStockProductId.Index].Value?.ToString() ?? string.Empty;
                var productName = row.Cells[colStockProductName.Index].Value?.ToString() ?? string.Empty;
                var imei = row.Cells[colStockImei.Index].Value?.ToString() ?? string.Empty;
                var error = ImeiStore.TryAdd(imei, productId, productName, dtpImportDate.Value.Date);
                if (error != null)
                {
                    MessageBox.Show(error, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }

            MessageBox.Show($"Lưu phiếu nhập thành công.\nĐã thêm {rows.Count} máy theo IMEI/Serial vào kho.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            _receiptSequence++;
            ResetReceipt();
        }

        private void BtnCancelReceipt_Click(object? sender, EventArgs e)
        {
            if (GetItemRows().Count > 0
                && MessageBox.Show("Bạn có chắc chắn muốn hủy phiếu nhập hiện tại?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            ResetReceipt();
        }

        private void ResetReceipt()
        {
            dgvStockInItems.Rows.Clear();
            txtStockInId.Text = $"PN-{DateTime.Now:yyMMdd}-{_receiptSequence:000}";
            dtpImportDate.Value = DateTime.Today;
            cboSupplier.SelectedIndex = 0;
            txtSearchProduct.Clear();
            txtImei.Clear();
            RecalculateTotals();
        }

        private void RecalculateTotals()
        {
            var rows = GetItemRows();
            var totalQty = rows.Count;
            var totalAmount = rows.Sum(r => MoneyHelper.Parse(r.Cells[colStockLineTotal.Index].Value?.ToString()));

            lblTotalQtyValue.Text = $"{totalQty} máy (IMEI)";
            lblTotalAmountValue.Text = MoneyHelper.ToNumber(totalAmount) + " VNĐ";
        }

        private List<DataGridViewRow> GetItemRows()
        {
            return dgvStockInItems.Rows.Cast<DataGridViewRow>().Where(r => !r.IsNewRow).ToList();
        }
    }
}
