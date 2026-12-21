using _6551071031_TranTienHop_QLDienThoaiLaptop.Forms;
using _6551071031_TranTienHop_QLDienThoaiLaptop.Helpers;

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

            RefreshProductsGrid();
        }

        private void RefreshProductsGrid()
        {
            dgvProducts.Rows.Clear();
            foreach (var p in ProductCatalog.GetAll())
            {
                var stock = ImeiStore.CountAvailable(p.Id);
                dgvProducts.Rows.Add(
                    p.Id,
                    p.Name,
                    p.DeviceType,
                    p.Brand,
                    p.Cpu,
                    p.Ram,
                    p.Storage,
                    MoneyHelper.ToMoney(p.ImportPrice),
                    MoneyHelper.ToMoney(p.SellingPrice),
                    stock.ToString(),
                    p.WarrantyText,
                    ProductCatalog.GetStockStatus(stock));
            }
            ApplyFilter();
        }

        private void RegisterEvents()
        {
            VisibleChanged += (_, _) => { if (Visible) RefreshProductsGrid(); };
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
                SaveToCatalog(frm.ProductValues);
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
                SaveToCatalog(frm.ProductValues);
                row.SetValues(frm.ProductValues);
                ApplyFilter();
                MessageBox.Show("Cập nhật sản phẩm thành công.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private static void SaveToCatalog(string[] values)
        {
            var months = MoneyHelper.ParseInt(values[10]);
            ProductCatalog.AddOrUpdate(new ProductItem
            {
                Id = values[0],
                Name = values[1],
                DeviceType = values[2],
                Brand = values[3],
                Cpu = values[4],
                Ram = values[5],
                Storage = values[6],
                ImportPrice = MoneyHelper.Parse(values[7]),
                SellingPrice = MoneyHelper.Parse(values[8]),
                WarrantyMonths = months > 0 ? months : 12
            });
        }

        private void BtnDeleteProduct_Click(object? sender, EventArgs e)
        {
            var row = GetSelectedRow();
            if (row == null)
            {
                MessageBox.Show("Vui lòng chọn sản phẩm cần xóa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var id = row.Cells[colProductId.Index].Value?.ToString() ?? string.Empty;
            var message = $"Bạn có chắc chắn muốn xóa sản phẩm \"{row.Cells[colProductName.Index].Value}\"?";
            if (MessageBox.Show(message, "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                ProductCatalog.Remove(id);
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
