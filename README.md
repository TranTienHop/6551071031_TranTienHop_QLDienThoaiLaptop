# TechStore Manager — Ứng dụng Quản lý Cửa hàng Điện thoại & Laptop

## Thông tin sinh viên
* **Họ và tên:** Trần Tiến Hợp
* **MSSV:** 6551071031
* **Tên Repository:** `6551071031_TranTienHop_TechStoreManager`
* **Công nghệ sử dụng:** C# (.NET 8), Windows Forms (`WinForms`), SQLite (`Microsoft.Data.Sqlite`)

---

## Mô tả ngắn gọn
**TechStore Manager** là ứng dụng desktop hỗ trợ cửa hàng kinh doanh điện thoại và laptop quản lý tập trung toàn bộ quy trình bán lẻ: từ nhập kho thiết bị, quản lý danh mục sản phẩm (cấu hình, giá nhập, giá bán, tồn kho, thời hạn bảo hành), lập hóa đơn bán hàng tự động trừ tồn kho cho đến tra cứu bảo hành khách hàng và thống kê doanh thu. Dữ liệu được lưu trữ bền vững bằng cơ sở dữ liệu quan hệ **SQLite**.

---

## Danh sách các chức năng dự kiến
1. **Đăng nhập & Phân quyền cơ bản (`FrmLogin`):** Xác thực tài khoản nhân viên/quản lý trước khi truy cập hệ thống.
2. **Tổng quan & Điều hướng (`FrmMain`):** Hiển thị các chỉ số nhanh (tổng mẫu máy, số lượng tồn kho, đơn hàng trong ngày, doanh thu tháng), cảnh báo thiết bị sắp hết hàng và thanh điều hướng đến các phân hệ.
3. **Quản lý danh mục Điện thoại & Laptop (`FrmProductList`, `FrmProductDetail`):**
   * Thêm mới, cập nhật, xóa thông tin thiết bị (Mã SP, Tên máy, Loại thiết bị, Hãng sản xuất, Cấu hình chi tiết, Giá nhập, Giá bán, Số lượng tồn, Thời hạn bảo hành).
   * Tìm kiếm nhanh theo mã/tên máy; lọc theo loại (Điện thoại/Laptop), hãng sản xuất và trạng thái tồn kho.
4. **Quản lý Nhập kho (`FrmStockIn`):** Lập phiếu nhập hàng từ nhà cung cấp, ghi nhận số lượng và đơn giá nhập, tự động cộng dồn số lượng tồn kho.
5. **Bán hàng & Lập hóa đơn (`FrmSalesOrder`):** Tạo hóa đơn bán lẻ cho khách hàng, kiểm tra tồn kho hợp lệ, tính tổng tiền thanh toán và tự động trừ số lượng tồn kho sau khi xuất hóa đơn.
6. **Quản lý Khách hàng & Bảo hành (`FrmCustomer`):** Lưu trữ thông tin khách hàng, xem lịch sử mua thiết bị và tra cứu thời hạn bảo hành theo số điện thoại hoặc mã hóa đơn.
7. **Thống kê & Xuất báo cáo (`FrmReport`):** Thống kê doanh thu, lợi nhuận theo khoảng thời gian, danh sách sản phẩm bán chạy, hàng tồn kho thấp và hỗ trợ xuất báo cáo ra file CSV.

---

## Cấu trúc thư mục dự án
```text
TechStoreManager/
├── Forms/          # Giao diện 8 màn hình chức năng (WinForms)
├── Models/         # Các lớp thực thể (Account, Product, Customer, Order, StockReceipt)
├── Services/       # Kết nối và khởi tạo cơ sở dữ liệu SQLite (DatabaseService)
├── Data/           # File cơ sở dữ liệu cục bộ (techstore.db)
├── Program.cs      # Điểm khởi chạy ứng dụng
└── README.md       # Tài liệu giới thiệu dự án

<img width="1917" height="1078" alt="image" src="https://github.com/user-attachments/assets/f40a9b90-f739-431b-bdca-91ae4bbc5033" />

<img width="1917" height="1078" alt="image" src="https://github.com/user-attachments/assets/59dc69bb-2f4b-497d-b550-da40f54f2897" />
