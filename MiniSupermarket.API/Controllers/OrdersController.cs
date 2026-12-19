using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Data;
using MiniSupermarket.API.Models;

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

    // Buổi 4 – Thanh toán quầy POS. Giá và tổng tiền luôn tính lại từ CSDL (không tin dữ liệu từ Client),
    // trừ kho có điều kiện và lưu hóa đơn trong cùng một giao dịch.
    [HttpPost("checkout")]
    public async Task<IActionResult> Checkout([FromBody] CheckoutRequest request, CancellationToken cancellationToken)
    {
        if (request.Items is null || request.Items.Count == 0 || request.Items.Any(i => i.Quantity <= 0))
            return BadRequest(new { message = "Giỏ hàng trống hoặc số lượng không hợp lệ!" });

        var wanted = request.Items.GroupBy(i => i.ProductId)
            .ToDictionary(g => g.Key, g => g.Sum(i => i.Quantity));
        var ids = wanted.Keys.ToList();
        var products = await db.Products.AsNoTracking()
            .Where(p => ids.Contains(p.ProductId)).ToDictionaryAsync(p => p.ProductId, cancellationToken);
        if (products.Count != ids.Count)
            return BadRequest(new { message = "Có sản phẩm trong giỏ không còn tồn tại!" });

        decimal total = wanted.Sum(w => products[w.Key].Price * w.Value);
        if (request.CashReceived is not null && request.CashReceived < total)
            return BadRequest(new { message = "Tiền khách đưa chưa đủ để thanh toán!" });

        Customer? customer;
        if (string.IsNullOrWhiteSpace(request.CustomerPhone))
            customer = await GetOrCreateWalkInAsync(cancellationToken);
        else
        {
            string phone = request.CustomerPhone.Trim();
            customer = await db.Customers.FirstOrDefaultAsync(c => c.PhoneNumber == phone, cancellationToken);
            if (customer is null) return BadRequest(new { message = "Không tìm thấy khách hàng có số điện thoại này!" });
        }

        await using var transaction = await db.Database.BeginTransactionAsync(cancellationToken);

        // Trừ kho có điều kiện: nếu có người khác vừa mua hết hàng, câu lệnh không cập nhật dòng nào.
        foreach (var (productId, quantity) in wanted)
        {
            int updated = await db.Products
                .Where(p => p.ProductId == productId && p.StockQuantity >= quantity)
                .ExecuteUpdateAsync(set => set.SetProperty(p => p.StockQuantity, p => p.StockQuantity - quantity),
                    cancellationToken);
            if (updated == 0)
            {
                await transaction.RollbackAsync(cancellationToken);
                return Conflict(new { message = $"“{products[productId].ProductName}” không đủ tồn kho!" });
            }
        }

        var now = DateTime.Now;
        string prefix = $"NM{now:yyyyMMdd}-";
        int sequence = await db.Orders.CountAsync(o => o.OrderCode.StartsWith(prefix), cancellationToken) + 1;
        int points = (int)(total / 10000m);
        var order = new Order
        {
            OrderCode = $"{prefix}{sequence:000}",
            CreatedDate = now,
            CustomerId = customer.CustomerId,
            CashierUsername = this.User.Identity?.Name ?? "unknown",
            TotalItems = wanted.Values.Sum(),
            FinalAmount = total,
            RewardPoints = points,
            OrderDetails = wanted.Select(w => new OrderDetail
            {
                ProductId = w.Key,
                Quantity = w.Value,
                UnitPrice = products[w.Key].Price,
                LineTotal = products[w.Key].Price * w.Value
            }).ToList()
        };
        db.Orders.Add(order);
        if (points > 0)
            await db.Customers.Where(c => c.CustomerId == customer.CustomerId)
                .ExecuteUpdateAsync(set => set.SetProperty(c => c.RewardPoints, c => c.RewardPoints + points),
                    cancellationToken);
        await db.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);

        return Ok(new { order.OrderId, order.OrderCode, order.FinalAmount, order.TotalItems, order.RewardPoints });
    }

    private async Task<Customer> GetOrCreateWalkInAsync(CancellationToken cancellationToken)
    {
        const string walkInPhone = "0000000000";
        var walkIn = await db.Customers.FirstOrDefaultAsync(c => c.PhoneNumber == walkInPhone, cancellationToken);
        if (walkIn is not null) return walkIn;

        walkIn = new Customer { CustomerName = "Khách vãng lai", PhoneNumber = walkInPhone, MembershipRank = "Chuẩn" };
        db.Customers.Add(walkIn);
        await db.SaveChangesAsync(cancellationToken);
        return walkIn;
    }
}

public sealed record CheckoutItem(int ProductId, int Quantity);

public sealed record CheckoutRequest(string? CustomerPhone, decimal? CashReceived, List<CheckoutItem> Items);
