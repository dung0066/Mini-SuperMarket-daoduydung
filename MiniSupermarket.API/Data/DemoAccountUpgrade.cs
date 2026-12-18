using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Data;

internal static class DemoAccountUpgrade
{
    public static async Task UpgradeLegacyPasswordsAsync(SupermarketDbContext db, IPasswordHasher<User> hasher)
    {
        const string oldDemoPassword = "123456";
        var users = await db.Users.AsNoTracking()
            .Where(user => ((user.UserId == 1 && user.Username == "admin")
                         || (user.UserId == 2 && user.Username == "cashier"))
                         && user.PasswordHash == oldDemoPassword)
            .ToListAsync();

        foreach (var user in users)
        {
            var hash = hasher.HashPassword(user, oldDemoPassword);
            await db.Users.Where(candidate => candidate.UserId == user.UserId
                    && candidate.Username == user.Username && candidate.PasswordHash == oldDemoPassword)
                .ExecuteUpdateAsync(update => update.SetProperty(candidate => candidate.PasswordHash, hash));
        }
    }
}
