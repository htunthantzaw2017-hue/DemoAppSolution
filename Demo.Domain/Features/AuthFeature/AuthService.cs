using System;
using System.Linq;
using System.Threading.Tasks;
using Demo.Contracts;
using Demo.Contracts.Auth;
using Demo.Database.AppDbContextModels;
using Demo.Shared.Auth;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace Demo.Domain.Features.AuthFeature;

public class AuthService : IAuthService
{
    private readonly AppDbContext _db;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IJwtProvider _jwtProvider;
    private readonly IConfiguration _configuration;

    public AuthService(
        AppDbContext db,
        IPasswordHasher passwordHasher,
        IJwtProvider jwtProvider,
        IConfiguration configuration)
    {
        _db = db;
        _passwordHasher = passwordHasher;
        _jwtProvider = jwtProvider;
        _configuration = configuration;
    }

    public async Task<Result<AuthTokenResponse>> LoginAsync(LoginRequest request)
    {
        var user = await _db.AdminUsers
            .Include(u => u.Role)
            .FirstOrDefaultAsync(u => u.UserName == request.UserName);

        if (user == null || !_passwordHasher.Verify(request.Password, user.PasswordHash))
        {
            return Result<AuthTokenResponse>.InvalidDataError("Invalid username or password.");
        }

        if (!user.IsActive)
        {
            return Result<AuthTokenResponse>.Error("User account is inactive.");
        }

        if (!int.TryParse(_configuration["Jwt:ExpireMinutes"], out var expireMinutes))
        {
            expireMinutes = 60;
        }
        var accessToken = _jwtProvider.GenerateAccessToken(
            user.Id.ToString(),
            user.UserName,
            user.Role?.Code ?? "User",
            expireMinutes);

        var refreshToken = _jwtProvider.GenerateRefreshToken();
        user.RefreshToken = refreshToken;
        user.RefreshTokenExpiryAt = DateTime.UtcNow.AddDays(7);
        user.LastLoginAt = DateTime.UtcNow;
        user.IsOnline = true;
        user.LastActivityAt = DateTime.UtcNow;

        await _db.SaveChangesAsync();

        return Result<AuthTokenResponse>.Success(new AuthTokenResponse
        {
            AccessToken = accessToken,
            AccessTokenExpiresAt = DateTime.UtcNow.AddMinutes(expireMinutes),
            RefreshToken = refreshToken,
            UserName = user.UserName,
            RoleCode = user.Role?.Code ?? "User"
        });
    }

    public async Task<Result<bool>> RegisterAsync(RegisterRequest request)
    {
        if (await _db.AdminUsers.AnyAsync(u => u.UserName == request.UserName))
        {
            return Result<bool>.DuplicateRecordError("Username already exists.");
        }

        if (await _db.AdminUsers.AnyAsync(u => u.Email == request.Email))
        {
            return Result<bool>.DuplicateRecordError("Email already exists.");
        }

        var defaultRole = await _db.Roles.FirstOrDefaultAsync(r => r.Code == "User");
        if (defaultRole == null)
        {
            // Create default role if it doesn't exist for demo purposes
            defaultRole = new Role { Code = "User", Name = "Standard User", IsSystem = true };
            _db.Roles.Add(defaultRole);
            await _db.SaveChangesAsync();
        }

        var user = new AdminUser
        {
            UserName = request.UserName,
            Email = request.Email,
            PasswordHash = _passwordHasher.Hash(request.Password),
            RoleId = defaultRole.Id,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        _db.AdminUsers.Add(user);
        await _db.SaveChangesAsync();

        return Result<bool>.Success(true, "Registration successful.");
    }

    public async Task<Result<AuthTokenResponse>> RefreshTokenAsync(RefreshTokenRequest request)
    {
        var user = await _db.AdminUsers
            .Include(u => u.Role)
            .FirstOrDefaultAsync(u => u.RefreshToken == request.RefreshToken);

        if (user == null || user.RefreshTokenExpiryAt < DateTime.UtcNow)
        {
            return Result<AuthTokenResponse>.InvalidDataError("Invalid or expired refresh token.");
        }

        if (!int.TryParse(_configuration["Jwt:ExpireMinutes"], out var expireMinutes))
        {
            expireMinutes = 60;
        }
        var accessToken = _jwtProvider.GenerateAccessToken(
            user.Id.ToString(),
            user.UserName,
            user.Role?.Code ?? "User",
            expireMinutes);

        var newRefreshToken = _jwtProvider.GenerateRefreshToken();
        user.RefreshToken = newRefreshToken;
        user.RefreshTokenExpiryAt = DateTime.UtcNow.AddDays(7);

        await _db.SaveChangesAsync();

        return Result<AuthTokenResponse>.Success(new AuthTokenResponse
        {
            AccessToken = accessToken,
            AccessTokenExpiresAt = DateTime.UtcNow.AddMinutes(expireMinutes),
            RefreshToken = newRefreshToken,
            UserName = user.UserName,
            RoleCode = user.Role?.Code ?? "User"
        });
    }

    public async Task<Result<bool>> LogoutAsync(LogoutRequest request)
    {
        var user = await _db.AdminUsers.FirstOrDefaultAsync(u => u.RefreshToken == request.RefreshToken);
        if (user != null)
        {
            user.RefreshToken = null;
            user.RefreshTokenExpiryAt = null;
            user.IsOnline = false;
            await _db.SaveChangesAsync();
        }

        return Result<bool>.Success(true, "Logged out successfully.");
    }
}
