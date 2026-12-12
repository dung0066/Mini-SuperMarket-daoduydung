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
│   ├── Migrations/                  # InitialCreateDatabase, AddCustomersTable, AlignCategoryDescription
│   ├── Models/
│   │   ├── Category.cs              # Nhóm hàng
│   │   ├── Product.cs               # Sản phẩm (tra cứu kho)
│   │   └── Customer.cs              # Khách hàng
│   ├── Controllers/
│   │   ├── AuthController.cs        # Đăng nhập JWT
│   │   ├── CategoriesController.cs  # CRUD + tìm kiếm (SQL Server)
│   │   ├── ProductsController.cs    # Tra cứu tồn kho (SQL Server)
│   │   └── CustomersController.cs   # CRUD + trùng SĐT (SQL Server)
│   └── Program.cs                   # Cấu hình DI, EF Core, JWT, Swagger
├── MiniSupermarket.WinForms/        # Frontend WinForms
│   ├── FormLogin.cs                 # Form đăng nhập JWT
│   ├── FormCategoryManagement.cs    # Form nhóm hàng
│   ├── FormCustomerManagement.cs    # Form khách hàng
│   └── FormStock.cs                 # Form tra cứu tồn kho
├── Chay-Buoi-3.cmd                  # Script build, migrate và chạy nhanh
├── NgocMai.sql                      # Script tạo database mẫu trên SSMS
├── KiemTra.sql                      # Script đối chiếu dữ liệu trong SSMS
└── README.md                        # Mô tả dự án
```

---

## 🔌 4. Danh sách API
**Base URL:** `https://localhost:7122/api`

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
| GET | `/customers` | Lấy tất cả khách hàng |
| GET | `/customers/{id}` | Lấy khách hàng theo ID |
| GET | `/customers/search?keyword=` | Tìm theo tên hoặc SĐT |
| POST | `/customers` | Thêm mới (SĐT trùng → `409 Conflict`) |
| PUT | `/customers/{id}` | Cập nhật (SĐT trùng → `409 Conflict`) |
| DELETE | `/customers/{id}` | Xóa (chỉ Admin) |

**Mã trả về:** `200/201/204` thành công · `400` thiếu/sai dữ liệu · `401` chưa đăng nhập · `403` không đủ quyền · `404` không tìm thấy · `409` trùng SĐT hoặc nhóm đang chứa sản phẩm.

**Model:**
* `Category`: `CategoryId`, `CategoryName`, `Description`
* `Product`: `ProductId`, `ProductCode`, `ProductName`, `CategoryId`, `UnitPrice`, `StockQuantity`
* `Customer`: `CustomerId`, `CustomerName`, `PhoneNumber`, `Address`, `RewardPoints`, `MembershipRank`

---

## ▶️ 5. Hướng dẫn Chạy chương trình
**Yêu cầu:** Windows 10/11, Visual Studio 2022+ (workload *ASP.NET and web development* + *.NET desktop development*), .NET 8 SDK, SQL Server Express.

1. Giải nén và mở `Mini-SuperMarket-daoduydung.slnx` bằng Visual Studio.
2. Chuột phải Solution → **Configure Startup Projects** → **Multiple startup projects**: đặt `MiniSupermarket.API` và `MiniSupermarket.WinForms` đều là **Start** (API đứng trước).
3. Chọn profile **https** cho API, nhấn **F5**.
4. Swagger: https://localhost:7122/swagger
5. Đợi Swagger mở, rồi đăng nhập trên WinForms bằng `admin` hoặc `cashier`, cùng mật khẩu thực hành `123456`. Từ màn hình danh mục, bấm **Quản lý khách hàng**. Đóng ứng dụng và mở lại để đổi tài khoản.

Nếu đổi cổng HTTPS, sửa BaseAddress trong `MiniSupermarket.WinForms/SessionManager.cs` cho khớp profile API.

---

## Buổi 2 – JWT và phân quyền

`AuthController` cấp JWT có tên người dùng, vai trò và thời hạn 2 giờ. API tạo khóa ký mới mỗi lần khởi động. Khi khởi động lại API hoặc token hết hạn, đăng nhập lại.

`FormLogin` gọi API đăng nhập. `SessionManager` giữ token và vai trò trong bộ nhớ. Hai màn hình quản lý dùng chung `ApiClientService.Client` đã gắn Bearer token cho các yêu cầu tải, thêm, sửa, xóa và tìm kiếm. Form khách hàng hiện quyền ở tiêu đề và khóa nút Xóa đối với Cashier.

### Nghiệm thu bằng Swagger

Mở `https://localhost:7122/swagger`. Với mỗi tài khoản, gọi `POST /api/auth/login` bằng JSON như `{"username":"cashier","password":"123456"}`. Sao chép giá trị `token`, bấm **Authorize** và dán riêng chuỗi token. Swagger tự thêm tiền tố Bearer. Để đổi tài khoản, bấm **Authorize → Logout**, rồi nhập token mới.

| Trạng thái | Thao tác | Kết quả |
|---|---|---|
| Chưa đăng nhập | GET /api/categories và GET /api/customers | 401 |
| Sai mật khẩu | POST /api/auth/login | 401 |
| Cashier | GET /api/categories/staff-pos | 200 |
| Cashier | GET /api/categories/admin-dashboard | 403 |
| Cashier | POST /api/customers với dữ liệu sai bên dưới | 400 và lỗi theo từng trường |
| Cashier | DELETE /api/customers/1 | 403 |
| Admin | GET /api/categories/admin-dashboard và GET /api/categories/staff-pos | 200 |
| Admin | DELETE /api/customers/1 khi khách số 1 còn tồn tại | 204 |

Dữ liệu thử lỗi 400:

```json
{"customerName":"Khách kiểm thử","phoneNumber":"12345","rewardPoints":-10}
```

Quy tắc cho cả thêm và sửa khách hàng: tên bắt buộc dài 2–100 ký tự, số điện thoại bắt buộc gồm 10 chữ số bắt đầu bằng 0, địa chỉ tối đa 250 ký tự, điểm tích lũy từ 0 đến 1.000.000. Số điện thoại hợp lệ nhưng trùng khách khác trả về 409.

### Nghiệm thu trên WinForms

1. Đăng nhập bằng Cashier. Mở danh sách khách, thêm một khách có số điện thoại mới, sửa điểm rồi tìm lại theo số điện thoại. Kiểm tra nút **Xóa (Chỉ Admin)** vẫn bị khóa sau khi tải và tìm kiếm.
2. Mở lại WinForms, đăng nhập bằng Admin. Tìm khách vừa tạo, chọn dòng và xóa. Tải lại danh sách để xác nhận.

---

## Buổi 3 – SQL Server, EF Core Code-First và Tra cứu tồn kho

Buổi 3 chuyển toàn bộ dữ liệu phân hệ Nhóm hàng (`Categories`) và Khách hàng (`Customers`) từ bộ nhớ tạm (RAM) sang lưu trữ bền vững trên **SQL Server** bằng **Entity Framework Core Code-First** (`SupermarketDbContext`, LINQ và `async/await`), đồng thời bổ sung màn hình **Tra cứu tồn kho** (`FormStock` và `ProductsController`).

### 1. EF Core Code-First và Cơ sở dữ liệu
* **Chuỗi kết nối:** Đã cấu hình sẵn Windows Authentication trên `localhost\SQLEXPRESS`, database `DaoDuyDungMiniSupermarketDb` trong `MiniSupermarket.API/appsettings.json` (`DefaultConnection`).
* **Các Migration:**
  * `InitialCreateDatabase`: Tạo bảng `Categories`, `Products` và quan hệ 1–nhiều (1 nhóm hàng có nhiều sản phẩm), kèm dữ liệu mẫu (5 nhóm hàng, 15 sản phẩm `NM0001`–`NM0015`).
  * `AddCustomersTable`: Tạo bảng `Customers` với ràng buộc số điện thoại duy nhất (`UNIQUE`), điểm mặc định `0`, hạng mặc định `Chuẩn`, kèm 3 khách hàng mẫu.
  * `AlignCategoryDescription`: Cập nhật độ dài cột `Description` của bảng `Categories` từ 500 xuống 255 ký tự theo yêu cầu bài học.
* **JWT Secret:** Đọc từ `JwtSettings` (có thể truyền qua biến môi trường `JwtSettings__Secret` tối thiểu 32 byte; nếu để trống API tự sinh khóa tạm mỗi lần chạy để tránh lộ khóa lên GitHub).

### 2. Hướng dẫn chạy nhanh Buổi 3
* **Cách 1 (Tự động):** Chạy file **`Chay-Buoi-3.cmd`** để build cả 2 project, tự động áp dụng các migration còn thiếu và khởi động API (`https://localhost:7122/swagger`) cùng WinForms.
* **Cách 2 (Thủ công trong Visual Studio):**
  1. Mở `Mini-SuperMarket-daoduydung.slnx`, đặt `MiniSupermarket.API` làm Startup Project và Default Project trong Package Manager Console.
  2. Chạy lệnh `Update-Database` một lần để tạo database (hoặc mở file `NgocMai.sql` trong SSMS và chạy thay cho `Update-Database` — chỉ chọn 1 trong 2 cách).
  3. Chạy API bằng profile `https`, sau đó chạy WinForms và đăng nhập bằng `admin` hoặc `cashier` (mật khẩu `123456`).
* **Kiểm tra dữ liệu trong SSMS:** Kết nối `localhost\SQLEXPRESS` bằng Windows Authentication, mở `KiemTra.sql` và nhấn **F5** để đối chiếu số lượng bản ghi (`5` nhóm hàng, `15` sản phẩm, `3` khách hàng) và lịch sử migration.

### 3. Đối chiếu 5 mục chấm điểm Buổi 3

| Mục | Minh chứng cần kiểm tra |
|---|---|
| 1 • 2 điểm | Swagger thêm nhóm hàng mới, kiểm tra ID tự tăng trong SSMS |
| 2 • 2 điểm | WinForms sửa nhóm hàng, đóng và mở lại cả API lẫn WinForms để kiểm tra dữ liệu vẫn lưu |
| 3 • 2 điểm | Kiểm tra migration `AddCustomersTable`, 3 khách mẫu và 6 endpoint API khách hàng |
| 4 • 2 điểm | WinForms tìm khách theo SĐT, cập nhật điểm và hạng rồi đối chiếu trong SQL Server |
| 5 • 2 điểm | Commit và push đầy đủ source code, thư mục `Migrations` và `README.md` lên nhánh `Buoi-3` |

### 4. Kịch bản nghiệm thu Buổi 3
* **Swagger:**
  * `POST /api/auth/login` với `{"username":"admin","password":"123456"}` và dán token vào **Authorize**.
  * `GET /api/categories` trả về 5 nhóm ban đầu; thử `POST` nhóm mới (`{"categoryName":"Đồ gia dụng","description":"Khăn giấy"}`), sau đó kiểm tra `GET /{id}`, `PUT /{id}`, `DELETE /{id}` (xóa nhóm đang có sản phẩm trả `409`).
  * `GET /api/products` trả về 15 sản phẩm mẫu (`NM0001`–`NM0015`).
  * `GET /api/customers` trả về 3 khách mẫu; thử `POST` (`{"customerName":"Khách thử","phoneNumber":"0900000012"}`), tìm kiếm `GET /search?keyword=...`, cập nhật điểm/hạng và kiểm tra trùng SĐT trả `409`. Chỉ `Admin` được xóa khách.
* **WinForms:**
  * Mở nút **Xem tồn kho** để lọc sản phẩm theo tên, nhóm hàng hoặc mã nội bộ (các dòng có tồn kho dưới 10 đơn vị được tô màu vàng cảnh báo).
  * Thêm và sửa một nhóm hàng trống cùng một khách hàng thử, chạy `KiemTra.sql` trong SSMS, tắt rồi mở lại cả API và WinForms để xác nhận dữ liệu bền vững, sau đó xóa dữ liệu thử và đối chiếu lại.

---

## 👤 Thông tin tác giả

| Thông tin | Chi tiết |
|---|---|
| ✍️ Tác giả | Đào Duy Dũng |
| 🎓 MSSV | 2124110162 |
| 🏫 Lớp học phần | CCQ2411E |
