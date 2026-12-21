namespace _6551071031_TranTienHop_QLDienThoaiLaptop.Helpers
{
    internal sealed class EmployeeItem
    {
        public required string Id { get; init; }
        public required string FullName { get; set; }
        public required string Username { get; set; }
        public required string Password { get; set; }
        public required string Role { get; set; }
        public string Phone { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public bool IsActive { get; set; } = true;

        public string StatusText => IsActive ? "Đang làm" : "Ngừng hoạt động";
    }

    /// <summary>
    /// Kho dữ liệu nhân viên dùng chung cho đăng nhập và quản lý nhân sự.
    /// </summary>
    internal static class EmployeeStore
    {
        private static readonly object Sync = new();
        private static readonly List<EmployeeItem> Items =
        [
            new()
            {
                Id = "NV001",
                FullName = "Trần Tiến Hợp",
                Username = "admin",
                Password = "123",
                Role = "Quản trị viên",
                Phone = "0901 234 567",
                Email = "hop.tran@techstore.vn",
                IsActive = true
            },
            new()
            {
                Id = "NV002",
                FullName = "Nguyễn Văn An",
                Username = "nhanvien",
                Password = "123",
                Role = "Nhân viên bán hàng",
                Phone = "0912 456 789",
                Email = "an.nguyen@techstore.vn",
                IsActive = true
            },
            new()
            {
                Id = "NV003",
                FullName = "Lê Thị Thu Hà",
                Username = "thuha",
                Password = "123",
                Role = "Nhân viên bán hàng",
                Phone = "0934 678 901",
                Email = "ha.le@techstore.vn",
                IsActive = true
            },
            new()
            {
                Id = "NV004",
                FullName = "Phạm Minh Đức",
                Username = "minhduc",
                Password = "123",
                Role = "Nhân viên kho",
                Phone = "0987 654 321",
                Email = "duc.pham@techstore.vn",
                IsActive = true
            }
        ];

        public static IReadOnlyList<EmployeeItem> GetAll()
        {
            lock (Sync)
            {
                return Items.ToList();
            }
        }

        public static EmployeeItem? FindById(string? id)
        {
            if (string.IsNullOrWhiteSpace(id))
            {
                return null;
            }

            lock (Sync)
            {
                return Items.FirstOrDefault(e => e.Id.Equals(id.Trim(), StringComparison.OrdinalIgnoreCase));
            }
        }

        public static EmployeeItem? FindByUsername(string? username)
        {
            if (string.IsNullOrWhiteSpace(username))
            {
                return null;
            }

            lock (Sync)
            {
                return Items.FirstOrDefault(e => e.Username.Equals(username.Trim(), StringComparison.OrdinalIgnoreCase));
            }
        }

        public static (EmployeeItem? Employee, string? Error) Authenticate(string username, string password)
        {
            var employee = FindByUsername(username);
            if (employee == null || employee.Password != password)
            {
                return (null, "Tên đăng nhập hoặc mật khẩu không đúng.");
            }

            if (!employee.IsActive)
            {
                return (null, "Tài khoản nhân viên đã ngừng hoạt động.");
            }

            return (employee, null);
        }

        public static string NextId()
        {
            lock (Sync)
            {
                var max = 0;
                foreach (var item in Items)
                {
                    if (item.Id.StartsWith("NV", StringComparison.OrdinalIgnoreCase)
                        && int.TryParse(item.Id[2..], out var num)
                        && num > max)
                    {
                        max = num;
                    }
                }
                return $"NV{max + 1:000}";
            }
        }

        public static void AddOrUpdate(EmployeeItem item)
        {
            lock (Sync)
            {
                var index = Items.FindIndex(e => e.Id.Equals(item.Id, StringComparison.OrdinalIgnoreCase));
                if (index >= 0)
                {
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
                var index = Items.FindIndex(e => e.Id.Equals(id, StringComparison.OrdinalIgnoreCase));
                if (index < 0)
                {
                    return false;
                }

                Items.RemoveAt(index);
                return true;
            }
        }
    }
}
