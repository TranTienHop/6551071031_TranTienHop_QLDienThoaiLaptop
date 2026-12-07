using _6551071031_TranTienHop_QLDienThoaiLaptop.Helpers;

namespace _6551071031_TranTienHop_QLDienThoaiLaptop.UserControls
{
    public partial class UcReport : UserControl
    {
        public UcReport()
        {
            InitializeComponent();
            LoadSampleDisplayRows();
            RegisterEvents();
        }

        private void LoadSampleDisplayRows()
        {
            cboBestSellerPeriod.SelectedIndex = 0;
            cboInventoryFilter.SelectedIndex = 0;

            dgvBestSellers.Rows.Add("1", "iPhone 16 Pro Max 256GB Titan", "42", "1.385.580.000 đ");
            dgvBestSellers.Rows.Add("2", "Samsung Galaxy S24 Ultra 256GB", "35", "962.150.000 đ");
            dgvBestSellers.Rows.Add("3", "MacBook Air M3 13 inch 16GB/512GB", "24", "779.760.000 đ");
            dgvBestSellers.Rows.Add("4", "MacBook Pro 14 M3 Pro 18GB/512GB", "16", "783.840.000 đ");
            dgvBestSellers.Rows.Add("5", "Xiaomi 14 Ultra 5G 512GB", "21", "524.790.000 đ");
            dgvBestSellers.Rows.Add("6", "Dell XPS 13 9340 Core Ultra 7", "11", "467.500.000 đ");
            dgvBestSellers.Rows.Add("7", "Asus ROG Zephyrus G14 Ryzen 9", "9", "422.100.000 đ");
            dgvBestSellers.Rows.Add("8", "iPhone 15 Plus 128GB Chính hãng", "19", "417.810.000 đ");
            dgvBestSellers.Rows.Add("9", "Lenovo ThinkPad X1 Carbon Gen 12", "8", "319.200.000 đ");
            dgvBestSellers.Rows.Add("10", "Samsung Galaxy Z Fold6 512GB", "7", "293.930.000 đ");

            dgvInventory.Rows.Add("SP001", "iPhone 16 Pro Max 256GB Titan", "18", "Còn hàng");
            dgvInventory.Rows.Add("SP002", "Samsung Galaxy S24 Ultra 256GB", "12", "Còn hàng");
            dgvInventory.Rows.Add("SP003", "MacBook Pro 14 M3 Pro 18GB/512GB", "6", "Còn hàng");
            dgvInventory.Rows.Add("SP004", "MacBook Air M3 13 inch 16GB/512GB", "2", "Sắp hết hàng");
            dgvInventory.Rows.Add("SP005", "Dell XPS 13 9340 Core Ultra 7", "2", "Sắp hết hàng");
            dgvInventory.Rows.Add("SP006", "Asus ROG Zephyrus G14 Ryzen 9", "7", "Còn hàng");
            dgvInventory.Rows.Add("SP007", "Xiaomi 14 Ultra 5G 512GB", "9", "Còn hàng");
            dgvInventory.Rows.Add("SP008", "Lenovo ThinkPad X1 Carbon Gen 12", "0", "Hết hàng");
        }

        private void RegisterEvents()
        {
            dtpRevStart.ValueChanged += (_, _) => KeepValidRange(dtpRevStart, dtpRevEnd);
            dtpProfitStart.ValueChanged += (_, _) => KeepValidRange(dtpProfitStart, dtpProfitEnd);

            btnRevStatistic.Click += BtnRevStatistic_Click;
            btnProfitStatistic.Click += BtnProfitStatistic_Click;
            btnBestStatistic.Click += BtnBestStatistic_Click;
            btnInvStatistic.Click += (_, _) => FilterInventory();
            cboInventoryFilter.SelectedIndexChanged += (_, _) => FilterInventory();

            btnRevExportCsv.Click += (_, _) => MoneyHelper.ExportToCsv(
                BuildMonthlyRows("Doanh thu", new[] { lblRevM7, lblRevM8, lblRevM9, lblRevM10, lblRevM11, lblRevM12 }, new[] { lblRevV7, lblRevV8, lblRevV9, lblRevV10, lblRevV11, lblRevV12 }),
                $"DoanhThu_{DateTime.Now:yyyyMMdd}.csv");
            btnProfitExportCsv.Click += (_, _) => MoneyHelper.ExportToCsv(
                BuildMonthlyRows("Lợi nhuận", new[] { lblPM7, lblPM8, lblPM9, lblPM10, lblPM11, lblPM12 }, new[] { lblPV7, lblPV8, lblPV9, lblPV10, lblPV11, lblPV12 }),
                $"LoiNhuan_{DateTime.Now:yyyyMMdd}.csv");
            btnBestExportCsv.Click += (_, _) => MoneyHelper.ExportGridToCsv(dgvBestSellers, $"SanPhamBanChay_{DateTime.Now:yyyyMMdd}.csv");
            btnInvExportCsv.Click += (_, _) => MoneyHelper.ExportGridToCsv(dgvInventory, $"TonKho_{DateTime.Now:yyyyMMdd}.csv");
        }

        private static void KeepValidRange(DateTimePicker start, DateTimePicker end)
        {
            if (end.Value.Date < start.Value.Date)
            {
                end.Value = start.Value;
            }
        }

        private static bool ValidateRange(DateTimePicker start, DateTimePicker end)
        {
            if (start.Value.Date > end.Value.Date)
            {
                MessageBox.Show("Ngày bắt đầu không được lớn hơn ngày kết thúc.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                start.Focus();
                return false;
            }
            return true;
        }

        private void BtnRevStatistic_Click(object? sender, EventArgs e)
        {
            if (!ValidateRange(dtpRevStart, dtpRevEnd))
            {
                return;
            }

            MessageBox.Show(
                $"Doanh thu từ {dtpRevStart.Value:dd/MM/yyyy} đến {dtpRevEnd.Value:dd/MM/yyyy}:\n" +
                $"Tổng doanh thu: {lblRevTotalValue.Text}\nTổng số hóa đơn: {lblRevOrdersValue.Text}",
                "Thống kê doanh thu", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BtnProfitStatistic_Click(object? sender, EventArgs e)
        {
            if (!ValidateRange(dtpProfitStart, dtpProfitEnd))
            {
                return;
            }

            var revenue = MoneyHelper.Parse(lblProfitRevValue.Text);
            var cost = MoneyHelper.Parse(lblProfitCostValue.Text);
            lblProfitNetValue.Text = MoneyHelper.ToMoney(revenue - cost);

            MessageBox.Show(
                $"Lợi nhuận từ {dtpProfitStart.Value:dd/MM/yyyy} đến {dtpProfitEnd.Value:dd/MM/yyyy}:\n" +
                $"Doanh thu: {lblProfitRevValue.Text}\nGiá vốn: {lblProfitCostValue.Text}\nLợi nhuận: {lblProfitNetValue.Text}",
                "Thống kê lợi nhuận", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BtnBestStatistic_Click(object? sender, EventArgs e)
        {
            var rows = dgvBestSellers.Rows.Cast<DataGridViewRow>()
                .Select(r => r.Cells.Cast<DataGridViewCell>().Select(c => c.Value?.ToString() ?? string.Empty).ToArray())
                .OrderByDescending(v => MoneyHelper.Parse(v[colBestRevenue.Index]))
                .ToList();

            dgvBestSellers.Rows.Clear();
            for (var i = 0; i < rows.Count; i++)
            {
                rows[i][colBestRank.Index] = (i + 1).ToString();
                dgvBestSellers.Rows.Add(rows[i]);
            }

            grpBestGrid.Text = $"Top {rows.Count} sản phẩm bán chạy nhất - {cboBestSellerPeriod.Text}";
        }

        private void FilterInventory()
        {
            dgvInventory.CurrentCell = null;
            foreach (DataGridViewRow row in dgvInventory.Rows)
            {
                var qty = MoneyHelper.ParseInt(row.Cells[colInvStockQty.Index].Value?.ToString());
                row.Visible = cboInventoryFilter.SelectedIndex switch
                {
                    1 => qty >= 5,
                    2 => qty > 0 && qty < 5,
                    3 => qty == 0,
                    _ => true
                };
            }
        }

        private static IEnumerable<string[]> BuildMonthlyRows(string valueHeader, Label[] months, Label[] values)
        {
            yield return new[] { "Tháng", valueHeader };
            for (var i = 0; i < months.Length; i++)
            {
                yield return new[] { months[i].Text, values[i].Text };
            }
        }
    }
}
