using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Data;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using MiniSupermarket.API.Models;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Security.Cryptography;

var builder = WebApplication.CreateBuilder(args);
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Thiếu DefaultConnection trong appsettings.json");
builder.Services.AddDbContext<SupermarketDbContext>(options =>
    options.UseSqlServer(connectionString));

var jwt = builder.Configuration.GetSection("JwtSettings");
var secret = jwt["Secret"];
// Dùng khóa tạm cho bài thực hành nếu chưa cấu hình khóa riêng trên máy.
var keyBytes = string.IsNullOrWhiteSpace(secret)
    ? RandomNumberGenerator.GetBytes(32)
    : System.Text.Encoding.UTF8.GetBytes(secret);
if (keyBytes.Length < 32)
    throw new InvalidOperationException("JwtSettings:Secret cần ít nhất 32 byte.");
var signingKey = new SymmetricSecurityKey(keyBytes);
builder.Services.AddSingleton(signingKey);
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options => options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = signingKey,
        ValidateIssuer = true,
        ValidIssuer = jwt["Issuer"],
        ValidateAudience = true,
        ValidAudience = jwt["Audience"],
        ValidateLifetime = true,
        ClockSkew = TimeSpan.Zero
    });
builder.Services.AddAuthorization();
builder.Services.AddScoped<IPasswordHasher<User>, PasswordHasher<User>>();
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo { Title = "Tiệm Tạp hóa Ngọc Mai", Version = "v1" });
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Type = SecuritySchemeType.Http, Scheme = "bearer", BearerFormat = "JWT",
        Description = "Dán chuỗi token nhận được sau khi đăng nhập."
    });
    options.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        [new OpenApiSecurityScheme { Reference = new OpenApiReference
            { Type = ReferenceType.SecurityScheme, Id = "Bearer" } }] = Array.Empty<string>()
    });
});

var app = builder.Build();
var setupOnly = args.Contains("--setup-db");
var prepareOnLaunch = app.Environment.IsDevelopment() && app.Configuration.GetValue<bool>("NgocMai:PrepareDatabase");
if (setupOnly || prepareOnLaunch)
{
    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<SupermarketDbContext>();
    await db.Database.MigrateAsync();
    await DemoAccountUpgrade.UpgradeLegacyPasswordsAsync(
        db, scope.ServiceProvider.GetRequiredService<IPasswordHasher<User>>());
    await StoredProcedureSeeder.EnsureCreatedAsync(connectionString);
    Console.WriteLine("Ngọc Mai • Cơ sở dữ liệu và Stored Procedure Buổi 5 đã sẵn sàng.");
    if (setupOnly) return;
}
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();
app.MapGet("/api/status", () => Results.Ok(new
{
    service = "ngoc-mai-desktop",
    protocol = 2
})).ExcludeFromDescription();
app.MapControllers();
app.Run();
