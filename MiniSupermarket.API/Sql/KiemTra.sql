USE [DaoDuyDungMiniSupermarketDb];
GO
SELECT @@SERVERNAME AS MayChu, DB_NAME() AS CoSoDuLieu;

-- Kiểm tra số lượng dữ liệu mẫu (>= 15 dòng/bảng)
SELECT (SELECT COUNT(*) FROM dbo.Users) AS NhanVien,
       (SELECT COUNT(*) FROM dbo.Categories) AS NhomHang,
       (SELECT COUNT(*) FROM dbo.Products) AS SanPham,
       (SELECT COUNT(*) FROM dbo.Customers) AS KhachHang,
       (SELECT COUNT(*) FROM dbo.Orders) AS HoaDon,
       (SELECT COUNT(*) FROM dbo.OrderDetails) AS ChiTietHoaDon;

-- Kiểm tra cấu trúc 6 bảng hệ thống
SELECT TABLE_NAME, COLUMN_NAME, DATA_TYPE, CHARACTER_MAXIMUM_LENGTH, COLUMN_DEFAULT
FROM INFORMATION_SCHEMA.COLUMNS
WHERE TABLE_SCHEMA='dbo' AND TABLE_NAME IN ('Users','Categories','Products','Customers','Orders','OrderDetails')
ORDER BY TABLE_NAME, ORDINAL_POSITION;

-- Lịch sử Migrations EF Core
SELECT * FROM dbo.__EFMigrationsHistory;

-- Xem dữ liệu từng bảng của Tiệm Tạp hóa Ngọc Mai
SELECT UserId, Username, FullName, Role, IsActive FROM dbo.Users ORDER BY UserId;
SELECT * FROM dbo.Categories ORDER BY CategoryId;
SELECT p.ProductId, p.Barcode, p.ProductName, c.CategoryName, p.Price, p.StockQuantity,
       CASE WHEN p.StockQuantity <= 20 THEN N'Sắp hết hàng' ELSE N'Ổn định' END AS TrangThaiKho
FROM dbo.Products p JOIN dbo.Categories c ON p.CategoryId = c.CategoryId
ORDER BY p.ProductId;
SELECT * FROM dbo.Customers ORDER BY CustomerId;
SELECT * FROM dbo.Orders ORDER BY OrderId;
SELECT * FROM dbo.OrderDetails ORDER BY OrderDetailId;

-- Kết quả rỗng khi tất cả hóa đơn có đủ dòng hàng và số liệu khớp.
SELECT o.OrderCode,
       o.TotalItems AS SoMonTrenHoaDon,
       COALESCE(SUM(d.Quantity), 0) AS SoMonTuChiTiet,
       o.FinalAmount AS TongTienTrenHoaDon,
       COALESCE(SUM(d.LineTotal), 0) AS TongTienTuChiTiet
FROM dbo.Orders AS o
LEFT JOIN dbo.OrderDetails AS d ON d.OrderId = o.OrderId
GROUP BY o.OrderCode, o.TotalItems, o.FinalAmount
HAVING COUNT(d.OrderDetailId) = 0
    OR SUM(d.Quantity) <> o.TotalItems
    OR SUM(d.LineTotal) <> o.FinalAmount
    OR SUM(CASE WHEN d.LineTotal <> d.Quantity * d.UnitPrice THEN 1 ELSE 0 END) > 0
ORDER BY o.OrderCode;
