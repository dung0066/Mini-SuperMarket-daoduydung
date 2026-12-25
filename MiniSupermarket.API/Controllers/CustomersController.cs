using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Controllers
{
    [Authorize(Roles = "Admin,Cashier")]
    [ApiController]
    [Route("api/[controller]")]
    public class CustomersController(SupermarketDbContext db) : ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> GetAll() => Ok(await db.Customers.AsNoTracking().OrderBy(c => c.CustomerId).ToListAsync());

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var customer = await db.Customers.FindAsync(id);
            return customer is null ? NotFound(new { message = "Không tìm thấy khách hàng!" }) : Ok(customer);
        }

        // Buổi 6 (Bài 6.1) – Phân trang khách hàng thân thiết, sắp xếp giảm dần theo điểm thưởng RewardPoints
        // GET: api/customers/paged?keyword=&pageNumber=1&pageSize=5
        [HttpGet("paged")]
        [AllowAnonymous]
        public async Task<IActionResult> GetPagedCustomers(
            [FromQuery] string? keyword,
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 5,
            CancellationToken cancellationToken = default)
        {
            if (pageNumber < 1) pageNumber = 1;
            if (pageSize < 1 || pageSize > 50) pageSize = 5;

            var query = db.Customers
                .AsNoTracking()
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(keyword))
            {
                string search = keyword.Trim().ToLower();
                query = query.Where(c => c.CustomerName.ToLower().Contains(search)
                                      || c.PhoneNumber.Contains(search));
            }

            int totalItems = await query.CountAsync(cancellationToken);
            int totalPages = (int)Math.Ceiling((double)totalItems / pageSize);
            if (totalPages > 0 && pageNumber > totalPages) pageNumber = totalPages;

            var items = await query
                .OrderByDescending(c => c.RewardPoints)
                .ThenBy(c => c.CustomerId)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(cancellationToken);

            return Ok(new PagedResult<Customer>
            {
                CurrentPage = pageNumber,
                PageSize = pageSize,
                TotalItems = totalItems,
                TotalPages = totalPages,
                Items = items
            });
        }

        [HttpGet("search")]
        public async Task<IActionResult> Search([FromQuery] string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
                return BadRequest(new { message = "Vui lòng nhập tên hoặc số điện thoại cần tìm!" });
            return Ok(await db.Customers.AsNoTracking().Where(c =>
                c.CustomerName.Contains(keyword)
                || c.PhoneNumber.Contains(keyword)).ToListAsync());
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Customer newCustomer)
        {
            if (string.IsNullOrWhiteSpace(newCustomer.CustomerName) ||
                string.IsNullOrWhiteSpace(newCustomer.PhoneNumber))
                return BadRequest(new { message = "Tên khách hàng và số điện thoại không được để trống!" });
            if (await db.Customers.AnyAsync(c => c.PhoneNumber == newCustomer.PhoneNumber))
                return Conflict(new { message = "Số điện thoại này đã tồn tại trong hệ thống!" });

            newCustomer.CustomerId = 0;
            db.Customers.Add(newCustomer);
            await db.SaveChangesAsync();
            return CreatedAtAction(nameof(GetById), new { id = newCustomer.CustomerId }, newCustomer);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] Customer updated)
        {
            var customer = await db.Customers.FindAsync(id);
            if (customer is null) return NotFound(new { message = "Không tìm thấy khách hàng cần sửa!" });
            if (string.IsNullOrWhiteSpace(updated.CustomerName) || string.IsNullOrWhiteSpace(updated.PhoneNumber))
                return BadRequest(new { message = "Tên và số điện thoại không được để trống!" });
            if (await db.Customers.AnyAsync(c => c.CustomerId != id && c.PhoneNumber == updated.PhoneNumber))
                return Conflict(new { message = "Số điện thoại này đã tồn tại trong hệ thống!" });
            customer.CustomerName = updated.CustomerName;
            customer.PhoneNumber = updated.PhoneNumber;
            customer.Address = updated.Address;
            customer.RewardPoints = updated.RewardPoints;
            customer.MembershipRank = updated.MembershipRank;
            await db.SaveChangesAsync();
            return NoContent();
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var customer = await db.Customers.FindAsync(id);
            if (customer is null) return NotFound(new { message = "Không tìm thấy khách hàng cần xóa!" });
            if (await db.Orders.AnyAsync(o => o.CustomerId == id))
                return Conflict(new { message = "Khách hàng đã có hóa đơn mua hàng, không thể xóa!" });
            db.Customers.Remove(customer);
            await db.SaveChangesAsync();
            return NoContent();
        }
    }
}
