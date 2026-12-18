using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Data;

namespace MiniSupermarket.API.Controllers;

[ApiController]
[Authorize(Roles = "Admin,Cashier")]
[Route("api/orders")]
public class OrdersController(SupermarketDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken) =>
        Ok(await db.Orders
            .AsNoTracking()
            .OrderByDescending(order => order.CreatedDate)
            .ThenByDescending(order => order.OrderId)
            .Select(order => new
            {
                order.OrderId,
                order.OrderCode,
                order.CreatedDate,
                CustomerName = order.Customer!.CustomerName,
                order.CashierUsername,
                order.TotalItems,
                order.FinalAmount
            })
            .ToListAsync(cancellationToken));

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id, CancellationToken cancellationToken)
    {
        var order = await db.Orders.AsNoTracking()
            .Where(order => order.OrderId == id)
            .Select(order => new
            {
                order.OrderId,
                order.OrderCode,
                order.CreatedDate,
                CustomerName = order.Customer!.CustomerName,
                order.CashierUsername,
                order.TotalItems,
                order.FinalAmount,
                order.RewardPoints,
                Items = order.OrderDetails.OrderBy(detail => detail.OrderDetailId)
                    .Select(detail => new
                    {
                        Barcode = detail.Product!.Barcode,
                        ProductName = detail.Product!.ProductName,
                        detail.Quantity,
                        detail.UnitPrice,
                        detail.LineTotal
                    }).ToList()
            })
            .SingleOrDefaultAsync(cancellationToken);

        return order is null ? NotFound() : Ok(order);
    }
}
