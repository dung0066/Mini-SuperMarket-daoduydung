using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Data;

namespace MiniSupermarket.API.Controllers;

[ApiController, Authorize(Roles = "Admin,Cashier,Warehouse"), Route("api/products")]
public class ProductsController(SupermarketDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll() =>
        Ok(await db.Products
            .AsNoTracking()
            .OrderBy(p => p.ProductId)
            .Select(p => new
            {
                p.Barcode,
                p.ProductName,
                GroupName = p.Category!.CategoryName,
                p.Price,
                p.StockQuantity,
                IsLowStock = p.StockQuantity <= 20
            })
            .ToListAsync());

    // Bài tập 1: Lấy danh sách sản phẩm kèm tên danh mục bằng Eager Loading (.Include)
    [HttpGet("with-category")]
    public async Task<IActionResult> GetWithCategory() =>
        Ok(await db.Products
            .Include(p => p.Category)
            .AsNoTracking()
            .OrderBy(p => p.ProductId)
            .Select(p => new
            {
                p.ProductId,
                p.Barcode,
                p.ProductName,
                p.Price,
                p.StockQuantity,
                IsLowStock = p.StockQuantity <= 20,
                p.CategoryId,
                CategoryName = p.Category != null ? p.Category.CategoryName : string.Empty
            })
            .ToListAsync());
}
