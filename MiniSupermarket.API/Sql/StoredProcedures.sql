-- =========================================================================
-- Sinh vien thuc hien: Dao Duy Dung
-- MSSV: 2124110162
-- De tai: Xay dung Ung dung Ho tro Nghiep vu Thu ngan va Quan ly Kho sieu thi
--         Tiem Tap hoa Ngoc Mai
-- Mo ta: Cac Stored Procedure cho Buoi 5 (Tiet 3 - Bao cao doanh thu ca ban le)
-- =========================================================================

USE [DaoDuyDungMiniSupermarketDb];
GO

-- 1. Stored Procedure bat buoc: Thong ke doanh thu theo thu ngan
IF OBJECT_ID('dbo.sp_GetRevenueByCashier', 'P') IS NOT NULL
    DROP PROCEDURE dbo.sp_GetRevenueByCashier;
GO

CREATE PROCEDURE dbo.sp_GetRevenueByCashier
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        CashierUsername,
        COUNT(OrderId) AS TotalOrders,
        SUM(FinalAmount) AS TotalRevenue,
        SUM(RewardPoints) AS TotalPointsAwarded
    FROM Orders
    GROUP BY CashierUsername
    ORDER BY TotalRevenue DESC;
END
GO

-- 2. Bai tap 3.1: Thong ke doanh thu theo khoang ngay (co tham so)
IF OBJECT_ID('dbo.sp_GetRevenueByDateRange', 'P') IS NOT NULL
    DROP PROCEDURE dbo.sp_GetRevenueByDateRange;
GO

CREATE PROCEDURE dbo.sp_GetRevenueByDateRange
    @FromDate DATETIME,
    @ToDate DATETIME
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        CashierUsername,
        COUNT(OrderId) AS TotalOrders,
        SUM(FinalAmount) AS TotalRevenue,
        SUM(RewardPoints) AS TotalPointsAwarded
    FROM Orders
    WHERE CreatedDate >= @FromDate AND CreatedDate <= @ToDate
    GROUP BY CashierUsername
    ORDER BY TotalRevenue DESC;
END
GO

-- 3. Bai tap 3.2: Top 5 san pham ban chay nhat Tiem Tap hoa Ngoc Mai
IF OBJECT_ID('dbo.sp_GetTop5SellingProducts', 'P') IS NOT NULL
    DROP PROCEDURE dbo.sp_GetTop5SellingProducts;
GO

CREATE PROCEDURE dbo.sp_GetTop5SellingProducts
AS
BEGIN
    SET NOCOUNT ON;

    SELECT TOP 5
        p.ProductId,
        p.Barcode,
        p.ProductName,
        SUM(od.Quantity) AS TotalQuantitySold,
        SUM(od.LineTotal) AS TotalRevenue
    FROM OrderDetails od
    INNER JOIN Products p ON od.ProductId = p.ProductId
    GROUP BY p.ProductId, p.Barcode, p.ProductName
    ORDER BY TotalQuantitySold DESC, TotalRevenue DESC;
END
GO

-- Kiem tra nhanh tren SSMS:
-- EXEC dbo.sp_GetRevenueByCashier;
-- EXEC dbo.sp_GetRevenueByDateRange @FromDate = '2026-10-01', @ToDate = '2026-12-31 23:59:59';
-- EXEC dbo.sp_GetTop5SellingProducts;
