using Demo.Contracts;
using Demo.Contracts.Features.AdminUserFeature;
using Demo.Database.AppDbContextModels;
using Demo.Shared.Auth;
using Microsoft.EntityFrameworkCore;

namespace Demo.Domain.Features.AdminUserFeature;

public class AdminUserService : IAdminUserService
{
    private readonly AppDbContext _db;
    private readonly IPasswordHasher _passwordHasher;

    public AdminUserService(AppDbContext db, IPasswordHasher passwordHasher)
    {
        _db = db;
        _passwordHasher = passwordHasher;
    }

    public async Task<Result<List<AdminUserDto>>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var users = await _db.AdminUsers
            .AsNoTracking()
            .Include(u => u.Role)
            .Where(u => !u.IsDeleted)
            .OrderBy(u => u.UserName)
            .ToListAsync(cancellationToken);

        return Result<List<AdminUserDto>>.Success(users.Select(u => ToDto(u)).ToList());
    }

    public async Task<Result<List<AdminUserDto>>> GetOnlineUsersAsync(CancellationToken cancellationToken = default)
    {
        var users = await _db.AdminUsers
            .AsNoTracking()
            .Include(u => u.Role)
            .Where(u => !u.IsDeleted && u.IsOnline)
            .OrderBy(u => u.UserName)
            .ToListAsync(cancellationToken);

        return Result<List<AdminUserDto>>.Success(users.Select(u => ToDto(u)).ToList());
    }

    public async Task<Result<AdminUserDto>> GetByIdAsync(long id, CancellationToken cancellationToken = default)
    {
        var user = await _db.AdminUsers
            .AsNoTracking()
            .Include(u => u.Role)
            .FirstOrDefaultAsync(u => u.Id == id && !u.IsDeleted, cancellationToken);

        return user is null
            ? Result<AdminUserDto>.NotFoundError($"Admin user with id {id} was not found.")
            : Result<AdminUserDto>.Success(ToDto(user));
    }

    public async Task<Result<AdminUserDto>> CreateAsync(CreateAdminUserRequest request, CancellationToken cancellationToken = default)
    {
        var roleCheck = await EnsureRoleExistsAsync(request.RoleId, cancellationToken);
        if (roleCheck is not null)
        {
            return roleCheck;
        }

        var emailCheck = await EnsureEmailIsUniqueAsync(request.Email, null, cancellationToken);
        if (emailCheck is not null)
        {
            return emailCheck;
        }

        var userNameCheck = await EnsureUserNameIsUniqueAsync(request.UserName, null, cancellationToken);
        if (userNameCheck is not null)
        {
            return userNameCheck;
        }

        var user = new AdminUser
        {
            UserName = request.UserName.Trim(),
            Email = request.Email.Trim().ToLowerInvariant(),
            PasswordHash = _passwordHasher.Hash(request.Password),
            RoleId = request.RoleId,
            CreatedAt = DateTime.UtcNow
        };

        _db.AdminUsers.Add(user);
        await _db.SaveChangesAsync(cancellationToken);

        await _db.Entry(user).Reference(u => u.Role).LoadAsync(cancellationToken);

        return Result<AdminUserDto>.Success(ToDto(user), "Admin user created successfully.");
    }

    public async Task<Result<AdminUserDto>> UpdateAsync(long id, UpdateAdminUserRequest request, CancellationToken cancellationToken = default)
    {
        var user = await _db.AdminUsers
            .Include(u => u.Role)
            .FirstOrDefaultAsync(u => u.Id == id && !u.IsDeleted, cancellationToken);

        if (user is null)
        {
            return Result<AdminUserDto>.NotFoundError($"Admin user with id {id} was not found.");
        }

        var roleCheck = await EnsureRoleExistsAsync(request.RoleId, cancellationToken);
        if (roleCheck is not null)
        {
            return roleCheck;
        }

        var emailCheck = await EnsureEmailIsUniqueAsync(request.Email, id, cancellationToken);
        if (emailCheck is not null)
        {
            return emailCheck;
        }

        var userNameCheck = await EnsureUserNameIsUniqueAsync(request.UserName, id, cancellationToken);
        if (userNameCheck is not null)
        {
            return userNameCheck;
        }

        user.UserName = request.UserName.Trim();
        user.Email = request.Email.Trim().ToLowerInvariant();
        user.RoleId = request.RoleId;
        user.IsActive = request.IsActive;
        user.UpdatedAt = DateTime.UtcNow;

        await _db.SaveChangesAsync(cancellationToken);

        return Result<AdminUserDto>.Success(ToDto(user), "Admin user updated successfully.");
    }

    public async Task<Result<bool>> DeleteAsync(long id, CancellationToken cancellationToken = default)
    {
        var user = await _db.AdminUsers.FirstOrDefaultAsync(u => u.Id == id && !u.IsDeleted, cancellationToken);
        if (user is null)
        {
            return Result<bool>.NotFoundError($"Admin user with id {id} was not found.");
        }

        user.IsDeleted = true;
        user.UpdatedAt = DateTime.UtcNow;

        await _db.SaveChangesAsync(cancellationToken);

        return Result<bool>.Success(true, "Admin user deleted successfully.");
    }

    private async Task<Result<AdminUserDto>?> EnsureRoleExistsAsync(long roleId, CancellationToken cancellationToken)
    {
        var roleExists = await _db.Roles.AnyAsync(r => r.Id == roleId && !r.IsDeleted, cancellationToken);
        if (!roleExists)
        {
            return Result<AdminUserDto>.NotFoundError($"Role with id {roleId} was not found.");
        }

        return null;
    }

    private async Task<Result<AdminUserDto>?> EnsureEmailIsUniqueAsync(string email, long? excludeUserId, CancellationToken cancellationToken)
    {
        var normalizedEmail = email.Trim().ToLowerInvariant();
        var emailExists = await _db.AdminUsers.AnyAsync(
            u => u.Email == normalizedEmail && !u.IsDeleted && u.Id != excludeUserId,
            cancellationToken);

        if (emailExists)
        {
            return Result<AdminUserDto>.DuplicateRecordError($"Email '{normalizedEmail}' is already in use.");
        }

        return null;
    }

    private async Task<Result<AdminUserDto>?> EnsureUserNameIsUniqueAsync(string userName, long? excludeUserId, CancellationToken cancellationToken)
    {
        var normalizedUserName = userName.Trim();
        var userNameExists = await _db.AdminUsers.AnyAsync(
            u => u.UserName == normalizedUserName && !u.IsDeleted && u.Id != excludeUserId,
            cancellationToken);

        if (userNameExists)
        {
            return Result<AdminUserDto>.DuplicateRecordError($"Username '{normalizedUserName}' is already in use.");
        }

        return null;
    }

    private static AdminUserDto ToDto(AdminUser user) =>
        new(
            user.Id,
            user.UserName,
            user.Email,
            user.RoleId,
            user.Role?.Name ?? string.Empty,
            user.IsActive,
            user.IsOnline,
            user.LastLoginAt,
            user.LastActivityAt
        );
}
