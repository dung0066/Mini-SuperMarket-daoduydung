using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;

namespace MiniSupermarket.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController(SymmetricSecurityKey signingKey, IConfiguration config) : ControllerBase
{
    [AllowAnonymous]
    [HttpPost("login")]
    public IActionResult Login(LoginRequestDto request)
    {
        var role = (request.Username, request.Password) switch
        {
            ("admin", "123456") => "Admin",
            ("cashier", "123456") => "Cashier",
            _ => null
        };
        if (role is null)
            return Unauthorized(new { success = false, message = "Sai tài khoản hoặc mật khẩu!" });

        var jwt = new JwtSecurityToken(config["JwtSettings:Issuer"], config["JwtSettings:Audience"],
            new[] { new Claim(ClaimTypes.Name, request.Username), new Claim(ClaimTypes.Role, role) },
            expires: DateTime.UtcNow.AddHours(2),
            signingCredentials: new SigningCredentials(signingKey, SecurityAlgorithms.HmacSha256));
        return Ok(new { success = true, token = new JwtSecurityTokenHandler().WriteToken(jwt), role });
    }
}

public record LoginRequestDto(string Username, string Password);
