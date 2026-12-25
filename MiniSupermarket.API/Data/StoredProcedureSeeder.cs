/*
 * Sinh vien thuc hien: Dao Duy Dung
 * MSSV: 2124110162
 * De tai: Tiem Tap hoa Ngoc Mai - Buoi 5 (ADO.NET & Stored Procedure)
 * Mo ta: Tu dong tao/cap nhat cac Stored Procedure Buoi 5 khi API khoi dong
 */
using Microsoft.Data.SqlClient;

namespace MiniSupermarket.API.Data;

public static class StoredProcedureSeeder
{
    private static readonly string[] Scripts =
    [
        """
        CREATE OR ALTER PROCEDURE dbo.sp_GetRevenueByCashier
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
        """,
        """
        CREATE OR ALTER PROCEDURE dbo.sp_GetRevenueByDateRange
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
        """,
        """
        CREATE OR ALTER PROCEDURE dbo.sp_GetTop5SellingProducts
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
        """
    ];

    public static async Task EnsureCreatedAsync(string connectionString, CancellationToken cancellationToken = default)
    {
        await using var connection = new SqlConnection(connectionString);
        await connection.OpenAsync(cancellationToken);

        foreach (var script in Scripts)
        {
            await using var command = new SqlCommand(script, connection);
            await command.ExecuteNonQueryAsync(cancellationToken);
        }
    }
}
