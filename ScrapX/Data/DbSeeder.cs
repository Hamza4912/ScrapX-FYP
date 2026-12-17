using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using ScrapX.Data.Entities;
using ScrapX.Common;

namespace ScrapX.Data;

public static class DbSeeder
{
    public static async Task SeedAdminAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ScrapXContext>();
        var hasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher<AppUser>>();
        var config = scope.ServiceProvider.GetRequiredService<IConfiguration>();

        var phone = config["AdminSeed:Phone"];
        var password = config["AdminSeed:Password"];
        if (string.IsNullOrWhiteSpace(phone) || string.IsNullOrWhiteSpace(password))
            return;

        if (await db.AppUsers.AnyAsync(u => u.UserRole == Roles.Admin))
            return;

        var admin = new AppUser
        {
            UserRole = Roles.Admin,
            FullName = config["AdminSeed:FullName"] ?? "ScrapX Admin",
            Phone = phone,
            PasswordHash = "",
            IsPhoneVerified = true,
            Status = "Active",
            Language = "en"
        };
        admin.PasswordHash = hasher.HashPassword(admin, password);

        db.AppUsers.Add(admin);
        await db.SaveChangesAsync();
    }
}