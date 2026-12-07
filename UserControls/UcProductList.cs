using _6551071031_TranTienHop_QLDienThoaiLaptop.Forms;

namespace _6551071031_TranTienHop_QLDienThoaiLaptop.UserControls
{
    public partial class UcProductList : UserControl
    {
        public UcProductList()
        {
            InitializeComponent();
            LoadSampleDisplayRows();
            RegisterEvents();
        }

        private void LoadSampleDisplayRows()
        {
            cboCategory.SelectedIndex = 0;
            cboBrand.SelectedIndex = 0;
            cboStockStatus.SelectedIndex = 0;

            dgvProducts.Rows.Add("SP001", "iPhone 16 Pro Max 256GB", "Điện thoại", "Apple", "Apple A18 Pro", "8 GB", "256 GB", "29.500.000 đ", "32.990.000 đ", "18", "12 tháng", "Còn hàng");
            dgvProducts.Rows.Add("SP002", "Samsung Galaxy S24 Ultra", "Điện thoại", "Samsung", "Snapdragon 8 Gen 3", "12 GB", "256 GB", "24.200.000 đ", "27.490.000 đ", "12", "12 tháng", "Còn hàng");
            dgvProducts.Rows.Add("SP003", "MacBook Pro 14 M3 Pro", "Laptop", "Apple", "Apple M3 Pro", "18 GB", "512 GB", "43.500.000 đ", "48.990.000 đ", "6", "12 tháng", "Còn hàng");
            dgvProducts.Rows.Add("SP004", "MacBook Air M3 13 inch", "Laptop", "Apple", "Apple M3", "16 GB", "512 GB", "28.900.000 đ", "32.490.000 đ", "2", "12 tháng", "Sắp hết");
            dgvProducts.Rows.Add("SP005", "Dell XPS 13 9340 OLED", "Laptop", "Dell", "Core Ultra 7 155H", "16 GB", "1 TB", "37.800.000 đ", "42.500.000 đ", "2", "24 tháng", "Sắp hết");
            dgvProducts.Rows.Add("SP006", "Asus ROG Zephyrus G14", "Laptop", "Asus", "Ryzen 9 8945HS", "32 GB", "1 TB", "41.000.000 đ", "46.900.000 đ", "7", "24 tháng", "Còn hàng");
            dgvProducts.Rows.Add("SP007", "Xiaomi 14 Ultra 5G", "Điện thoại", "Xiaomi", "Snapdragon 8 Gen 3", "16 GB", "512 GB", "21.900.000 đ", "24.990.000 đ", "9", "18 tháng", "Còn hàng");
            dgvProducts.Rows.Add("SP008", "Lenovo ThinkPad X1 Carbon", "Laptop", "Lenovo", "Core Ultra 7 165U", "16 GB", "512 GB", "35.500.000 đ", "39.900.000 đ", "0", "36 tháng", "Hết hàng");
        }

        private void RegisterEvents()
        {
            btnAddProduct.Click += BtnAddProduct_Click;
            btnEditProduct.Click += BtnEditProduct_Click;
            btnDeleteProduct.Click += BtnDeleteProduct_Click;
            btnRefresh.Click += BtnRefresh_Click;
            dgvProducts.CellDoubleClick += DgvProducts_CellDoubleClick;
            dgvProducts.KeyDown += DgvProducts_KeyDown;

            txtSearch.TextChanged += (_, _) => ApplyFilter();
            cboCategory.SelectedIndexChanged += (_, _) => ApplyFilter();
            cboBrand.SelectedIndexChanged += (_, _) => ApplyFilter();
            cboStockStatus.SelectedIndexChanged += (_, _) => ApplyFilter();
        }

        private void BtnAddProduct_Click(object? sender, EventArgs e)
        {
            using var frm = new FrmProductDetail(null, GetProductIds());
            if (frm.ShowDialog(FindForm()) == DialogResult.OK && frm.ProductValues != null)
            {
                var index = dgvProducts.Rows.Add(frm.ProductValues);
                ApplyFilter();
                SelectRow(dgvProducts.Rows[index]);
                MessageBox.Show("Thêm sản phẩm thành công.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void BtnEditProduct_Click(object? sender, EventArgs e)
        {
            var row = GetSelectedRow();
            if (row == null)
            {
                MessageBox.Show("Vui lòng chọn sản phẩm cần sửa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            EditRow(row);
        }

        private void EditRow(DataGridViewRow row)
        {
            var values = row.Cells.Cast<DataGridViewCell>().Select(c => c.Value?.ToString() ?? string.Empty).ToArray();
            using var frm = new FrmProductDetail(values, GetProductIds());
            if (frm.ShowDialog(FindForm()) == DialogResult.OK && frm.ProductValues != null)
            {
                row.SetValues(frm.ProductValues);
                ApplyFilter();
                MessageBox.Show("Cập nhật sản phẩm thành công.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void BtnDeleteProduct_Click(object? sender, EventArgs e)
        {
            var row = GetSelectedRow();
            if (row == null)
            {
                MessageBox.Show("Vui lòng chọn sản phẩm cần xóa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var message = $"Bạn có chắc chắn muốn xóa sản phẩm \"{row.Cells[colProductName.Index].Value}\"?";
            if (MessageBox.Show(message, "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                dgvProducts.Rows.Remove(row);
            }
        }

        private void BtnRefresh_Click(object? sender, EventArgs e)
        {
            txtSearch.Clear();
            cboCategory.SelectedIndex = 0;
            cboBrand.SelectedIndex = 0;
            cboStockStatus.SelectedIndex = 0;
            ApplyFilter();
        }

        private void DgvProducts_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                EditRow(dgvProducts.Rows[e.RowIndex]);
            }
        }

        private void DgvProducts_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Delete)
            {
                BtnDeleteProduct_Click(sender, e);
                e.Handled = true;
            }
            else if (e.KeyCode == Keys.Enter)
            {
                BtnEditProduct_Click(sender, e);
                e.Handled = true;
            }
        }

        private void ApplyFilter()
        {
            var keyword = txtSearch.Text.Trim();
            var category = cboCategory.SelectedIndex > 0 ? cboCategory.Text : null;
            var brand = cboBrand.SelectedIndex > 0 ? cboBrand.Text : null;
            var status = cboStockStatus.SelectedIndex > 0 ? cboStockStatus.Text : null;

            dgvProducts.CurrentCell = null;
            foreach (DataGridViewRow row in dgvProducts.Rows)
            {
                var id = row.Cells[colProductId.Index].Value?.ToString() ?? string.Empty;
                var name = row.Cells[colProductName.Index].Value?.ToString() ?? string.Empty;

                row.Visible =
                    (keyword.Length == 0
                        || id.Contains(keyword, StringComparison.OrdinalIgnoreCase)
                        || name.Contains(keyword, StringComparison.OrdinalIgnoreCase))
                    && (category == null || Equals(row.Cells[colDeviceType.Index].Value, category))
                    && (brand == null || Equals(row.Cells[colBrand.Index].Value, brand))
                    && (status == null || Equals(row.Cells[colStatus.Index].Value, status));
            }
        }

        private DataGridViewRow? GetSelectedRow()
        {
            return dgvProducts.SelectedRows.Cast<DataGridViewRow>().FirstOrDefault(r => r.Visible);
        }

        private void SelectRow(DataGridViewRow row)
        {
            if (!row.Visible)
            {
                return;
            }

            dgvProducts.ClearSelection();
            dgvProducts.CurrentCell = row.Cells[colProductId.Index];
            row.Selected = true;
        }

        private List<string> GetProductIds()
        {
            return dgvProducts.Rows.Cast<DataGridViewRow>()
                .Select(r => r.Cells[colProductId.Index].Value?.ToString() ?? string.Empty)
                .ToList();
        }
    }
}
