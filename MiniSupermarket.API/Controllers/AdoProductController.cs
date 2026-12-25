/*
 * Ho ten sinh vien: Dao Duy Dung
 * Ma sinh vien: 2124110162
 * De tai: Xay dung Ung dung Ho tro Nghiep vu Thu ngan va Quan ly Kho sieu thi - Tiem Tap hoa Ngoc Mai
 * Mo ta: Controller ADO.NET thuan - Tra cuu ma vach sieu toc (SqlDataReader) va mo hinh ngat ket noi (DataTable)
 */
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.Data;

namespace MiniSupermarket.API.Controllers;

// DTO tra cuu san pham cho quay POS Tiem Tap hoa Ngoc Mai
public class ProductLookupDto
{
    public int ProductId { get; set; }
    public string Barcode { get; set; } = string.Empty;
    public string ProductName { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int StockQuantity { get; set; }
}

[Route("api/ado-products")]
[ApiController]
[AllowAnonymous]
public class AdoProductController : ControllerBase
{
    private readonly IConfiguration _configuration;

    public AdoProductController(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    // =========================================================================
    // THAO TAC 1: TRA CUU THEO MA VACH (CONNECTED MODE - SQLDATAREADER)
    // GET: api/ado-products/barcode/NM0001
    // =========================================================================
    [HttpGet("barcode/{barcode}")]
    public IActionResult GetProductByBarcode(string barcode)
    {
        if (string.IsNullOrWhiteSpace(barcode))
        {
            return BadRequest(new { message = "Mã vạch không được để trống!" });
        }

        string connectionString = _configuration.GetConnectionString("DefaultConnection")!;

        using (SqlConnection connection = new SqlConnection(connectionString))
        {
            string query = @"SELECT ProductId, Barcode, ProductName, Price, StockQuantity
                             FROM Products
                             WHERE Barcode = @Barcode";

            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@Barcode", barcode.Trim());

                try
                {
                    connection.Open();

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            var productDto = new ProductLookupDto
                            {
                                ProductId = Convert.ToInt32(reader["ProductId"]),
                                Barcode = reader["Barcode"].ToString() ?? string.Empty,
                                ProductName = reader["ProductName"].ToString() ?? string.Empty,
                                Price = Convert.ToDecimal(reader["Price"]),
                                StockQuantity = Convert.ToInt32(reader["StockQuantity"])
                            };

                            return Ok(productDto);
                        }
                    }
                }
                catch (SqlException ex)
                {
                    return StatusCode(500, new { message = "Lỗi truy vấn SQL: " + ex.Message });
                }
            }
        }

        return NotFound(new { message = $"Không tìm thấy sản phẩm có mã vạch: {barcode}" });
    }

    // =========================================================================
    // THAO TAC 2: TAI DANH SACH LUU DEM (DISCONNECTED MODE - DATATABLE & ADAPTER)
    // GET: api/ado-products/disconnected-cache
    // =========================================================================
    [HttpGet("disconnected-cache")]
    public IActionResult GetProductsDisconnected()
    {
        string connectionString = _configuration.GetConnectionString("DefaultConnection")!;
        DataTable productTable = new DataTable("CachedProducts");

        using (SqlConnection connection = new SqlConnection(connectionString))
        {
            string query = @"SELECT ProductId, Barcode, ProductName, Price, StockQuantity
                             FROM Products
                             ORDER BY ProductId ASC";

            using (SqlCommand command = new SqlCommand(query, connection))
            {
                using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                {
                    adapter.Fill(productTable);
                }
            }
        }

        var resultList = new List<ProductLookupDto>();

        foreach (DataRow row in productTable.Rows)
        {
            resultList.Add(new ProductLookupDto
            {
                ProductId = Convert.ToInt32(row["ProductId"]),
                Barcode = row["Barcode"].ToString() ?? string.Empty,
                ProductName = row["ProductName"].ToString() ?? string.Empty,
                Price = Convert.ToDecimal(row["Price"]),
                StockQuantity = Convert.ToInt32(row["StockQuantity"])
            });
        }

        return Ok(new
        {
            totalLoaded = productTable.Rows.Count,
            cachedAt = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
            data = resultList
        });
    }

    // =========================================================================
    // BAI TAP 2.1: TRA CUU SAN PHAM SAP HET TON KHO (SQLDATAREADER)
    // GET: api/ado-products/filter-stock?minStock=50
    // =========================================================================
    [HttpGet("filter-stock")]
    public IActionResult FilterLowStock([FromQuery] int minStock = 50)
    {
        if (minStock < 0)
        {
            return BadRequest(new { message = "Ngưỡng tồn kho minStock phải lớn hơn hoặc bằng 0!" });
        }

        string connectionString = _configuration.GetConnectionString("DefaultConnection")!;
        var products = new List<ProductLookupDto>();

        using (SqlConnection connection = new SqlConnection(connectionString))
        {
            string query = @"SELECT ProductId, Barcode, ProductName, Price, StockQuantity
                             FROM Products
                             WHERE StockQuantity <= @MinStock
                             ORDER BY StockQuantity ASC, ProductId ASC";

            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@MinStock", minStock);

                try
                {
                    connection.Open();

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            products.Add(new ProductLookupDto
                            {
                                ProductId = Convert.ToInt32(reader["ProductId"]),
                                Barcode = reader["Barcode"].ToString() ?? string.Empty,
                                ProductName = reader["ProductName"].ToString() ?? string.Empty,
                                Price = Convert.ToDecimal(reader["Price"]),
                                StockQuantity = Convert.ToInt32(reader["StockQuantity"])
                            });
                        }
                    }
                }
                catch (SqlException ex)
                {
                    return StatusCode(500, new { message = "Lỗi truy vấn SQL: " + ex.Message });
                }
            }
        }

        return Ok(new
        {
            minStock,
            totalLowStock = products.Count,
            data = products
        });
    }

    // =========================================================================
    // BAI TAP 2.2: DEM SO LUONG SAN PHAM THEO NHOM DANH MUC (DATATABLE)
    // GET: api/ado-products/count-by-category
    // =========================================================================
    [HttpGet("count-by-category")]
    public IActionResult CountProductsByCategory()
    {
        string connectionString = _configuration.GetConnectionString("DefaultConnection")!;
        DataTable summaryTable = new DataTable("CategoryProductCounts");

        using (SqlConnection connection = new SqlConnection(connectionString))
        {
            string query = @"SELECT p.CategoryId, c.CategoryName, COUNT(*) AS Total
                             FROM Products p
                             INNER JOIN Categories c ON p.CategoryId = c.CategoryId
                             GROUP BY p.CategoryId, c.CategoryName
                             ORDER BY p.CategoryId ASC";

            using (SqlCommand command = new SqlCommand(query, connection))
            {
                using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                {
                    adapter.Fill(summaryTable);
                }
            }
        }

        var summary = new List<object>();
        foreach (DataRow row in summaryTable.Rows)
        {
            summary.Add(new
            {
                categoryId = Convert.ToInt32(row["CategoryId"]),
                categoryName = row["CategoryName"].ToString() ?? string.Empty,
                total = Convert.ToInt32(row["Total"])
            });
        }

        return Ok(new
        {
            totalCategories = summaryTable.Rows.Count,
            data = summary
        });
    }
}
