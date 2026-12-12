using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using MiniSupermarket.API.Data;

namespace MiniSupermarket.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController(SupermarketDbContext db, SymmetricSecurityKey signingKey, IConfiguration config) : ControllerBase
{
    [AllowAnonymous]
    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginRequestDto request)
    {
        var user = await db.Users.AsNoTracking()
            .FirstOrDefaultAsync(u => u.Username == request.Username && u.PasswordHash == request.Password);

        if (user is null)
            return Unauthorized(new { success = false, message = "Sai tài khoản hoặc mật khẩu!" });

        if (!user.IsActive)
            return Unauthorized(new { success = false, message = "Tài khoản nhân viên này đã bị khóa!" });

        var jwt = new JwtSecurityToken(
            config["JwtSettings:Issuer"],
            config["JwtSettings:Audience"],
            new[]
            {
                new Claim(ClaimTypes.Name, user.Username),
                new Claim(ClaimTypes.Role, user.Role)
            },
            expires: DateTime.UtcNow.AddHours(2),
            signingCredentials: new SigningCredentials(signingKey, SecurityAlgorithms.HmacSha256));

        return Ok(new
        {
            success = true,
            token = new JwtSecurityTokenHandler().WriteToken(jwt),
            role = user.Role,
            fullName = user.FullName
        });
    }
}

public record LoginRequestDto(string Username, string Password);
