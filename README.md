# 🛒 HỆ THỐNG QUẢN LÝ SIÊU THỊ MINI (MINISUPERMARKET SYSTEM)

> **Môn học:** Lập trình Ứng dụng .NET Core (Mã môn: 229162)  
> **Bài thực hành:** Buổi 1–3 – CRUD, JWT phân quyền, SQL Server & EF Core Code-First  
> **Sinh viên thực hiện:** Đào Duy Dũng  
> **MSSV:** 2124110162

---

## 🏗️ 1. Mô hình Kiến trúc Hệ thống (Client - Server)
Dự án gồm 2 project độc lập trong cùng một Solution:
* **`MiniSupermarket.API` (Backend):** ASP.NET Core Web API (.NET 8.0), quản lý dữ liệu, xử lý nghiệp vụ và cung cấp các RESTful API (GET, POST, PUT, DELETE, Search).
* **`MiniSupermarket.WinForms` (Frontend Client):** Windows Forms (.NET 8.0), dùng `HttpClient` và `System.Net.Http.Json` để gọi Web API và hiển thị dữ liệu lên `DataGridView`.

---

## 🛠️ 2. Công nghệ & Công cụ Sử dụng
* **Ngôn ngữ lập trình:** C# (.NET 8.0)
* **Backend:** ASP.NET Core Web API, Controllers, Entity Framework Core (Code-First), SQL Server, LINQ, `async/await`
* **Frontend:** Windows Forms App (.NET 8.0), `System.Net.Http.Json`
* **Kiểm thử API:** Swagger UI (`Swashbuckle.AspNetCore` 6.6.2)
* **Môi trường phát triển:** Visual Studio 2022 trở lên, SQL Server Express & SSMS

---

## 📂 3. Cấu trúc Solution & Các phân hệ đã hoàn thành
```text
Mini-SuperMarket-daoduydung/
├── MiniSupermarket.API/             # Backend Web API
│   ├── Data/                        # SupermarketDbContext (EF Core)
│   ├── Sql/                         # NgocMai.sql và KiemTra.sql
│   ├── Migrations/                  # InitialCreateDatabase, AddCustomersTable, AlignCategoryDescription, InitFullDatabaseWithSeedData, CompleteNgocMaiSeedData
│   ├── Models/
│   │   ├── User.cs                  # Nhân viên & phân quyền
│   │   ├── Category.cs              # Nhóm hàng
│   │   ├── Product.cs               # Sản phẩm & cảnh báo IsLowStock
│   │   ├── Customer.cs              # Khách hàng thân thiết
│   │   ├── Order.cs                 # Hóa đơn bán lẻ
│   │   └── OrderDetail.cs           # Chi tiết hóa đơn
│   ├── Controllers/
│   │   ├── AuthController.cs        # Đăng nhập JWT
│   │   ├── CategoriesController.cs  # CRUD + tìm kiếm (SQL Server)
│   │   ├── ProductsController.cs    # Tra cứu tồn kho (SQL Server)
│   │   ├── OrdersController.cs      # Đọc hóa đơn và chi tiết
│   │   └── CustomersController.cs   # CRUD + trùng SĐT (SQL Server)
│   └── Program.cs                   # Cấu hình DI, EF Core, JWT, Swagger
├── MiniSupermarket.WinForms/        # Frontend WinForms
│   ├── FormLogin.cs                 # Form đăng nhập JWT
│   ├── FormCategoryManagement.cs    # Form nhóm hàng
│   ├── FormCustomerManagement.cs    # Form khách hàng
│   ├── FormStock.cs                 # Form tra cứu tồn kho
│   └── FormOrders.cs                # Form xem hóa đơn
├── Mini-SuperMarket-daoduydung.sln       # Mở bằng Visual Studio
├── Mini-SuperMarket-daoduydung.slnLaunch # Chạy đồng thời API và WinForms
└── README.md                        # Mô tả dự án
```

---

## 🔌 4. Danh sách API
**Base URL:** `https://localhost:7248/api`

| Method | Endpoint | Mô tả |
|---|---|---|
| POST | `/auth/login` | Đăng nhập và cấp JWT Token |
| GET | `/categories` | Lấy tất cả nhóm hàng |
| GET | `/categories/{id}` | Lấy nhóm hàng theo ID |
| GET | `/categories/search?keyword=` | Tìm theo tên |
| POST | `/categories` | Thêm mới (ID tự sinh) |
| PUT | `/categories/{id}` | Cập nhật |
| DELETE | `/categories/{id}` | Xóa (nhóm đang chứa hàng → `409 Conflict`) |
| GET | `/products` | Lấy danh sách sản phẩm / tra cứu tồn kho |
| GET | `/products/with-category` | Lấy danh sách sản phẩm kèm tên danh mục (Eager Loading `.Include`) |
| GET | `/customers` | Lấy tất cả khách hàng |
| GET | `/customers/{id}` | Lấy khách hàng theo ID |
| GET | `/customers/search?keyword=` | Tìm theo tên hoặc SĐT |
| POST | `/customers` | Thêm mới (SĐT trùng → `409 Conflict`) |
| PUT | `/customers/{id}` | Cập nhật (SĐT trùng → `409 Conflict`) |
| DELETE | `/customers/{id}` | Xóa (chỉ Admin) |

**Mã trả về:** `200/201/204` thành công · `400` thiếu/sai dữ liệu · `401` chưa đăng nhập · `403` không đủ quyền · `404` không tìm thấy · `409` trùng SĐT hoặc nhóm đang chứa sản phẩm.

**Model:**
* `User`: `UserId`, `Username`, `PasswordHash`, `FullName`, `Role`, `IsActive`
* `Category`: `CategoryId`, `CategoryName`, `Description`
* `Product`: `ProductId`, `Barcode`, `ProductName`, `Price`, `StockQuantity`, `IsLowStock`, `CategoryId`
* `Customer`: `CustomerId`, `CustomerName`, `PhoneNumber`, `Address`, `RewardPoints`, `MembershipRank`
* `Order`: `OrderId`, `OrderCode`, `CreatedDate`, `CustomerId`, `CashierUsername`, `TotalItems`, `FinalAmount`, `RewardPoints`
* `OrderDetail`: `OrderDetailId`, `OrderId`, `ProductId`, `Quantity`, `UnitPrice`, `LineTotal`

---

## ▶️ 5. Hướng dẫn Chạy chương trình
**Yêu cầu:** Windows 10/11, Visual Studio 2022+ (workload *ASP.NET and web development* + *.NET desktop development*), .NET 8 SDK, SQL Server Express.

1. Giải nén và mở `Mini-SuperMarket-daoduydung.sln` bằng Visual Studio.
2. Trên thanh chạy, chọn cấu hình **Ngọc Mai**, rồi nhấn **F5** để mở API và WinForms. Nếu Visual Studio chưa hiện cấu hình, vào **Configure Startup Projects** và đặt cả hai project là **Start**, với API đứng trước.
3. API dùng HTTPS tại `https://localhost:7248/swagger` và chuẩn bị database trước khi nhận yêu cầu. Đợi Swagger mở rồi đăng nhập bằng `admin` hoặc `cashier`, mật khẩu `123456`.
4. Từ màn hình **Nhóm hàng**, mở **Khách hàng**, **Tồn kho** hoặc **Hóa đơn** theo quyền được cấp.

Nếu đổi cổng HTTPS, sửa BaseAddress trong `MiniSupermarket.WinForms/SessionManager.cs` cho khớp profile API.

---

## Buổi 2 – JWT và phân quyền

`AuthController` cấp JWT có tên người dùng, vai trò và thời hạn 2 giờ. API tạo khóa ký mới mỗi lần khởi động. Khi khởi động lại API hoặc token hết hạn, đăng nhập lại.

`FormLogin` gọi API đăng nhập. `SessionManager` giữ token và vai trò trong bộ nhớ. Hai màn hình quản lý dùng chung `ApiClientService.Client` đã gắn Bearer token cho các yêu cầu tải, thêm, sửa, xóa và tìm kiếm. Form khách hàng hiện quyền ở tiêu đề và khóa nút Xóa đối với Cashier.

### Nghiệm thu bằng Swagger

Mở `https://localhost:7248/swagger`. Với mỗi tài khoản, gọi `POST /api/auth/login` bằng JSON như `{"username":"cashier","password":"123456"}`. Sao chép giá trị `token`, bấm **Authorize** và dán riêng chuỗi token. Swagger tự thêm tiền tố Bearer. Để đổi tài khoản, bấm **Authorize → Logout**, rồi nhập token mới.

| Trạng thái | Thao tác | Kết quả |
|---|---|---|
| Chưa đăng nhập | GET /api/categories và GET /api/customers | 401 |
| Sai mật khẩu | POST /api/auth/login | 401 |
| Cashier | GET /api/categories/staff-pos | 200 |
| Cashier | GET /api/categories/admin-dashboard | 403 |
| Cashier | POST /api/customers với dữ liệu sai bên dưới | 400 và lỗi theo từng trường |
| Cashier | DELETE /api/customers/1 | 403 |
| Admin | GET /api/categories/admin-dashboard và GET /api/categories/staff-pos | 200 |
| Admin | DELETE /api/customers/1 khi khách có hóa đơn | 409 |
| Admin | DELETE /api/customers/{id} với khách thử chưa có hóa đơn | 204 |

Dữ liệu thử lỗi 400:

```json
{"customerName":"Khách kiểm thử","phoneNumber":"12345","rewardPoints":-10}
```

Quy tắc cho cả thêm và sửa khách hàng: tên bắt buộc dài 2–100 ký tự, số điện thoại bắt buộc gồm 10 chữ số bắt đầu bằng 0, địa chỉ tối đa 200 ký tự, điểm tích lũy từ 0 đến 1.000.000. Số điện thoại hợp lệ nhưng trùng khách khác trả về 409.

### Nghiệm thu trên WinForms

1. Đăng nhập bằng Cashier. Mở danh sách khách, thêm một khách có số điện thoại mới, sửa điểm rồi tìm lại theo số điện thoại. Kiểm tra nút **Xóa** vẫn bị khóa sau khi tải và tìm kiếm.
2. Bấm **Đổi tài khoản** rồi đăng nhập bằng Admin. Tìm khách vừa tạo, chọn dòng và xóa. Tải lại danh sách để xác nhận.

---

## Buổi 3 – SQL Server, EF Core Code-First, tồn kho và hóa đơn

Buổi 3 chuyển toàn bộ dữ liệu phân hệ Nhóm hàng (`Categories`) và Khách hàng (`Customers`) từ bộ nhớ tạm (RAM) sang lưu trữ bền vững trên **SQL Server** bằng **Entity Framework Core Code-First** (`SupermarketDbContext`, LINQ và `async/await`), đồng thời bổ sung màn hình **Tra cứu tồn kho** (`FormStock` và `ProductsController`).

### 1. EF Core Code-First và Cơ sở dữ liệu (6 bảng chuẩn 3NF)
* **Chuỗi kết nối:** Đã cấu hình sẵn Windows Authentication trên `localhost\SQLEXPRESS`, database `DaoDuyDungMiniSupermarketDb` trong `MiniSupermarket.API/appsettings.json` (`DefaultConnection`).
* **6 Thực thể & Data Seeding (Tiệm Tạp hóa Ngọc Mai):**
  * `Users` (15 nhân viên: Admin, Cashier, Warehouse và 1 tài khoản bị khóa) — Unique Index trên `Username`.
  * `Categories` (15 nhóm hàng tạp hóa) — Unique Index trên `CategoryName`.
  * `Products` (20 sản phẩm `NM0001`–`NM0020`, kèm thuộc tính `IsLowStock => StockQuantity <= 20`) — Unique Index trên `Barcode`.
  * `Customers` (15 khách hàng thân thiết) — Unique Index trên `PhoneNumber`.
  * `Orders` (15 hóa đơn bán lẻ `NM20261001-001`–`NM20261007-002`) — Unique Index trên `OrderCode`.
  * `OrderDetails` (23 dòng chi tiết hóa đơn liên kết `Orders` và `Products`).
* **Các Migration:** `InitialCreateDatabase`, `AddCustomersTable`, `AlignCategoryDescription`, `InitFullDatabaseWithSeedData` và `CompleteNgocMaiSeedData`. Migration cuối bổ sung chi tiết cho 4 hóa đơn, chỉnh số món của 1 hóa đơn và chuyển mật khẩu mẫu sang dạng băm.
* **Bài tập mở rộng:**
  * `GET /api/products/with-category`: trả về danh sách sản phẩm kèm `CategoryName` bằng `.Include(p => p.Category)` và `.AsNoTracking()`.
  * Thuộc tính `IsLowStock` trong `Models/Product.cs` cảnh báo các mặt hàng có tồn kho `<= 20`.
* **JWT Secret:** Đọc từ `JwtSettings` (có thể truyền qua biến môi trường `JwtSettings__Secret` tối thiểu 32 byte; nếu để trống API tự sinh khóa tạm mỗi lần chạy để tránh lộ khóa lên GitHub).

### 2. Chạy trong Visual Studio

Mở `Mini-SuperMarket-daoduydung.sln`, chọn **Ngọc Mai** và nhấn **F5**. Nếu máy đã có database, dùng lại `DefaultConnection` từ bản đã chạy trong `MiniSupermarket.API/appsettings.json`. API sẽ áp dụng các migration còn thiếu khi chạy bằng cấu hình HTTPS của dự án.

Để đối chiếu dữ liệu trên SSMS, mở `MiniSupermarket.API/Sql/KiemTra.sql` và chạy truy vấn. File `MiniSupermarket.API/Sql/NgocMai.sql` phục vụ cách tạo hoặc cập nhật database qua SSMS.

### 3. Nghiệm thu Buổi 3
* **Swagger:**
  * `POST /api/auth/login` với `{"username":"admin","password":"123456"}` (xác thực trực tiếp từ bảng `Users` trong SQL Server) và dán token vào **Authorize**.
  * `GET /api/categories` trả về 15 nhóm hàng; thử `POST` nhóm mới, sau đó kiểm tra `GET /{id}`, `PUT /{id}`, `DELETE /{id}` (xóa nhóm đang có sản phẩm trả `409`).
  * `GET /api/products` và `GET /api/products/with-category` trả về 20 sản phẩm mẫu (`NM0001`–`NM0020`) kèm tên danh mục và cờ `isLowStock`.
  * `GET /api/customers` trả về 15 khách mẫu; thử `POST` (`{"customerName":"Khách thử","phoneNumber":"0900000012"}`), tìm kiếm `GET /search?keyword=...`, cập nhật điểm/hạng và kiểm tra trùng SĐT trả `409`. Chỉ `Admin` được xóa khách (khách đã có hóa đơn trả `409`).
* **WinForms:**
  * Mở **Tồn kho** để tìm sản phẩm theo tên, nhóm hàng hoặc mã. Chọn **Chỉ hàng sắp hết** để lọc tồn kho từ 20 đơn vị trở xuống.
  * Mở **Hóa đơn**, chọn một dòng rồi bấm **Xem chi tiết**. Kiểm tra số món, thành tiền và điểm thưởng ngay trong cửa sổ. `GET /api/orders` và `GET /api/orders/{id}` phục vụ màn hình này cho Admin và Cashier.
  * Trong `MiniSupermarket.API/Sql/KiemTra.sql`, truy vấn cuối đối chiếu số lượng và thành tiền. Kết quả rỗng khi toàn bộ hóa đơn khớp.
  * Thêm và sửa một nhóm hàng trống cùng một khách hàng thử, chạy `MiniSupermarket.API/Sql/KiemTra.sql` trong SSMS, tắt rồi mở lại cả API và WinForms để xác nhận dữ liệu bền vững, sau đó xóa dữ liệu thử và đối chiếu lại.

---

## 👤 Thông tin tác giả

| Thông tin | Chi tiết |
|---|---|
| ✍️ Tác giả | Đào Duy Dũng |
| 🎓 MSSV | 2124110162 |
| 🏫 Lớp học phần | CCQ2411E |
