USE [DaoDuyDungMiniSupermarketDb];
GO
SELECT @@SERVERNAME AS MayChu, DB_NAME() AS CoSoDuLieu;
SELECT (SELECT COUNT(*) FROM dbo.Categories) AS NhomHang,
       (SELECT COUNT(*) FROM dbo.Products) AS SanPham,
       (SELECT COUNT(*) FROM dbo.Customers) AS KhachHang;
SELECT TABLE_NAME, COLUMN_NAME, DATA_TYPE, CHARACTER_MAXIMUM_LENGTH, COLUMN_DEFAULT
FROM INFORMATION_SCHEMA.COLUMNS
WHERE TABLE_SCHEMA='dbo' AND TABLE_NAME IN ('Categories','Products','Customers')
ORDER BY TABLE_NAME, ORDINAL_POSITION;
SELECT * FROM dbo.__EFMigrationsHistory;
SELECT * FROM dbo.Categories ORDER BY CategoryId;
SELECT p.Barcode,p.ProductName,c.CategoryName,p.Price,p.StockQuantity
FROM dbo.Products p JOIN dbo.Categories c ON p.CategoryId=c.CategoryId ORDER BY p.ProductId;
SELECT * FROM dbo.Customers ORDER BY CustomerId;
