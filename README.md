# TechStoreManager - Hệ thống Quản lý Cửa hàng Điện thoại & Laptop

Hệ thống quản lý bán lẻ, nhập kho và bảo hành dành cho cửa hàng kinh doanh thiết bị công nghệ (Điện thoại & Laptop), được phát triển trên nền tảng Windows Forms (.NET 8) và cơ sở dữ liệu SQLite.

---

## 📌 Thông tin sinh viên

- **Họ và tên:** Trần Tiến Hợp
- **MSSV:** 6551071031
- **Tên Repository:** `6551071031_TranTienHop_QLDienThoaiLaptop`
- **Công nghệ sử dụng:**
  - Ngôn ngữ: **C# (.NET 8.0)**
  - Giao diện: **Windows Forms (WinForms)**
  - Cơ sở dữ liệu: **SQLite** (`Microsoft.Data.Sqlite`)
  - Kiến trúc: **N-Tier / Layered Architecture** (UI - BLL - DAL)

---

## 📝 Mô tả ngắn gọn

**TechStoreManager** là ứng dụng desktop toàn diện hỗ trợ các cửa hàng kinh doanh điện thoại và laptop quản lý tập trung toàn bộ quy trình bán lẻ:

- **Nhập kho & Quản lý thiết bị:** Quản lý danh mục sản phẩm (cấu hình, giá nhập, giá bán, số lượng tồn kho, thời hạn bảo hành).
- **Bán hàng & Hóa đơn:** Lập hóa đơn tự động trừ tồn kho, tính toán doanh thu và in hóa đơn.
- **Khách hàng & Bảo hành:** Lưu trữ lịch sử mua hàng, tra cứu bảo hành theo số điện thoại hoặc mã hóa đơn.
- **Thống kê & Báo cáo:** Theo dõi doanh thu, lợi nhuận và cảnh báo hàng tồn kho thấp.

Dữ liệu được lưu trữ cục bộ bền vững bằng cơ sở dữ liệu quan hệ **SQLite**, giúp phần mềm hoạt động gọn nhẹ, không cần cài đặt máy chủ phức tạp.

---

## 🚀 Danh sách các chức năng chính

### 1. Đăng nhập & Phân quyền cơ bản (`FrmLogin`)
- Xác thực tài khoản nhân viên / quản lý trước khi truy cập hệ thống.
- Phân quyền thao tác cơ bản giữa Quản trị viên (Admin) và Nhân viên bán hàng.

### 2. Tổng quan & Điều hướng (`FrmMain`)
- Hiển thị các chỉ số nhanh (dashboard): Tổng số máy, lượng tồn kho, đơn hàng trong ngày, doanh thu tháng.
- Cảnh báo thiết bị sắp hết hàng (tồn kho dưới mức tối thiểu).
- Thanh điều hướng (Sidebar/Navigation) mượt mà đến các phân hệ chức năng.

### 3. Quản lý danh mục Điện thoại & Laptop (`FrmProductList`, `FrmProductDetail`)
- Thêm mới, cập nhật, xóa thông tin thiết bị (Mã SP, Tên máy, Loại thiết bị, Hãng sản xuất, Cấu hình chi tiết, Giá nhập, Giá bán, Số lượng tồn, Thời hạn bảo hành).
- Tìm kiếm nhanh theo mã/tên máy; lọc theo loại (Điện thoại/Laptop), hãng sản xuất và trạng thái tồn kho.

### 4. Quản lý Nhập kho (`FrmStockIn`)
- Lập phiếu nhập hàng từ nhà cung cấp.
- Ghi nhận số lượng và đơn giá nhập, tự động cộng dồn số lượng tồn kho.
- Xem lịch sử các đợt nhập kho.

### 5. Bán hàng & Lập hóa đơn (`FrmSalesOrder`)
- Tạo hóa đơn bán lẻ cho khách hàng, hỗ trợ chọn sản phẩm nhanh.
- Kiểm tra số lượng tồn kho hợp lệ trước khi xuất.
- Tính tổng tiền, chiết khấu, tự động trừ số lượng tồn kho sau khi xuất hóa đơn.

### 6. Quản lý Khách hàng & Bảo hành (`FrmCustomer`)
- Lưu trữ thông tin khách hàng (Họ tên, SĐT, Địa chỉ).
- Xem lịch sử mua thiết bị, tra cứu thời hạn bảo hành theo số điện thoại hoặc mã hóa đơn.

### 7. Thống kê & Xuất báo cáo (`FrmReport`)
- Thống kê doanh thu, lợi nhuận theo khoảng thời gian tùy chọn.
- Thống kê danh sách sản phẩm bán chạy, hàng tồn kho thấp cần nhập thêm.
- Hỗ trợ xuất báo cáo, danh sách ra file CSV / Excel.

---

## 🛠️ Yêu cầu hệ thống

- **Hệ điều hành:** Windows 10 / 11 (64-bit)
- **Runtime:** [.NET 8.0 Desktop Runtime](https://dotnet.microsoft.com/en-us/download/dotnet/8.0)
- **Công cụ phát triển:** Visual Studio 2022 (với workload `.NET Desktop Development`)
- **Cơ sở dữ liệu:** SQLite (đi kèm sẵn trong project qua NuGet `Microsoft.Data.Sqlite`)

---

## ⚙️ Hướng dẫn cài đặt & Chạy ứng dụng

1. **Clone repository về máy:**
   ```bash
   git clone [https://github.com/TranTienHop/6551071031_TranTienHop_QLDienThoaiLaptop.git](https://github.com/TranTienHop/6551071031_TranTienHop_QLDienThoaiLaptop.git)
   cd 6551071031_TranTienHop_QLDienThoaiLaptop
   ```

2. **Mở dự án:**
   - Mở file `.sln` bằng **Visual Studio 2022**.

3. **Khôi phục thư viện (Restore NuGet Packages):**
   - Click chuột phải vào Solution -> Chọn **Restore NuGet Packages**.
   - Các gói chính: `Microsoft.Data.Sqlite`, `Dapper` (nếu có), v.v.

4. **Chạy ứng dụng (Run):**
   - Nhấn `F5` hoặc nút **Start / Debug** trên Visual Studio.

---

## 📁 Cấu trúc thư mục dự án (Tham khảo)

```text
├── TechStoreManager/
│   ├── Controllers/ / BLL/  # Xử lý logic nghiệp vụ
│   ├── DAL/ / Data/         # Kết nối & thao tác cơ sở dữ liệu SQLite
│   ├── Models/              # Các đối tượng dữ liệu (Product, Order, Customer,...)
│   ├── Views/ / Forms/      # Các Windows Forms giao diện (FrmMain, FrmLogin,...)
│   ├── Database/            # File CSDL SQLite (.db)
│   ├── Program.cs           # Điểm khởi chạy ứng dụng
│   └── TechStoreManager.csproj
├── TechStoreManager.sln
└── README.md
```
