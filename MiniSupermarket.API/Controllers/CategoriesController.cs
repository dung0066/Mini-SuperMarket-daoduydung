using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Data;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Controllers
{
    [Route("api/[controller]")]
    [Authorize]
    [ApiController]
    public class CategoriesController(SupermarketDbContext db) : ControllerBase
    {
        [HttpGet("admin-dashboard")]
        [Authorize(Roles = "Admin")]
        public IActionResult GetAdminDashboard() => Ok(new { message = "Chào mừng Admin!" });

        [HttpGet("staff-pos")]
        [Authorize(Roles = "Admin,Cashier")]
        public IActionResult GetStaffPos() => Ok(new { message = "Màn hình POS sẵn sàng phục vụ." });

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await db.Categories.AsNoTracking().OrderBy(c => c.CategoryId).ToListAsync());
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var cat = await db.Categories.FindAsync(id);

            if (cat == null)
                return NotFound(new { message = "Không tìm thấy nhóm hàng!" });

            return Ok(cat);
        }

        [HttpGet("search")]
        public async Task<IActionResult> Search([FromQuery] string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
                return BadRequest(new { message = "Vui lòng nhập từ khóa!" });

            var result = await db.Categories.AsNoTracking()
                .Where(c => c.CategoryName.Contains(
                    keyword))
                .ToListAsync();

            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Category newCat)
        {
            if (string.IsNullOrWhiteSpace(newCat.CategoryName))
                return BadRequest(new { message = "Tên không được trống!" });

            if (await db.Categories.AnyAsync(c => c.CategoryName == newCat.CategoryName))
                return Conflict(new { message = "Tên nhóm hàng này đã tồn tại!" });

            newCat.CategoryId = 0;

            db.Categories.Add(newCat);

            await db.SaveChangesAsync();
            return CreatedAtAction(
                nameof(GetById),
                new { id = newCat.CategoryId },
                newCat);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] Category updateCat)
        {
            var cat = await db.Categories.FindAsync(id);

            if (cat == null)
                return NotFound(new { message = "Không tìm thấy nhóm hàng cần sửa!" });

            if (await db.Categories.AnyAsync(c => c.CategoryId != id && c.CategoryName == updateCat.CategoryName))
                return Conflict(new { message = "Tên nhóm hàng này đã tồn tại!" });

            cat.CategoryName = updateCat.CategoryName;
            cat.Description = updateCat.Description;

            await db.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var cat = await db.Categories.FindAsync(id);

            if (cat == null)
                return NotFound(new { message = "Không tìm thấy nhóm hàng cần xóa!" });

            if (await db.Products.AnyAsync(p => p.CategoryId == id))
                return Conflict(new { message = "Nhóm còn sản phẩm. Hãy chuyển sản phẩm trước khi xóa." });
            db.Categories.Remove(cat);

            await db.SaveChangesAsync();
            return NoContent();
        }
    }
}
