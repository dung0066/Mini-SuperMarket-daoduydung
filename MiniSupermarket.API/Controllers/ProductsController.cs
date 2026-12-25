using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Data;
using MiniSupermarket.API.Models;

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

    // Buổi 6 – Phân trang LINQ (.Skip / .Take) + Eager Loading (.Include) + Tìm kiếm + Lọc nhóm hàng (Bài 6.2)
    // GET: api/products/paged?keyword=sua&categoryId=1&pageNumber=1&pageSize=5
    [HttpGet("paged")]
    [AllowAnonymous]
    public async Task<IActionResult> GetPagedProducts(
        [FromQuery] string? keyword,
        [FromQuery] int? categoryId,
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 5,
        CancellationToken cancellationToken = default)
    {
        if (pageNumber < 1) pageNumber = 1;
        if (pageSize < 1 || pageSize > 50) pageSize = 5;

        var query = db.Products
            .Include(p => p.Category)
            .AsNoTracking()
            .AsQueryable();

        if (categoryId.HasValue && categoryId.Value > 0)
        {
            query = query.Where(p => p.CategoryId == categoryId.Value);
        }

        if (!string.IsNullOrWhiteSpace(keyword))
        {
            string search = keyword.Trim().ToLower();
            query = query.Where(p => p.ProductName.ToLower().Contains(search)
                                  || p.Barcode.ToLower().Contains(search));
        }

        int totalItems = await query.CountAsync(cancellationToken);
        int totalPages = (int)Math.Ceiling((double)totalItems / pageSize);
        if (totalPages > 0 && pageNumber > totalPages) pageNumber = totalPages;

        var items = await query
            .OrderBy(p => p.ProductId)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .Select(p => new ProductItemDto
            {
                ProductId = p.ProductId,
                Barcode = p.Barcode,
                ProductName = p.ProductName,
                Price = p.Price,
                StockQuantity = p.StockQuantity,
                CategoryId = p.CategoryId,
                CategoryName = p.Category != null ? p.Category.CategoryName : string.Empty
            })
            .ToListAsync(cancellationToken);

        return Ok(new PagedResult<ProductItemDto>
        {
            CurrentPage = pageNumber,
            PageSize = pageSize,
            TotalItems = totalItems,
            TotalPages = totalPages,
            Items = items
        });
    }

    // Buổi 4 – Tra cứu theo mã vạch cho màn hình POS (Admin, Cashier, Warehouse)
    [HttpGet("barcode/{barcode}")]
    public async Task<IActionResult> GetByBarcode(string barcode, CancellationToken cancellationToken)
    {
        var product = await db.Products.AsNoTracking()
            .Where(p => p.Barcode == barcode.Trim())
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
            .FirstOrDefaultAsync(cancellationToken);

        return product is null ? NotFound(new { message = "Không tìm thấy sản phẩm có mã vạch này!" }) : Ok(product);
    }

    // Buổi 4 – CRUD sản phẩm cho Thủ kho và Quản trị viên
    [Authorize(Roles = "Admin,Warehouse")]
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] ProductInput input, CancellationToken cancellationToken)
    {
        var error = await ValidateAsync(input, null, cancellationToken);
        if (error is not null) return error;

        var product = new Product
        {
            Barcode = input.Barcode.Trim(),
            ProductName = input.ProductName.Trim(),
            Price = input.Price,
            StockQuantity = input.StockQuantity,
            CategoryId = input.CategoryId
        };
        db.Products.Add(product);
        await db.SaveChangesAsync(cancellationToken);
        return CreatedAtAction(nameof(GetByBarcode), new { barcode = product.Barcode },
            new { product.ProductId, product.Barcode, product.ProductName, product.Price, product.StockQuantity, product.CategoryId });
    }

    [Authorize(Roles = "Admin,Warehouse")]
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] ProductInput input, CancellationToken cancellationToken)
    {
        var product = await db.Products.FindAsync([id], cancellationToken);
        if (product is null) return NotFound(new { message = "Không tìm thấy sản phẩm cần sửa!" });

        var error = await ValidateAsync(input, id, cancellationToken);
        if (error is not null) return error;

        product.Barcode = input.Barcode.Trim();
        product.ProductName = input.ProductName.Trim();
        product.Price = input.Price;
        product.StockQuantity = input.StockQuantity;
        product.CategoryId = input.CategoryId;
        await db.SaveChangesAsync(cancellationToken);
        return NoContent();
    }

    [Authorize(Roles = "Admin,Warehouse")]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var product = await db.Products.FindAsync([id], cancellationToken);
        if (product is null) return NotFound(new { message = "Không tìm thấy sản phẩm cần xóa!" });
        if (await db.OrderDetails.AnyAsync(d => d.ProductId == id, cancellationToken))
            return Conflict(new { message = "Sản phẩm đã có trong hóa đơn bán hàng, không thể xóa!" });

        db.Products.Remove(product);
        await db.SaveChangesAsync(cancellationToken);
        return NoContent();
    }

    private async Task<IActionResult?> ValidateAsync(ProductInput input, int? currentId, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(input.Barcode) || input.Barcode.Trim().Length > 50)
            return BadRequest(new { message = "Mã vạch bắt buộc và không vượt quá 50 ký tự!" });
        if (string.IsNullOrWhiteSpace(input.ProductName) || input.ProductName.Trim().Length > 150)
            return BadRequest(new { message = "Tên sản phẩm bắt buộc và không vượt quá 150 ký tự!" });
        if (input.Price < 0) return BadRequest(new { message = "Giá bán phải lớn hơn hoặc bằng 0!" });
        if (input.StockQuantity < 0) return BadRequest(new { message = "Số lượng tồn kho không được âm!" });
        if (!await db.Categories.AnyAsync(c => c.CategoryId == input.CategoryId, cancellationToken))
            return BadRequest(new { message = "Nhóm hàng không tồn tại!" });

        string barcode = input.Barcode.Trim();
        if (await db.Products.AnyAsync(p => p.Barcode == barcode && p.ProductId != currentId, cancellationToken))
            return Conflict(new { message = "Mã vạch này đã thuộc về một sản phẩm khác!" });
        return null;
    }
}

public sealed record ProductInput(string Barcode, string ProductName, decimal Price, int StockQuantity, int CategoryId);
