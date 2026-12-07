using _6551071031_TranTienHop_QLDienThoaiLaptop.Helpers;

namespace _6551071031_TranTienHop_QLDienThoaiLaptop.UserControls
{
    public partial class UcStockIn : UserControl
    {
        private static readonly Dictionary<string, decimal> ImportPrices = new()
        {
            ["SP001"] = 29_500_000,
            ["SP002"] = 24_200_000,
            ["SP003"] = 43_500_000,
            ["SP004"] = 28_900_000,
            ["SP005"] = 37_800_000
        };

        private readonly List<string> _allProducts = new();
        private int _receiptSequence = 1;

        public UcStockIn()
        {
            InitializeComponent();
            _allProducts.AddRange(cboSelectProduct.Items.Cast<string>());
            LoadSampleDisplayRows();
            RegisterEvents();
            RecalculateTotals();
        }

        private void LoadSampleDisplayRows()
        {
            cboSupplier.SelectedIndex = 0;
            cboSelectProduct.SelectedIndex = 0;

            dgvStockInItems.Rows.Add("SP001", "iPhone 16 Pro Max 256GB Titan", "8", "29.500.000 đ", "236.000.000 đ");
            dgvStockInItems.Rows.Add("SP004", "MacBook Air M3 13 inch 16GB/512GB", "5", "28.900.000 đ", "144.500.000 đ");
            dgvStockInItems.Rows.Add("SP007", "Xiaomi 14 Ultra 5G 512GB", "5", "21.900.000 đ", "109.500.000 đ");
        }

        private void RegisterEvents()
        {
            txtSearchProduct.TextChanged += TxtSearchProduct_TextChanged;
            cboSelectProduct.SelectedIndexChanged += CboSelectProduct_SelectedIndexChanged;
            txtUnitPrice.KeyPress += MoneyHelper.AllowDigitsOnly;
            txtUnitPrice.Leave += MoneyHelper.FormatOnLeave;

            btnAddProduct.Click += BtnAddProduct_Click;
            btnRemoveLine.Click += BtnRemoveLine_Click;
            dgvStockInItems.KeyDown += DgvStockInItems_KeyDown;
            btnSaveReceipt.Click += BtnSaveReceipt_Click;
            btnCancelReceipt.Click += BtnCancelReceipt_Click;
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
            if (productId != null && ImportPrices.TryGetValue(productId, out var price))
            {
                txtUnitPrice.Text = MoneyHelper.ToNumber(price);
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

            var unitPrice = MoneyHelper.Parse(txtUnitPrice.Text);
            if (unitPrice <= 0)
            {
                MessageBox.Show("Đơn giá nhập phải lớn hơn 0.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtUnitPrice.Focus();
                return;
            }

            var quantity = (int)nudQuantity.Value;
            var row = dgvStockInItems.Rows.Cast<DataGridViewRow>()
                .FirstOrDefault(r => Equals(r.Cells[colStockProductId.Index].Value, productId));

            if (row == null)
            {
                dgvStockInItems.Rows.Add(productId, productName, quantity.ToString(), MoneyHelper.ToMoney(unitPrice), MoneyHelper.ToMoney(unitPrice * quantity));
            }
            else
            {
                quantity += MoneyHelper.ParseInt(row.Cells[colStockQty.Index].Value?.ToString());
                row.Cells[colStockQty.Index].Value = quantity.ToString();
                row.Cells[colStockUnitPrice.Index].Value = MoneyHelper.ToMoney(unitPrice);
                row.Cells[colStockLineTotal.Index].Value = MoneyHelper.ToMoney(unitPrice * quantity);
            }

            nudQuantity.Value = nudQuantity.Minimum;
            RecalculateTotals();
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

            if (GetItemRows().Count == 0)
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

            var message = $"Lưu phiếu nhập {txtStockInId.Text}?\nTổng số lượng: {lblTotalQtyValue.Text}\nTổng tiền: {lblTotalAmountValue.Text}";
            if (MessageBox.Show(message, "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            MessageBox.Show("Lưu phiếu nhập thành công.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
            nudQuantity.Value = nudQuantity.Minimum;
            RecalculateTotals();
        }

        private void RecalculateTotals()
        {
            var rows = GetItemRows();
            var totalQty = rows.Sum(r => MoneyHelper.ParseInt(r.Cells[colStockQty.Index].Value?.ToString()));
            var totalAmount = rows.Sum(r => MoneyHelper.Parse(r.Cells[colStockLineTotal.Index].Value?.ToString()));

            lblTotalQtyValue.Text = $"{totalQty} sản phẩm";
            lblTotalAmountValue.Text = MoneyHelper.ToNumber(totalAmount) + " VNĐ";
        }

        private List<DataGridViewRow> GetItemRows()
        {
            return dgvStockInItems.Rows.Cast<DataGridViewRow>().Where(r => !r.IsNewRow).ToList();
        }
    }
}
