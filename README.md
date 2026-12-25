# 🛒 HỆ THỐNG QUẢN LÝ SIÊU THỊ MINI (MINISUPERMARKET SYSTEM)

> **Môn học:** Lập trình Ứng dụng .NET Core (Mã môn: 229162)  
> **Bài thực hành:** Buổi 1–6 – CRUD, JWT phân quyền, SQL Server & EF Core Code-First, WinForms Shell & RBAC, ADO.NET & `SqlTransaction`, Phân trang LINQ & Tích hợp Client-Server  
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
│   │   ├── ProductsController.cs    # Tồn kho, tra cứu mã vạch, CRUD sản phẩm (Buổi 4)
│   │   ├── OrdersController.cs      # Đọc hóa đơn + thanh toán POS /checkout (Buổi 4)
│   │   ├── UsersController.cs       # Quản trị tài khoản (chỉ Admin, Buổi 4)
│   │   ├── ReportsController.cs     # Báo cáo doanh thu nhanh (chỉ Admin, Buổi 4)
│   │   └── CustomersController.cs   # CRUD + trùng SĐT (SQL Server)
│   └── Program.cs                   # Cấu hình DI, EF Core, JWT, Swagger
├── MiniSupermarket.WinForms/        # Frontend WinForms
│   ├── FormLogin.cs                 # Form đăng nhập JWT
│   ├── FormMainShell.cs / .Designer # Buổi 4: khung Sidebar + Header + vùng nhúng form con
│   ├── SidebarButton.cs             # Nút điều hướng Sidebar tự vẽ (tông xanh Ngọc Mai)
│   ├── Permissions.cs               # Bảng phân quyền RBAC dùng chung cho 2 lớp bảo vệ
│   ├── FormPOS.cs                   # Buổi 4: bán hàng quầy POS
│   ├── FormProductManagement.cs     # Buổi 4: sản phẩm & kho hàng
│   ├── FormUserManagement.cs        # Buổi 4: tài khoản & phân quyền (Admin)
│   ├── FormQuickReport.cs           # Buổi 4: báo cáo doanh thu nhanh (Admin)
│   ├── FormCategoryManagement.cs    # Form nhóm hàng
│   ├── FormCustomerManagement.cs    # Form khách hàng
│   ├── FormStock.cs                 # Form tra cứu tồn kho (Buổi 3)
│   └── FormOrders.cs                # Form xem hóa đơn (mở từ Báo cáo)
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
| GET | `/products/barcode/{barcode}` | Tra cứu sản phẩm theo mã vạch (POS) |
| POST / PUT / DELETE | `/products`, `/products/{id}` | CRUD sản phẩm (Admin, Warehouse) |
| POST | `/orders/checkout` | Thanh toán POS: trừ kho + lưu hóa đơn trong một giao dịch (Admin, Cashier) |
| GET | `/users` | Danh sách tài khoản (chỉ Admin) |
| POST | `/users` | Tạo tài khoản mới, mật khẩu được băm (chỉ Admin) |
| PUT | `/users/{id}/reset-password` | Đặt lại mật khẩu, mặc định `123456` (chỉ Admin) |
| PUT | `/users/{id}/toggle-lock` | Khóa / mở khóa tài khoản (chỉ Admin) |
| GET | `/reports/quick?date=yyyy-MM-dd` | Số hóa đơn, doanh thu, mặt hàng bán chạy nhất (chỉ Admin, Buổi 4) |
| GET | `/ado-products/barcode/{barcode}` | Tra cứu mã vạch siêu tốc bằng `SqlDataReader` (Buổi 5 – Tiết 2) |
| GET | `/ado-products/disconnected-cache` | Tải danh sách lưu đệm trên RAM bằng `SqlDataAdapter` + `DataTable` (Buổi 5 – Tiết 2) |
| GET | `/ado-products/filter-stock?minStock=50` | Cảnh báo sản phẩm tồn kho thấp bằng `SqlDataReader` (Buổi 5 – Bài 2.1) |
| GET | `/ado-products/count-by-category` | Đếm sản phẩm theo từng nhóm danh mục bằng `DataTable` (Buổi 5 – Bài 2.2) |
| GET | `/reports/revenue-by-cashier` | Gọi Stored Procedure `sp_GetRevenueByCashier` (Buổi 5 – Tiết 3) |
| GET | `/reports/revenue-by-date-range` | Gọi Stored Procedure `sp_GetRevenueByDateRange` theo khoảng ngày (Buổi 5 – Bài 3.1) |
| GET | `/reports/top-5-selling-products` | Gọi Stored Procedure `sp_GetTop5SellingProducts` (Buổi 5 – Bài 3.2) |
| POST | `/checkout` | Thanh toán POS đa bảng bọc `SqlTransaction` chuẩn ACID (Buổi 5 – Tiết 5) |
| DELETE | `/checkout/cancel/{orderId}` | Hủy hóa đơn & hoàn trả tồn kho, trừ điểm thưởng trong `SqlTransaction` (Buổi 5 – Mở rộng) |
| GET | `/products/paged?keyword=&categoryId=&pageNumber=1&pageSize=5` | Phân trang LINQ (`.Skip().Take()`) + Eager Loading `.Include(p => p.Category)` + lọc nhóm hàng (Buổi 6) |
| GET | `/customers/paged?keyword=&pageNumber=1&pageSize=5` | Phân trang khách hàng thân thiết sắp xếp giảm dần theo `RewardPoints` (Buổi 6 – Bài 6.1) |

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
4. Sau khi đăng nhập, ứng dụng mở khung **FormMainShell**. Sidebar bên trái hiện đúng các chức năng theo vai trò (xem Buổi 4).

Nếu đổi cổng HTTPS, sửa BaseAddress trong `MiniSupermarket.WinForms/SessionManager.cs` (hoặc đặt biến môi trường `NGOCMAI_API_BASE_URL`) cho khớp profile API.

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

## Buổi 4 – WinForms Shell (Sidebar & Main Workspace) và phân quyền Admin / Cashier / Warehouse

### 1. Kiến trúc Single-Form Shell

```text
┌──────────────────────────────────────────────────────────────────────────┐
│ FormMainShell                                                            │
├───────────────┬──────────────────────────────────────────────────────────┤
│ panelSidebar  │ panelTopHeader  (lblTitle · lblUserInfo)                 │
│ (xanh gradient├──────────────────────────────────────────────────────────┤
│  như form     │                                                          │
│  đăng nhập)   │ panelMainContent  (Dock = Fill)                          │
│ - btnPOS      │   nhúng động form con: TopLevel = false,                 │
│ - btnCategory │   FormBorderStyle = None, Dock = Fill                    │
│ - btnProduct  │                                                          │
│ - btnCustomer │                                                          │
│ - btnReports  │                                                          │
│ - btnUserManage                                                          │
│ panelUserFooter (tên, vai trò, btnLogout)                                │
└───────────────┴──────────────────────────────────────────────────────────┘
```

* Toàn bộ nghiệp vụ chạy trong `panelMainContent`, không mở cửa sổ rời rạc.
* `OpenChildForm` đóng form cũ, nhúng form mới, đổi `lblTitle` và gọi `HighlightActiveButton` để làm nổi nút đang chọn.
* Các form con dùng chung `NgocMaiUi`; khi nhúng (`NgocMaiUi.EmbedScope()`), form con tự bỏ thanh thương hiệu và tiêu đề vì Shell đã có sẵn.

### 2. Danh sách form con động

| Nút Sidebar | Form con | Mô tả |
|---|---|---|
| `btnPOS` | `FormPOS` | Quét mã vạch, giỏ hàng, tra khách theo SĐT, tiền thừa, thanh toán (F9) |
| `btnCategory` | `FormCategoryManagement` | CRUD nhóm hàng |
| `btnProduct` | `FormProductManagement` | CRUD sản phẩm, lọc theo mã vạch / nhóm hàng, cảnh báo sắp hết |
| `btnCustomer` | `FormCustomerManagement` | CRUD khách hàng thân thiết |
| `btnReports` | `FormQuickReport` | KPI theo ngày: số hóa đơn, doanh thu, mặt hàng bán chạy nhất |
| `btnUserManage` | `FormUserManagement` | Tạo tài khoản, đặt lại mật khẩu, khóa / mở khóa |

### 3. Bảng phân quyền RBAC

| Vai trò | Form mặc định | Nút hiển thị trên Sidebar | Bị chặn |
|---|---|---|---|
| **Admin** | `FormCategoryManagement` | Cả 6 nút | Không bị chặn |
| **Cashier** | `FormPOS` | Bán hàng (POS), Khách hàng | Kho, sửa giá, báo cáo doanh thu, quản trị tài khoản |
| **Warehouse** | `FormProductManagement` | Danh mục, Sản phẩm | POS, doanh thu, tạo tài khoản, khách hàng |

**Bảo vệ hai lớp (Defense-in-Depth):**

1. *Lớp giao diện:* `ApplyRolePermissions` ẩn nút không thuộc vai trò; `FlowLayoutPanel` tự dồn các nút còn lại.
2. *Lớp Action:* mọi lần mở màn hình đều đi qua `NavigateTo` → `Permissions.CanOpen`; `btnReports_Click` và `FormQuickReport` kiểm tra thêm vai trò Admin. API cũng chặn bằng `[Authorize(Roles = ...)]` nên dù Client bị sửa vẫn không vượt quyền.

### 4. Tài khoản kiểm thử

Mật khẩu mẫu: `123456`. Form đăng nhập có sẵn 3 nút điền nhanh Admin / Cashier / Warehouse.

| Vai trò | Tài khoản |
|---|---|
| Admin | `admin`, `manager01` |
| Cashier | `cashier`, `cashier02` … `cashier09` |
| Warehouse | `warehouse01`, `warehouse02`, `warehouse03` |
| Bị khóa | `staff_lock` (đăng nhập báo “Tài khoản này đã bị khóa”) |

### 5. Nghiệm thu Buổi 4

1. Đăng nhập `cashier` → Sidebar chỉ có **Bán hàng (POS)** và **Khách hàng**, mở sẵn POS. Quét `NM0001` rồi Enter, thêm vào giỏ, nhập tiền khách đưa, nhấn **F9** để thanh toán.
2. Đăng nhập `warehouse01` → Sidebar chỉ có **Danh mục** và **Sản phẩm**, mở sẵn Sản phẩm. Thử thêm / sửa / xóa một sản phẩm thử.
3. Đăng nhập `admin` → đủ 6 nút, mở sẵn Danh mục. Vào **Báo cáo Doanh thu** chọn ngày `01/10/2026`; vào **Quản trị Tài khoản** tạo tài khoản, đặt lại mật khẩu, khóa / mở khóa.
4. Nút đang chọn đổi màu, `lblTitle` đổi theo màn hình. Bấm **Đăng xuất** xóa sạch `SessionManager` và quay về `FormLogin`.
5. Swagger: `GET /api/users` bằng token Cashier → `403`; `GET /api/reports/quick` bằng token Warehouse → `403`.

> Khi thanh toán không nhập SĐT, hóa đơn được gán cho khách “Khách vãng lai” (SĐT `0000000000`), API tự tạo ở lần bán đầu tiên.

---

## Buổi 5 – ADO.NET nâng cao, Stored Procedure & Giao dịch POS Checkout (`SqlTransaction`)

Buổi 5 bổ sung tầng truy xuất dữ liệu **ADO.NET thuần (`Microsoft.Data.SqlClient`)**, **Stored Procedure** trên SQL Server (`DaoDuyDungMiniSupermarketDb`) và **Giao dịch đa bảng chuẩn ACID (`SqlTransaction`)** cho Tiệm Tạp hóa Ngọc Mai:

* **Tiết 2 – `AdoProductController` (`api/ado-products`):**
  * `GET /api/ado-products/barcode/{barcode}`: Connected Mode (`SqlDataReader`), dùng `SqlParameter` chống SQL Injection, phản hồi tức thì (<100ms). Thử với `NM0001` → `200 OK`; nhập mã không tồn tại (`999999999999`) → `404 Not Found`.
  * `GET /api/ado-products/disconnected-cache`: Disconnected Mode (`SqlDataAdapter.Fill` đổ vào `DataTable` trên RAM).
  * Mở rộng: `GET /api/ado-products/filter-stock?minStock=50` và `GET /api/ado-products/count-by-category`.
* **Tiết 3 – Stored Procedure & `ReportsController` (`api/Reports`):**
  * Script SQL lưu tại `MiniSupermarket.API/Sql/StoredProcedures.sql` (đồng thời tự động khởi tạo khi chạy API): `sp_GetRevenueByCashier`, `sp_GetRevenueByDateRange`, `sp_GetTop5SellingProducts`.
  * `GET /api/Reports/revenue-by-cashier`: thiết lập `CommandType.StoredProcedure`, đọc bằng `SqlDataReader`, xử lý an toàn `DBNull.Value`.
* **Tiết 5 – `CheckoutController` (`api/Checkout`):**
  * `POST /api/Checkout`: Bọc trọn 4 thao tác (`Orders` với `OUTPUT INSERTED.OrderId` → `OrderDetails` → trừ `Products.StockQuantity` → cộng `Customers.RewardPoints`) trong `SqlTransaction`. Khi đặt vượt tồn kho → ném `InvalidOperationException` và `Rollback()` sạch sẽ, trả `400 BadRequest`, không sinh dữ liệu rác.
  * `DELETE /api/Checkout/cancel/{orderId}`: Hủy hóa đơn trong `SqlTransaction`, tự động hoàn trả tồn kho `Products`, khấu trừ `RewardPoints` an toàn và xóa `OrderDetails` → `Orders`.

---

## Buổi 6 – Entity Framework Core nâng cao, Phân trang LINQ & Tích hợp Client-Server

* **Backend (`PagedResponseDto.cs`, `ProductsController`, `CustomersController`):**
  * `GET /api/products/paged?keyword=&categoryId=&pageNumber=1&pageSize=5`: Kết hợp Eager Loading `.Include(p => p.Category)`, `.AsNoTracking()`, tìm kiếm theo tên/mã vạch, lọc nhóm hàng (Bài 6.2) và phân trang máy chủ `.OrderBy(...).Skip(...).Take(...)` sinh T-SQL `OFFSET ... ROWS FETCH NEXT ... ROWS ONLY`. Trả về `PagedResult<ProductItemDto>` gồm `currentPage`, `pageSize`, `totalItems`, `totalPages`, `items`.
  * `GET /api/customers/paged?keyword=&pageNumber=1&pageSize=5` (Bài 6.1): Phân trang khách hàng thân thiết, sắp xếp giảm dần theo điểm thưởng `RewardPoints`.
* **WinForms (`FormProductManagement.cs`):**
  * Tích hợp thanh điều hướng phân trang **`<< Trang trước` · `Trang X / Y (Tổng: Z SP)` · `Trang sau >>`** gọi bất đồng bộ `GET /api/products/paged` kèm tìm kiếm, lọc theo ComboBox nhóm hàng và CRUD trực tiếp xuống SQL Server.

### Nghiệm thu Buổi 6 (Rubric 5 tiêu chí)
1. **Backend Paging:** Gọi `GET /api/products/paged?pageNumber=1&pageSize=5` trên Swagger trả `200 OK` gồm `currentPage: 1`, `pageSize: 5`, `totalItems: 20`, `totalPages: 4`, `items` đúng 5 sản phẩm đầu tiên.
2. **Eager Loading:** Mỗi phần tử trong `items` có đầy đủ `categoryName` (không bị `null`) từ `.Include(p => p.Category)`.
3. **Tìm kiếm & Lọc nhóm hàng (Bài 6.2):** Nhập `keyword=Oreo` hoặc `categoryId=1` trên Swagger / WinForms → bảng lọc chính xác và tự động tính lại `totalItems`, `totalPages`.
4. **WinForms Paging:** Mở **Sản phẩm & Kho** trên WinForms, bấm `Trang sau >>` / `<< Trang trước` → chuyển trang mượt mà, nút tự bật/tắt ở trang đầu và trang cuối.
5. **CRUD & Mở rộng (Bài 6.1):** Thêm / sửa / xóa sản phẩm trực tiếp xuống SQL Server; gọi `GET /api/customers/paged?pageNumber=1&pageSize=5` trả về danh sách khách hàng xếp giảm dần theo `rewardPoints`.

---

## 👤 Thông tin tác giả

| Thông tin | Chi tiết |
|---|---|
| ✍️ Tác giả | Đào Duy Dũng |
| 🎓 MSSV | 2124110162 |
| 🏫 Lớp học phần | CCQ2411E |
