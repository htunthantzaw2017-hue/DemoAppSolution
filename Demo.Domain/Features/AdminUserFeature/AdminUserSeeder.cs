using Demo.Database.AppDbContextModels;
using Demo.Shared.Auth;
using Microsoft.EntityFrameworkCore;

namespace Demo.Domain.Features.AdminUserFeature;

public static class AdminUserSeeder
{
    public static async Task SeedAsync(AppDbContext db, IPasswordHasher passwordHasher)
    {
        if (await db.AdminUsers.AnyAsync())
        {
            return;
        }

        var superAdminRole = await db.Roles
            .FirstAsync(r => r.Code == "SuperAdmin" && !r.IsDeleted);

        db.AdminUsers.Add(new AdminUser
        {
            UserName = "admin",
            Email = "admin@demo.local",
            PasswordHash = passwordHasher.Hash("Admin@123"),
            RoleId = superAdminRole.Id,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        });

        await db.SaveChangesAsync();
    }
}
