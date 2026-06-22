using Demo.Database.AppDbContextModels;
using Demo.Domain.Features.AdminUserFeature;
using Demo.Domain.Features.RoleFeature;
using Demo.Shared.Auth;

namespace Demo.Domain.Data;

public static class DbSeeder
{
    public static async Task SeedAsync(AppDbContext db, IPasswordHasher passwordHasher)
    {
        await RoleSeeder.SeedAsync(db);
        await AdminUserSeeder.SeedAsync(db, passwordHasher);
    }
}
