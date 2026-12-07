namespace _6551071031_TranTienHop_QLDienThoaiLaptop.UserControls
{
    public partial class UcDashboard : UserControl
    {
        public UcDashboard()
        {
            InitializeComponent();
            LoadSampleRows();
        }

        private void LoadSampleRows()
        {
            dgvRecentOrders.Rows.Add("HD-261207-01", "Nguyễn Minh Tuấn", "32.990.000 đ", "Đã thanh toán");
            dgvRecentOrders.Rows.Add("HD-261207-02", "Trần Thị Lan Anh", "28.490.000 đ", "Đã thanh toán");
            dgvRecentOrders.Rows.Add("HD-261207-03", "Lê Hoàng Nam", "45.900.000 đ", "Đã thanh toán");
            dgvRecentOrders.Rows.Add("HD-261207-04", "Phạm Quốc Bảo", "18.790.000 đ", "Chờ giao máy");
            dgvRecentOrders.Rows.Add("HD-261207-05", "Võ Ngọc Hân", "24.500.000 đ", "Đã thanh toán");

            dgvLowStockProducts.Rows.Add("SP004", "MacBook Air M3 13\" 16GB/512GB", "2", "Sắp hết");
            dgvLowStockProducts.Rows.Add("SP011", "iPhone 16 Pro 128GB Titan", "3", "Sắp hết");
            dgvLowStockProducts.Rows.Add("SP019", "Dell XPS 13 9340 Ultra 7", "2", "Sắp hết");
            dgvLowStockProducts.Rows.Add("SP024", "Samsung Galaxy Z Fold6 512GB", "1", "Cảnh báo");
            dgvLowStockProducts.Rows.Add("SP031", "Asus ROG Strix G16 RTX 4060", "4", "Sắp hết");
        }
    }
}
