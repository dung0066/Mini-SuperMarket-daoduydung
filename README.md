# 🛒 HỆ THỐNG QUẢN LÝ SIÊU THỊ MINI (MINISUPERMARKET SYSTEM)

> **Môn học:** Lập trình Ứng dụng .NET Core (Mã môn: 229162)  
> **Bài thực hành:** Buổi 1 – Xây dựng RESTful Web API (In-Memory) & Kết nối WinForms Client (CRUD)  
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
5. Trên WinForms, bấm **QUẢN LÝ KHÁCH HÀNG** / **QUẢN LÝ DANH MỤC** để chuyển màn hình.

> Nếu WinForms báo không kết nối được: chờ API khởi động xong rồi bấm **Tải dữ liệu**. Nếu cổng API khác `7122`, sửa `BaseAddress` trong hai file `FormCategoryManagement.cs` và `FormCustomerManagement.cs`.

---

## ✅ 6. Kiểm tra nhanh
1. `GET /api/categories` và `GET /api/customers` đều trả về 5 bản ghi mẫu.
2. Thêm → sửa → xóa → tìm kiếm hoạt động trên cả hai form WinForms.
3. `POST /api/customers` với SĐT `0901122334` (đã có) → trả về **409 Conflict**.

> ⚠️ Dữ liệu lưu trong RAM, **reset mỗi khi khởi động lại API**.
