using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Data;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Controllers;

/// <summary>Buổi 4 – Quản trị tài khoản & phân quyền. Chỉ Admin được gọi.</summary>
[ApiController]
[Authorize(Roles = "Admin")]
[Route("api/users")]
public class UsersController(SupermarketDbContext db, IPasswordHasher<User> hasher) : ControllerBase
{
    private static readonly string[] Roles = ["Admin", "Cashier", "Warehouse"];

    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken) =>
        Ok(await db.Users.AsNoTracking()
            .OrderBy(u => u.UserId)
            .Select(u => new { Id = u.UserId, u.Username, u.FullName, u.Role, u.IsActive })
            .ToListAsync(cancellationToken));

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateUserRequest request, CancellationToken cancellationToken)
    {
        string username = request.Username?.Trim() ?? string.Empty;
        string fullName = request.FullName?.Trim() ?? string.Empty;
        string? role = Roles.FirstOrDefault(r => string.Equals(r, request.Role?.Trim(), StringComparison.OrdinalIgnoreCase));

        if (username.Length is 0 or > 50) return BadRequest(new { message = "Tên đăng nhập bắt buộc và tối đa 50 ký tự!" });
        if (fullName.Length is 0 or > 100) return BadRequest(new { message = "Họ tên bắt buộc và tối đa 100 ký tự!" });
        if (string.IsNullOrEmpty(request.Password) || request.Password.Length < 6)
            return BadRequest(new { message = "Mật khẩu cần ít nhất 6 ký tự!" });
        if (role is null) return BadRequest(new { message = "Vai trò phải là Admin, Cashier hoặc Warehouse!" });
        if (await db.Users.AnyAsync(u => u.Username == username, cancellationToken))
            return Conflict(new { message = "Tên đăng nhập đã tồn tại!" });

        var user = new User { Username = username, FullName = fullName, Role = role, IsActive = true };
        user.PasswordHash = hasher.HashPassword(user, request.Password);
        db.Users.Add(user);
        await db.SaveChangesAsync(cancellationToken);
        return Ok(new { Id = user.UserId, user.Username, user.FullName, user.Role, user.IsActive });
    }

    [HttpPut("{id:int}/reset-password")]
    public async Task<IActionResult> ResetPassword(int id, [FromBody] ResetPasswordRequest request, CancellationToken cancellationToken)
    {
        string password = string.IsNullOrEmpty(request.NewPassword) ? "123456" : request.NewPassword;
        if (password.Length < 6) return BadRequest(new { message = "Mật khẩu cần ít nhất 6 ký tự!" });

        var user = await db.Users.FindAsync([id], cancellationToken);
        if (user is null) return NotFound(new { message = "Không tìm thấy tài khoản!" });

        user.PasswordHash = hasher.HashPassword(user, password);
        await db.SaveChangesAsync(cancellationToken);
        return NoContent();
    }

    [HttpPut("{id:int}/toggle-lock")]
    public async Task<IActionResult> ToggleLock(int id, CancellationToken cancellationToken)
    {
        var user = await db.Users.FindAsync([id], cancellationToken);
        if (user is null) return NotFound(new { message = "Không tìm thấy tài khoản!" });

        if (user.IsActive)
        {
            if (string.Equals(user.Username, this.User.Identity?.Name, StringComparison.OrdinalIgnoreCase))
                return Conflict(new { message = "Bạn không thể tự khóa tài khoản đang đăng nhập!" });
            if (user.Role == "Admin" && !await db.Users.AnyAsync(u => u.IsActive && u.Role == "Admin" && u.UserId != id, cancellationToken))
                return Conflict(new { message = "Phải còn ít nhất một quản trị viên đang hoạt động!" });
        }

        user.IsActive = !user.IsActive;
        await db.SaveChangesAsync(cancellationToken);
        return Ok(new { user.IsActive });
    }
}

public sealed record CreateUserRequest(string? Username, string? Password, string? FullName, string? Role);

public sealed record ResetPasswordRequest(string? NewPassword);
