/*
 * Ho ten sinh vien: Dao Duy Dung
 * Ma sinh vien: 2124110162
 * De tai: Tiem Tap hoa Ngoc Mai - Buoi 5 (Tiet 3)
 * Mo ta: Bao cao doanh thu nhanh (Buoi 4) va goi Stored Procedure bang ADO.NET (Buoi 5)
 */
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Data;
using MiniSupermarket.API.Models;
using System.Data;

namespace MiniSupermarket.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ReportsController(SupermarketDbContext db, IConfiguration configuration) : ControllerBase
{
    /// <summary>Buổi 4 – Báo cáo doanh thu nhanh theo ngày. Số liệu tài chính chỉ dành cho Admin.</summary>
    [HttpGet("quick")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Quick([FromQuery] DateTime? date, CancellationToken cancellationToken)
    {
        var start = (date ?? DateTime.Today).Date;
        var end = start.AddDays(1);

        var orders = db.Orders.AsNoTracking().Where(o => o.CreatedDate >= start && o.CreatedDate < end);
        int totalOrders = await orders.CountAsync(cancellationToken);
        decimal totalRevenue = await orders.SumAsync(o => (decimal?)o.FinalAmount, cancellationToken) ?? 0m;

        var best = await db.OrderDetails.AsNoTracking()
            .Where(d => d.Order!.CreatedDate >= start && d.Order.CreatedDate < end)
            .GroupBy(d => d.Product!.ProductName)
            .Select(g => new { ProductName = g.Key, Quantity = g.Sum(d => d.Quantity) })
            .OrderByDescending(x => x.Quantity)
            .ThenBy(x => x.ProductName)
            .FirstOrDefaultAsync(cancellationToken);

        return Ok(new
        {
            TotalOrders = totalOrders,
            TotalRevenue = totalRevenue,
            BestSeller = best?.ProductName,
            BestSellerQuantity = best?.Quantity ?? 0
        });
    }

    // =========================================================================
    // BUOI 5 (TIET 3): GOI STORED PROCEDURE sp_GetRevenueByCashier QUA SQLDATAREADER
    // GET: api/Reports/revenue-by-cashier
    // =========================================================================
    [HttpGet("revenue-by-cashier")]
    [AllowAnonymous]
    public IActionResult GetRevenueByCashier()
    {
        var reportList = new List<CashierRevenueDto>();
        string connectionString = configuration.GetConnectionString("DefaultConnection")!;

        using (SqlConnection connection = new SqlConnection(connectionString))
        {
            using (SqlCommand command = new SqlCommand("sp_GetRevenueByCashier", connection))
            {
                command.CommandType = CommandType.StoredProcedure;

                try
                {
                    connection.Open();

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            var item = new CashierRevenueDto
                            {
                                CashierUsername = reader["CashierUsername"].ToString() ?? string.Empty,
                                TotalOrders = Convert.ToInt32(reader["TotalOrders"]),
                                TotalRevenue = reader["TotalRevenue"] != DBNull.Value
                                    ? Convert.ToDecimal(reader["TotalRevenue"])
                                    : 0m,
                                TotalPointsAwarded = reader["TotalPointsAwarded"] != DBNull.Value
                                    ? Convert.ToInt32(reader["TotalPointsAwarded"])
                                    : 0
                            };

                            reportList.Add(item);
                        }
                    }
                }
                catch (SqlException ex)
                {
                    return StatusCode(500, new
                    {
                        success = false,
                        message = "Lỗi thực thi Stored Procedure trên SQL Server: " + ex.Message
                    });
                }
            }
        }

        return Ok(new
        {
            success = true,
            generatedAt = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
            totalCashiers = reportList.Count,
            grandTotalRevenue = reportList.Sum(x => x.TotalRevenue),
            data = reportList
        });
    }

    // =========================================================================
    // BUOI 5 (BAI TAP 3.1): BAO CAO DOANH THU THEO KHOANG NGAY (CO THAM SO)
    // GET: api/Reports/revenue-by-date-range?fromDate=2026-10-01&toDate=2026-12-31
    // =========================================================================
    [HttpGet("revenue-by-date-range")]
    [AllowAnonymous]
    public IActionResult GetRevenueByDateRange([FromQuery] DateTime? fromDate, [FromQuery] DateTime? toDate)
    {
        DateTime start = (fromDate ?? new DateTime(2026, 1, 1)).Date;
        DateTime end = (toDate ?? DateTime.Today).Date.AddDays(1).AddTicks(-1);

        if (start > end)
        {
            return BadRequest(new { success = false, message = "Ngày bắt đầu (fromDate) phải nhỏ hơn hoặc bằng ngày kết thúc (toDate)!" });
        }

        var reportList = new List<CashierRevenueDto>();
        string connectionString = configuration.GetConnectionString("DefaultConnection")!;

        using (SqlConnection connection = new SqlConnection(connectionString))
        {
            using (SqlCommand command = new SqlCommand("sp_GetRevenueByDateRange", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@FromDate", start);
                command.Parameters.AddWithValue("@ToDate", end);

                try
                {
                    connection.Open();

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            reportList.Add(new CashierRevenueDto
                            {
                                CashierUsername = reader["CashierUsername"].ToString() ?? string.Empty,
                                TotalOrders = Convert.ToInt32(reader["TotalOrders"]),
                                TotalRevenue = reader["TotalRevenue"] != DBNull.Value
                                    ? Convert.ToDecimal(reader["TotalRevenue"])
                                    : 0m,
                                TotalPointsAwarded = reader["TotalPointsAwarded"] != DBNull.Value
                                    ? Convert.ToInt32(reader["TotalPointsAwarded"])
                                    : 0
                            });
                        }
                    }
                }
                catch (SqlException ex)
                {
                    return StatusCode(500, new
                    {
                        success = false,
                        message = "Lỗi thực thi Stored Procedure trên SQL Server: " + ex.Message
                    });
                }
            }
        }

        return Ok(new
        {
            success = true,
            fromDate = start.ToString("yyyy-MM-dd"),
            toDate = end.ToString("yyyy-MM-dd"),
            totalCashiers = reportList.Count,
            grandTotalRevenue = reportList.Sum(x => x.TotalRevenue),
            data = reportList
        });
    }

    // =========================================================================
    // BUOI 5 (BAI TAP 3.2): TOP 5 SAN PHAM BAN CHAY NHAT
    // GET: api/Reports/top-5-selling-products
    // =========================================================================
    [HttpGet("top-5-selling-products")]
    [AllowAnonymous]
    public IActionResult GetTop5SellingProducts()
    {
        var topProducts = new List<TopSellingProductDto>();
        string connectionString = configuration.GetConnectionString("DefaultConnection")!;

        using (SqlConnection connection = new SqlConnection(connectionString))
        {
            using (SqlCommand command = new SqlCommand("sp_GetTop5SellingProducts", connection))
            {
                command.CommandType = CommandType.StoredProcedure;

                try
                {
                    connection.Open();

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            topProducts.Add(new TopSellingProductDto
                            {
                                ProductId = Convert.ToInt32(reader["ProductId"]),
                                Barcode = reader["Barcode"].ToString() ?? string.Empty,
                                ProductName = reader["ProductName"].ToString() ?? string.Empty,
                                TotalQuantitySold = reader["TotalQuantitySold"] != DBNull.Value
                                    ? Convert.ToInt32(reader["TotalQuantitySold"])
                                    : 0,
                                TotalRevenue = reader["TotalRevenue"] != DBNull.Value
                                    ? Convert.ToDecimal(reader["TotalRevenue"])
                                    : 0m
                            });
                        }
                    }
                }
                catch (SqlException ex)
                {
                    return StatusCode(500, new
                    {
                        success = false,
                        message = "Lỗi thực thi Stored Procedure trên SQL Server: " + ex.Message
                    });
                }
            }
        }

        return Ok(new
        {
            success = true,
            generatedAt = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
            totalItems = topProducts.Count,
            data = topProducts
        });
    }
}
