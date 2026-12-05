# 🛒 HỆ THỐNG QUẢN LÝ SIÊU THỊ MINI (MINISUPERMARKET SYSTEM)

> **Môn học:** Lập trình Ứng dụng .NET Core (Mã môn: 229162)  
> **Bài thực hành:** Buổi 1–2 – CRUD, đăng nhập JWT và phân quyền Admin/Cashier  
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
* **Backend:** ASP.NET Core Web API, Controllers, In-Memory Data (`List<T>`), LINQ
* **Frontend:** Windows Forms App (.NET 8.0), `System.Net.Http.Json`
* **Kiểm thử API:** Swagger UI (`Swashbuckle.AspNetCore` 6.6.2)
* **Môi trường phát triển:** Visual Studio 2022 trở lên

---

## 📂 3. Cấu trúc Solution & Các phân hệ đã hoàn thành
```text
Mini-SuperMarket-daoduydung/
├── MiniSupermarket.API/             # Backend Web API
│   ├── Models/
│   │   ├── Category.cs              # Nhóm hàng
│   │   └── Customer.cs              # Khách hàng
│   ├── Controllers/
│   │   ├── CategoriesController.cs  # CRUD + tìm kiếm
│   │   └── CustomersController.cs   # CRUD + trùng SĐT
│   └── Program.cs                   # Cấu hình, Swagger
├── MiniSupermarket.WinForms/        # Frontend WinForms
│   ├── FormCategoryManagement.cs    # Form nhóm hàng
│   └── FormCustomerManagement.cs    # Form khách hàng
└── README.md                        # Mô tả dự án
```

---

## 🔌 4. Danh sách API
**Base URL:** `https://localhost:7122/api`

| Method | Endpoint | Mô tả |
|---|---|---|
| GET | `/categories` | Lấy tất cả nhóm hàng |
| GET | `/categories/{id}` | Lấy nhóm hàng theo ID |
| GET | `/categories/search?keyword=` | Tìm theo tên |
| POST | `/categories` | Thêm mới (ID tự sinh) |
| PUT | `/categories/{id}` | Cập nhật |
| DELETE | `/categories/{id}` | Xóa |
| GET | `/customers` | Lấy tất cả khách hàng |
| GET | `/customers/{id}` | Lấy khách hàng theo ID |
| GET | `/customers/search?keyword=` | Tìm theo tên hoặc SĐT |
| POST | `/customers` | Thêm mới (SĐT trùng → `409 Conflict`) |
| PUT | `/customers/{id}` | Cập nhật (SĐT trùng → `409 Conflict`) |
| DELETE | `/customers/{id}` | Xóa |

**Mã trả về:** `200/201/204` thành công · `400` thiếu dữ liệu · `404` không tìm thấy · `409` trùng SĐT.

**Model:**
* `Category`: `CategoryId`, `CategoryName`, `Description`
* `Customer`: `CustomerId`, `CustomerName`, `PhoneNumber`, `Address`, `RewardPoints`, `MembershipRank`

---

## ▶️ 5. Hướng dẫn Chạy chương trình
**Yêu cầu:** Windows 10/11, Visual Studio 2022+ (workload *ASP.NET and web development* + *.NET desktop development*), .NET 8 SDK.

1. Giải nén và mở `Mini-SuperMarket-daoduydung.slnx` bằng Visual Studio.
2. Chuột phải Solution → **Configure Startup Projects** → **Multiple startup projects**: đặt `MiniSupermarket.API` và `MiniSupermarket.WinForms` đều là **Start** (API đứng trước).
3. Chọn profile **https** cho API, nhấn **F5**.
4. Swagger: https://localhost:7122/swagger
5. Đợi Swagger mở, rồi đăng nhập trên WinForms bằng `admin` hoặc `cashier`, cùng mật khẩu thực hành `123456`. Từ màn hình danh mục, bấm **Quản lý khách hàng**. Đóng ứng dụng và mở lại để đổi tài khoản.

Nếu đổi cổng HTTPS, sửa BaseAddress trong `MiniSupermarket.WinForms/SessionManager.cs` cho khớp profile API.

## Buổi 2 – JWT và phân quyền

`AuthController` cấp JWT có tên người dùng, vai trò và thời hạn 2 giờ. API tạo khóa ký mới mỗi lần khởi động. Khi khởi động lại API hoặc token hết hạn, đăng nhập lại. Dữ liệu mẫu cũng được khởi tạo lại khi chạy lại API.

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
3. Sau khi chạy thử, trong Visual Studio mở **Git Changes**, rà lại thay đổi, nhập thông điệp commit rồi **Commit All → Push**.

## 👤 Thông tin tác giả

| Thông tin | Chi tiết |
|---|---|
| ✍️ Tác giả | Đào Duy Dũng |
| 🎓 MSSV | 2124110162 |
| 🏫 Lớp học phần | CCQ2411E |
