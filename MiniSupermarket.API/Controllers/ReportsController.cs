using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Data;

namespace MiniSupermarket.API.Controllers;

/// <summary>Buổi 4 – Báo cáo doanh thu nhanh. Số liệu tài chính chỉ dành cho Admin.</summary>
[ApiController]
[Authorize(Roles = "Admin")]
[Route("api/reports")]
public class ReportsController(SupermarketDbContext db) : ControllerBase
{
    [HttpGet("quick")]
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
}
