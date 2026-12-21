namespace _6551071031_TranTienHop_QLDienThoaiLaptop.Helpers
{
    internal sealed class ProductItem
    {
        public required string Id { get; init; }
        public required string Name { get; set; }
        public required string DeviceType { get; set; }
        public required string Brand { get; set; }
        public required string Cpu { get; set; }
        public required string Ram { get; set; }
        public required string Storage { get; set; }
        public decimal ImportPrice { get; set; }
        public decimal SellingPrice { get; set; }
        public int WarrantyMonths { get; set; }
        public string? ImageFileName { get; set; }

        public string WarrantyText => $"{WarrantyMonths} tháng";
    }

    /// <summary>
    /// Danh mục sản phẩm dùng chung toàn ứng dụng, gắn với thư mục ảnh images/.
    /// </summary>
    internal static class ProductCatalog
    {
        private static readonly object Sync = new();
        private static readonly List<ProductItem> Items = CreateInitialCatalog();

        private static List<ProductItem> CreateInitialCatalog() =>
        [
            new() { Id = "SP001", Name = "iPhone 14 128GB", DeviceType = "Điện thoại", Brand = "Apple", Cpu = "Apple A15 Bionic", Ram = "6 GB", Storage = "128 GB", ImportPrice = 14_500_000, SellingPrice = 16_990_000, WarrantyMonths = 12, ImageFileName = "ip14.jpg" },
            new() { Id = "SP002", Name = "iPhone 14 Pro Max 256GB", DeviceType = "Điện thoại", Brand = "Apple", Cpu = "Apple A16 Bionic", Ram = "6 GB", Storage = "256 GB", ImportPrice = 21_500_000, SellingPrice = 24_990_000, WarrantyMonths = 12, ImageFileName = "ip14promax.jpg" },
            new() { Id = "SP003", Name = "iPhone 15 128GB", DeviceType = "Điện thoại", Brand = "Apple", Cpu = "Apple A16 Bionic", Ram = "6 GB", Storage = "128 GB", ImportPrice = 17_200_000, SellingPrice = 19_990_000, WarrantyMonths = 12, ImageFileName = "ip15.png" },
            new() { Id = "SP004", Name = "iPhone 15 Pro Max 256GB", DeviceType = "Điện thoại", Brand = "Apple", Cpu = "Apple A17 Pro", Ram = "8 GB", Storage = "256 GB", ImportPrice = 25_800_000, SellingPrice = 29_490_000, WarrantyMonths = 12, ImageFileName = "ip15promax.jpg" },
            new() { Id = "SP005", Name = "iPhone 16 128GB", DeviceType = "Điện thoại", Brand = "Apple", Cpu = "Apple A18", Ram = "8 GB", Storage = "128 GB", ImportPrice = 19_500_000, SellingPrice = 22_490_000, WarrantyMonths = 12, ImageFileName = "ip16.jpg" },
            new() { Id = "SP006", Name = "iPhone 16 Pro Max 256GB", DeviceType = "Điện thoại", Brand = "Apple", Cpu = "Apple A18 Pro", Ram = "8 GB", Storage = "256 GB", ImportPrice = 29_500_000, SellingPrice = 32_990_000, WarrantyMonths = 12, ImageFileName = "ip16promax.png" },
            new() { Id = "SP007", Name = "iPhone 17 256GB", DeviceType = "Điện thoại", Brand = "Apple", Cpu = "Apple A19", Ram = "8 GB", Storage = "256 GB", ImportPrice = 21_900_000, SellingPrice = 24_990_000, WarrantyMonths = 12, ImageFileName = "ip17.png" },
            new() { Id = "SP008", Name = "iPhone 18 256GB", DeviceType = "Điện thoại", Brand = "Apple", Cpu = "Apple A20", Ram = "12 GB", Storage = "256 GB", ImportPrice = 23_500_000, SellingPrice = 26_990_000, WarrantyMonths = 12, ImageFileName = "ip18.jpg" },
            new() { Id = "SP009", Name = "iPhone 18 Pro Max 512GB", DeviceType = "Điện thoại", Brand = "Apple", Cpu = "Apple A20 Pro", Ram = "12 GB", Storage = "512 GB", ImportPrice = 34_500_000, SellingPrice = 38_990_000, WarrantyMonths = 12, ImageFileName = "ip18promax.png" },
            new() { Id = "SP010", Name = "iPhone SE (2020) 64GB", DeviceType = "Điện thoại", Brand = "Apple", Cpu = "Apple A13 Bionic", Ram = "3 GB", Storage = "64 GB", ImportPrice = 6_200_000, SellingPrice = 7_990_000, WarrantyMonths = 12, ImageFileName = "ipse2020.jpg" },
            new() { Id = "SP011", Name = "MacBook Air M3 13 inch 16GB/512GB", DeviceType = "Laptop", Brand = "Apple", Cpu = "Apple M3", Ram = "16 GB", Storage = "512 GB", ImportPrice = 28_900_000, SellingPrice = 32_490_000, WarrantyMonths = 12, ImageFileName = "mkairM3.png" },
            new() { Id = "SP012", Name = "MacBook Air M4 13 inch 16GB/512GB", DeviceType = "Laptop", Brand = "Apple", Cpu = "Apple M4", Ram = "16 GB", Storage = "512 GB", ImportPrice = 31_500_000, SellingPrice = 34_990_000, WarrantyMonths = 12, ImageFileName = "mkairM4.jpg" },
            new() { Id = "SP013", Name = "MacBook Pro 14 M3 16GB/512GB", DeviceType = "Laptop", Brand = "Apple", Cpu = "Apple M3", Ram = "16 GB", Storage = "512 GB", ImportPrice = 37_500_000, SellingPrice = 41_990_000, WarrantyMonths = 12, ImageFileName = "mkM3.png" },
            new() { Id = "SP014", Name = "MacBook Pro 14 M4 16GB/512GB", DeviceType = "Laptop", Brand = "Apple", Cpu = "Apple M4", Ram = "16 GB", Storage = "512 GB", ImportPrice = 39_900_000, SellingPrice = 44_990_000, WarrantyMonths = 24, ImageFileName = "mkproM4.png" },
            new() { Id = "SP015", Name = "MacBook Pro 16 M5 24GB/1TB", DeviceType = "Laptop", Brand = "Apple", Cpu = "Apple M5", Ram = "24 GB", Storage = "1 TB", ImportPrice = 54_000_000, SellingPrice = 59_990_000, WarrantyMonths = 24, ImageFileName = "mpproM5.png" }
        ];

        public static IReadOnlyList<ProductItem> GetAll()
        {
            lock (Sync)
            {
                return Items.ToList();
            }
        }

        public static ProductItem? FindById(string? id)
        {
            if (string.IsNullOrWhiteSpace(id))
            {
                return null;
            }

            lock (Sync)
            {
                return Items.FirstOrDefault(p => p.Id.Equals(id.Trim(), StringComparison.OrdinalIgnoreCase));
            }
        }

        public static void AddOrUpdate(ProductItem item)
        {
            lock (Sync)
            {
                var index = Items.FindIndex(p => p.Id.Equals(item.Id, StringComparison.OrdinalIgnoreCase));
                if (index >= 0)
                {
                    item.ImageFileName ??= Items[index].ImageFileName;
                    Items[index] = item;
                }
                else
                {
                    Items.Add(item);
                }
            }
        }

        public static bool Remove(string id)
        {
            lock (Sync)
            {
                var index = Items.FindIndex(p => p.Id.Equals(id, StringComparison.OrdinalIgnoreCase));
                if (index < 0)
                {
                    return false;
                }

                Items.RemoveAt(index);
                return true;
            }
        }

        public static string GetStockStatus(int stockQty) =>
            stockQty <= 0 ? "Hết hàng" : stockQty <= 2 ? "Sắp hết" : "Còn hàng";

        public static string? ResolveImagePath(string? imageFileName)
        {
            if (string.IsNullOrWhiteSpace(imageFileName))
            {
                return null;
            }

            string[] searchRoots =
            [
                Path.Combine(AppContext.BaseDirectory, "images"),
                Path.Combine(Directory.GetCurrentDirectory(), "images")
            ];

            foreach (var root in searchRoots)
            {
                var fullPath = Path.Combine(root, imageFileName);
                if (File.Exists(fullPath))
                {
                    return fullPath;
                }
            }

            return null;
        }

        public static Image? LoadImage(string? imageFileName)
        {
            var path = ResolveImagePath(imageFileName);
            if (path == null)
            {
                return null;
            }

            try
            {
                using var stream = File.OpenRead(path);
                using var temp = Image.FromStream(stream);
                return new Bitmap(temp);
            }
            catch
            {
                return null;
            }
        }
    }
}
