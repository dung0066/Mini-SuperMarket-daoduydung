/*
 * Ho ten sinh vien: Dao Duy Dung
 * Ma sinh vien: 2124110162
 * De tai: Tiem Tap hoa Ngoc Mai - Buoi 5 (Tiet 3)
 * Mo ta: DTO hung du lieu ket qua thong ke tu Stored Procedure
 */
namespace MiniSupermarket.API.Models;

public class CashierRevenueDto
{
    public string CashierUsername { get; set; } = string.Empty;
    public int TotalOrders { get; set; }
    public decimal TotalRevenue { get; set; }
    public int TotalPointsAwarded { get; set; }
}

public class TopSellingProductDto
{
    public int ProductId { get; set; }
    public string Barcode { get; set; } = string.Empty;
    public string ProductName { get; set; } = string.Empty;
    public int TotalQuantitySold { get; set; }
    public decimal TotalRevenue { get; set; }
}
