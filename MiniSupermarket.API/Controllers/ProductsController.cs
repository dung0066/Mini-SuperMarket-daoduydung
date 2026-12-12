using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Data;

namespace MiniSupermarket.API.Controllers;

[ApiController, Authorize(Roles = "Admin,Cashier"), Route("api/products")]
public class ProductsController(SupermarketDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll() =>
        Ok(await db.Products.AsNoTracking().OrderBy(p => p.ProductId)
            .Select(p => new { p.Barcode, p.ProductName, GroupName = p.Category!.CategoryName,
                p.Price, p.StockQuantity }).ToListAsync());
}
