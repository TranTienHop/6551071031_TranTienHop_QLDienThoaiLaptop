# TechStoreManager - Hệ thống Quản lý Cửa hàng Điện thoại & Laptop

Hệ thống quản lý bán hàng, nhập kho, bảo hành và nhân sự dành cho cửa hàng kinh doanh thiết bị công nghệ (Điện thoại & Laptop), được phát triển trên nền tảng **Windows Forms (.NET 10)**.

---

## 📌 Thông tin sinh viên

- **Họ và tên:** Trần Tiến Hợp

- **Tên Repository:** `TranTienHop_QLDienThoaiLaptop`
- **Công nghệ sử dụng:**
  - Ngôn ngữ: **C# (.NET 10.0 Windows)**
  - Giao diện: **Windows Forms (WinForms)**
  - Thư viện đi kèm: `Microsoft.Data.Sqlite`

---

## 📝 Mô tả ngắn gọn

**TechStoreManager** là ứng dụng desktop hỗ trợ cửa hàng kinh doanh điện thoại và laptop quản lý tập trung quy trình bán lẻ:

- **Quản lý danh mục thiết bị:** Quản lý thông tin, cấu hình, giá nhập, giá bán, thời hạn bảo hành và hình ảnh sản phẩm.
- **Nhập kho theo IMEI/Serial:** Ghi nhận từng máy nhập kho, tự động cộng dồn tồn kho và kiểm tra trùng IMEI/Serial.
- **Bán hàng & Hóa đơn:** Hiển thị thẻ sản phẩm kèm hình ảnh, chọn máy theo IMEI, tính chiết khấu, trừ tồn kho tự động và xuất/in hóa đơn.
- **Khách hàng & Bảo hành:** Lưu thông tin khách hàng và tra cứu thời hạn bảo hành theo SĐT, IMEI hoặc mã hóa đơn.
- **Quản lý nhân viên:** Thêm, sửa, xóa, lọc theo vai trò và quản lý trạng thái tài khoản đăng nhập.
- **Thống kê & Báo cáo:** Theo dõi doanh thu, lợi nhuận, sản phẩm bán chạy, tồn kho và xuất báo cáo ra file CSV.

---

## 🚀 Danh sách các chức năng chính

### 1. Đăng nhập (`FrmLogin`)
- Xác thực tài khoản qua `EmployeeStore`, hỗ trợ ghi nhớ tên đăng nhập và bật/tắt **Hiện mật khẩu**.
- Tài khoản mẫu: `admin / 123` (Quản trị viên) | `nhanvien / 123` (Nhân viên bán hàng).

### 2. Tổng quan & Điều hướng (`FrmMain`, `UcDashboard`)
- Hiển thị thông tin nhân viên đang đăng nhập, vai trò và điều hướng giữa các màn hình chức năng.
- Xem nhanh các đơn hàng gần đây và danh sách sản phẩm sắp hết hàng trên Dashboard.

### 3. Quản lý danh mục Điện thoại & Laptop (`UcProductList`, `FrmProductDetail`)
- Thêm mới, cập nhật, xóa thông tin thiết bị (Mã SP, Tên máy, Loại thiết bị, Hãng sản xuất, CPU, RAM, Bộ nhớ, Giá nhập, Giá bán, Thời hạn bảo hành).
- Tìm kiếm nhanh theo mã/tên máy; lọc theo loại thiết bị, hãng sản xuất và trạng thái tồn kho.

### 4. Quản lý Nhập kho (`UcStockIn`)
- Lập phiếu nhập hàng từ nhà cung cấp, chọn sản phẩm và nhập từng mã IMEI/Serial.
- Tự động kiểm tra định dạng và chống trùng IMEI/Serial, cập nhật tồn kho vào `ImeiStore`.

### 5. Bán hàng & Lập hóa đơn (`UcSalesOrder`)
- Hiển thị danh mục sản phẩm dạng thẻ kèm ảnh từ thư mục `images/`, lọc theo tên và loại thiết bị.
- Chọn IMEI/Serial cụ thể khi thêm vào giỏ, tính tổng tiền/chiết khấu, thanh toán và in/xuất hóa đơn.

### 6. Quản lý Khách hàng & Bảo hành (`UcCustomer`)
- Thêm, sửa, xóa, xem chi tiết thông tin khách hàng.
- Tra cứu lịch sử mua hàng và trạng thái bảo hành theo SĐT, IMEI hoặc mã hóa đơn.

### 7. Quản lý Nhân viên (`UcEmployee`)
- Thêm, sửa, xóa nhân viên, phân vai trò (`Quản trị viên`, `Nhân viên bán hàng`, `Nhân viên kho`) và khóa/mở tài khoản.
- Đồng bộ trực tiếp với màn hình đăng nhập `FrmLogin`.

### 8. Thống kê & Xuất báo cáo (`UcReport`)
- Thống kê doanh thu, lợi nhuận theo khoảng thời gian, sản phẩm bán chạy và tình trạng tồn kho.
- Hỗ trợ xuất bảng thống kê ra file `.csv`.

---

## 🛠️ Yêu cầu hệ thống

- **Hệ điều hành:** Windows 10 / 11 (64-bit)
<<<<<<< HEAD
- **Runtime:** [.NET 10.0 Desktop Runtime](https://dotnet.microsoft.com/en-us/download/dotnet/10.0)
=======
- **Runtime:** [.NET 10.0 Desktop Runtime](https://dotnet.microsoft.com/en-us/download/dotnet/10.0) (hoặc chạy bản đóng gói kèm runtime nếu có)
>>>>>>> a9ef36a (Update buoi 3)
- **Công cụ phát triển:** Visual Studio 2022 / 2026 (workload `.NET Desktop Development`)

---

## ⚙️ Hướng dẫn cài đặt & Chạy ứng dụng

1. **Clone repository về máy:**
   ```bash
   git clone https://github.com/TranTienHop/6551071031_TranTienHop_QLDienThoaiLaptop.git
   cd 6551071031_TranTienHop_QLDienThoaiLaptop
   ```

2. **Mở dự án:**
   - Mở file `6551071031_TranTienHop_QLDienThoaiLaptop.slnx` bằng **Visual Studio**.

3. **Khôi phục thư viện & Chạy ứng dụng:**
   - Nhấn `F5` (hoặc chạy lệnh `dotnet run` trong thư mục dự án).

---

## 📁 Cấu trúc thư mục dự án

```text
├── Forms/
│   ├── FrmLogin.cs              # Màn hình đăng nhập
│   ├── FrmMain.cs               # Màn hình chính & thanh điều hướng
│   └── FrmProductDetail.cs      # Hộp thoại thêm/sửa sản phẩm
├── UserControls/
│   ├── UcDashboard.cs           # Trang tổng quan
│   ├── UcProductList.cs         # Quản lý sản phẩm
│   ├── UcStockIn.cs             # Nhập kho theo IMEI/Serial
│   ├── UcSalesOrder.cs          # Bán hàng & lập hóa đơn
│   ├── UcCustomer.cs            # Khách hàng & tra cứu bảo hành
│   ├── UcEmployee.cs            # Quản lý nhân viên
│   └── UcReport.cs              # Thống kê & xuất CSV
├── Helpers/
│   ├── ProductCatalog.cs        # Danh mục sản phẩm & tải ảnh
│   ├── ImeiStore.cs             # Kho máy theo IMEI/Serial
│   ├── EmployeeStore.cs         # Danh sách & xác thực nhân viên
│   └── MoneyHelper.cs           # Định dạng tiền tệ & xuất CSV
├── images/                      # Ảnh sản phẩm hiển thị trên giao diện
├── Program.cs                   # Điểm khởi chạy ứng dụng (FrmLogin)
<<<<<<< HEAD
├── TranTienHop_QLDienThoaiLaptop.csproj
├── TranTienHop_QLDienThoaiLaptop.slnx
=======
├── 6551071031_TranTienHop_QLDienThoaiLaptop.csproj
├── 6551071031_TranTienHop_QLDienThoaiLaptop.slnx
>>>>>>> a9ef36a (Update buoi 3)
└── README.md
```
```
