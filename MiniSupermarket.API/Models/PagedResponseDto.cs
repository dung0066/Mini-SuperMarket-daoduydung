/*
 * Ho ten sinh vien: Dao Duy Dung
 * Ma sinh vien: 2124110162
 * De tai: Tiem Tap hoa Ngoc Mai - Buoi 6 (EF Core nang cao & Phan trang LINQ)
 * Mo ta: Lop DTO tong quat (Generic) chua du lieu phan trang tra ve cho Client
 */
namespace MiniSupermarket.API.Models;

// DTO chi tiet tung san pham tra ve kem ten nhom hang (Eager Loading)
public class ProductItemDto
{
    public int ProductId { get; set; }
    public string Barcode { get; set; } = string.Empty;
    public string ProductName { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int StockQuantity { get; set; }
    public bool IsLowStock => StockQuantity <= 20;
    public int CategoryId { get; set; }
    public string CategoryName { get; set; } = string.Empty;
}

// DTO bao boc ket qua phan trang chuan
public class PagedResult<T>
{
    public int CurrentPage { get; set; }
    public int PageSize { get; set; }
    public int TotalItems { get; set; }
    public int TotalPages { get; set; }
    public List<T> Items { get; set; } = new();
}
