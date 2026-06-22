using Demo.Domain.Features.AdminUserFeature;
using Demo.Domain.Features.AuthFeature;
using Demo.Domain.Features.RoleFeature;
using Demo.Shared.Auth;
using Microsoft.Extensions.DependencyInjection;

namespace Demo.Domain;

public static class DependencyInjection
{
    public static IServiceCollection AddDomainServices(this IServiceCollection services)
    {
        services.AddScoped<IPasswordHasher, PasswordHasher>();
        services.AddScoped<IJwtProvider, JwtProvider>();
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IRoleService, RoleService>();
        services.AddScoped<IAdminUserService, AdminUserService>();

        return services;
    }
}
