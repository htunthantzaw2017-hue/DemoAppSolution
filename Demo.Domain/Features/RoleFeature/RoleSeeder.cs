using Demo.Database.AppDbContextModels;
using Microsoft.EntityFrameworkCore;

namespace Demo.Domain.Features.RoleFeature;

public static class RoleSeeder
{
    public static async Task SeedAsync(AppDbContext db)
    {
        if (await db.Roles.AnyAsync())
        {
            return;
        }

        db.Roles.Add(new Role
        {
            Code = "SuperAdmin",
            Name = "Super Admin",
            IsSystem = true,
            CreatedAt = DateTime.UtcNow
        });

        await db.SaveChangesAsync();
    }
}
