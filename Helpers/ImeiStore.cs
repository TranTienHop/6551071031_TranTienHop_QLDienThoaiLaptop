namespace _6551071031_TranTienHop_QLDienThoaiLaptop.Helpers
{
    internal enum DeviceUnitStatus
    {
        InStock,
        Sold
    }

    internal sealed class DeviceUnit
    {
        public required string Imei { get; init; }
        public required string ProductId { get; init; }
        public required string ProductName { get; init; }
        public int WarrantyMonths { get; init; }
        public DeviceUnitStatus Status { get; set; } = DeviceUnitStatus.InStock;
        public DateTime ImportDate { get; set; } = DateTime.Today;
        public DateTime? SoldDate { get; set; }
        public string? InvoiceId { get; set; }
        public string? CustomerName { get; set; }
        public string? CustomerPhone { get; set; }

        public DateTime? WarrantyExpiryDate =>
            SoldDate?.AddMonths(WarrantyMonths);

        public string WarrantyStatusText
        {
            get
            {
                if (Status != DeviceUnitStatus.Sold || WarrantyExpiryDate is null)
                {
                    return "Chưa bán";
                }

                return WarrantyExpiryDate.Value.Date >= DateTime.Today
                    ? "Còn bảo hành"
                    : "Hết bảo hành";
            }
        }
    }

    /// <summary>
    /// Kho thiết bị theo IMEI/serial dùng chung toàn app.
    /// Mỗi IMEI chỉ tồn tại một lần và chỉ được bán một lần.
    /// </summary>
    internal static class ImeiStore
    {
        private static readonly object Sync = new();
        private static readonly Dictionary<string, DeviceUnit> Units = new(StringComparer.OrdinalIgnoreCase);

        static ImeiStore()
        {
            Seed();
        }

        public static string Normalize(string? imei) => (imei ?? string.Empty).Trim().ToUpperInvariant();

        public static bool IsValidFormat(string imei)
        {
            var value = Normalize(imei);
            return value.Length is >= 8 and <= 20
                   && value.All(c => char.IsLetterOrDigit(c) || c == '-');
        }

        public static int GetWarrantyMonths(string productId) =>
            ProductCatalog.FindById(productId)?.WarrantyMonths ?? 12;

        public static string GetProductName(string productId) =>
            ProductCatalog.FindById(productId)?.Name ?? productId;

        public static DeviceUnit? Find(string? imei)
        {
            var key = Normalize(imei);
            if (key.Length == 0)
            {
                return null;
            }

            lock (Sync)
            {
                return Units.TryGetValue(key, out var unit) ? unit : null;
            }
        }

        public static bool Exists(string? imei) => Find(imei) != null;

        public static int CountAvailable(string productId)
        {
            lock (Sync)
            {
                return Units.Values.Count(u =>
                    u.Status == DeviceUnitStatus.InStock
                    && u.ProductId.Equals(productId, StringComparison.OrdinalIgnoreCase));
            }
        }

        public static IReadOnlyList<DeviceUnit> GetAvailable(string productId)
        {
            lock (Sync)
            {
                return Units.Values
                    .Where(u => u.Status == DeviceUnitStatus.InStock
                                && u.ProductId.Equals(productId, StringComparison.OrdinalIgnoreCase))
                    .OrderBy(u => u.Imei)
                    .ToList();
            }
        }

        public static IReadOnlyList<DeviceUnit> GetSoldByPhone(string phoneDigits)
        {
            lock (Sync)
            {
                return Units.Values
                    .Where(u => u.Status == DeviceUnitStatus.Sold
                                && DigitsOnly(u.CustomerPhone) == phoneDigits)
                    .OrderByDescending(u => u.SoldDate)
                    .ToList();
            }
        }

        public static IReadOnlyList<DeviceUnit> GetSoldByInvoice(string invoiceId)
        {
            lock (Sync)
            {
                return Units.Values
                    .Where(u => u.Status == DeviceUnitStatus.Sold
                                && string.Equals(u.InvoiceId, invoiceId, StringComparison.OrdinalIgnoreCase))
                    .OrderByDescending(u => u.SoldDate)
                    .ToList();
            }
        }

        /// <summary>Thêm máy vào kho khi nhập hàng. Trả về null nếu thành công, ngược lại là thông báo lỗi.</summary>
        public static string? TryAdd(string imei, string productId, string productName, DateTime importDate)
        {
            var key = Normalize(imei);
            if (!IsValidFormat(key))
            {
                return "IMEI/Serial không hợp lệ (8-20 ký tự chữ/số).";
            }

            lock (Sync)
            {
                if (Units.ContainsKey(key))
                {
                    return $"IMEI/Serial \"{key}\" đã tồn tại trong hệ thống.";
                }

                Units[key] = new DeviceUnit
                {
                    Imei = key,
                    ProductId = productId,
                    ProductName = string.IsNullOrWhiteSpace(productName) ? GetProductName(productId) : productName,
                    WarrantyMonths = GetWarrantyMonths(productId),
                    Status = DeviceUnitStatus.InStock,
                    ImportDate = importDate.Date
                };
            }

            return null;
        }

        /// <summary>Đánh dấu bán. Mỗi IMEI chỉ bán được 1 lần.</summary>
        public static string? TrySell(
            string imei,
            string invoiceId,
            string customerName,
            string customerPhone,
            DateTime soldDate)
        {
            var key = Normalize(imei);
            lock (Sync)
            {
                if (!Units.TryGetValue(key, out var unit))
                {
                    return $"Không tìm thấy IMEI/Serial \"{key}\" trong kho.";
                }

                if (unit.Status == DeviceUnitStatus.Sold)
                {
                    return $"IMEI/Serial \"{key}\" đã được bán trước đó (hóa đơn {unit.InvoiceId}). Mỗi IMEI chỉ bán 1 lần.";
                }

                unit.Status = DeviceUnitStatus.Sold;
                unit.SoldDate = soldDate;
                unit.InvoiceId = invoiceId;
                unit.CustomerName = customerName;
                unit.CustomerPhone = customerPhone;
            }

            return null;
        }

        private static void Seed()
        {
            // Tồn kho mẫu theo IMEI/Serial cho 15 sản phẩm tương ứng thư mục images/
            TryAdd("356938103001001", "SP001", "iPhone 14 128GB", new DateTime(2026, 11, 1));
            TryAdd("356938103001002", "SP001", "iPhone 14 128GB", new DateTime(2026, 11, 1));
            TryAdd("356938103002001", "SP002", "iPhone 14 Pro Max 256GB", new DateTime(2026, 11, 2));
            TryAdd("356938103002002", "SP002", "iPhone 14 Pro Max 256GB", new DateTime(2026, 11, 2));
            TryAdd("356938103003001", "SP003", "iPhone 15 128GB", new DateTime(2026, 11, 3));
            TryAdd("356938103003002", "SP003", "iPhone 15 128GB", new DateTime(2026, 11, 3));
            TryAdd("356938103004001", "SP004", "iPhone 15 Pro Max 256GB", new DateTime(2026, 11, 4));
            TryAdd("356938103004002", "SP004", "iPhone 15 Pro Max 256GB", new DateTime(2026, 11, 4));
            TryAdd("356938103005001", "SP005", "iPhone 16 128GB", new DateTime(2026, 11, 5));
            TryAdd("356938103005002", "SP005", "iPhone 16 128GB", new DateTime(2026, 11, 5));
            TryAdd("356938103006001", "SP006", "iPhone 16 Pro Max 256GB", new DateTime(2026, 11, 6));
            TryAdd("356938103006002", "SP006", "iPhone 16 Pro Max 256GB", new DateTime(2026, 11, 6));
            TryAdd("356938103006003", "SP006", "iPhone 16 Pro Max 256GB", new DateTime(2026, 11, 6));
            TryAdd("356938103007001", "SP007", "iPhone 17 256GB", new DateTime(2026, 11, 7));
            TryAdd("356938103008001", "SP008", "iPhone 18 256GB", new DateTime(2026, 11, 8));
            TryAdd("356938103009001", "SP009", "iPhone 18 Pro Max 512GB", new DateTime(2026, 11, 9));
            TryAdd("356938103010001", "SP010", "iPhone SE (2020) 64GB", new DateTime(2026, 11, 10));
            TryAdd("C02YQ0AIR001", "SP011", "MacBook Air M3 13 inch 16GB/512GB", new DateTime(2026, 11, 11));
            TryAdd("C02YQ0AIR003", "SP011", "MacBook Air M3 13 inch 16GB/512GB", new DateTime(2026, 11, 11));
            TryAdd("C02YQ0AIRM401", "SP012", "MacBook Air M4 13 inch 16GB/512GB", new DateTime(2026, 11, 12));
            TryAdd("C02YQ0MBPM301", "SP013", "MacBook Pro 14 M3 16GB/512GB", new DateTime(2026, 11, 13));
            TryAdd("C02YQ0MBPM401", "SP014", "MacBook Pro 14 M4 16GB/512GB", new DateTime(2026, 11, 14));
            TryAdd("C02YQ0MBPM501", "SP015", "MacBook Pro 16 M5 24GB/1TB", new DateTime(2026, 11, 15));

            // Máy đã bán — tra cứu BH theo IMEI / hóa đơn / SĐT (còn hạn + hết hạn)
            // KH001 — 3 máy (1 hết BH, 2 còn BH); có HD-261207-01 khớp Dashboard
            TryAdd("356938103019901", "SP006", "iPhone 16 Pro Max 256GB", new DateTime(2026, 9, 1));
            TrySell("356938103019901", "HD-261015-01", "Nguyễn Minh Tuấn", "0909123456", new DateTime(2026, 10, 15));

            TryAdd("C02YQ0AIR999", "SP011", "MacBook Air M3 13 inch 16GB/512GB", new DateTime(2025, 2, 1));
            TrySell("C02YQ0AIR999", "HD-250302-01", "Nguyễn Minh Tuấn", "0909123456", new DateTime(2025, 3, 2));

            TryAdd("C02YQ0MBPM499", "SP014", "MacBook Pro 14 M4 16GB/512GB", new DateTime(2026, 10, 1));
            TrySell("C02YQ0MBPM499", "HD-261120-01", "Nguyễn Minh Tuấn", "0909123456", new DateTime(2026, 11, 20));

            TryAdd("356938103019902", "SP006", "iPhone 16 Pro Max 256GB", new DateTime(2026, 11, 20));
            TrySell("356938103019902", "HD-261207-01", "Nguyễn Minh Tuấn", "0909123456", new DateTime(2026, 12, 7));

            // KH002..KH005 — khớp Dashboard HD-261207-02..05
            TryAdd("C02YQ0AIR002", "SP011", "MacBook Air M3 13 inch 16GB/512GB", new DateTime(2026, 11, 20));
            TrySell("C02YQ0AIR002", "HD-261207-02", "Trần Thị Lan Anh", "0912345678", new DateTime(2026, 12, 7));

            TryAdd("C02YQ0ABCDEF9", "SP013", "MacBook Pro 14 M3 16GB/512GB", new DateTime(2026, 11, 20));
            TrySell("C02YQ0ABCDEF9", "HD-261207-03", "Lê Hoàng Nam", "0988776655", new DateTime(2026, 12, 7));

            TryAdd("356938103022099", "SP004", "iPhone 15 Pro Max 256GB", new DateTime(2026, 11, 20));
            TrySell("356938103022099", "HD-261207-04", "Phạm Quốc Bảo", "0934555222", new DateTime(2026, 12, 7));

            TryAdd("861234567890199", "SP005", "iPhone 16 128GB", new DateTime(2026, 11, 20));
            TrySell("861234567890199", "HD-261207-05", "Võ Ngọc Hân", "0977889900", new DateTime(2026, 12, 7));
        }

        private static string DigitsOnly(string? text) =>
            new((text ?? string.Empty).Where(char.IsDigit).ToArray());
    }
}
