using Demo.Contracts;
using Demo.Contracts.Admin;
using Demo.Database.AppDbContextModels;
using Microsoft.EntityFrameworkCore;

namespace Demo.Domain.Features.RoleFeature;

public class RoleService : IRoleService
{
    private readonly AppDbContext _db;

    public RoleService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<Result<List<RoleDto>>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var roles = await _db.Roles
            .AsNoTracking()
            .Where(r => !r.IsDeleted)
            .OrderBy(r => r.Name)
            .ToListAsync(cancellationToken);

        return Result<List<RoleDto>>.Success(roles.Select(r => ToDto(r)).ToList());
    }

    public async Task<Result<RoleDto>> GetByIdAsync(long id, CancellationToken cancellationToken = default)
    {
        var role = await _db.Roles
            .AsNoTracking()
            .FirstOrDefaultAsync(r => r.Id == id && !r.IsDeleted, cancellationToken);

        return role is null
            ? Result<RoleDto>.NotFoundError($"Role with id {id} was not found.")
            : Result<RoleDto>.Success(ToDto(role));
    }

    public async Task<Result<RoleDto>> CreateAsync(CreateRoleRequest request, CancellationToken cancellationToken = default)
    {
        var codeExists = await _db.Roles.AnyAsync(
            r => r.Code == request.Code && !r.IsDeleted,
            cancellationToken);

        if (codeExists)
        {
            return Result<RoleDto>.DuplicateRecordError($"Role code '{request.Code}' already exists.");
        }

        var role = new Role
        {
            Code = request.Code.Trim(),
            Name = request.Name.Trim(),
            CreatedAt = DateTime.UtcNow
        };

        _db.Roles.Add(role);
        await _db.SaveChangesAsync(cancellationToken);

        return Result<RoleDto>.Success(ToDto(role), "Role created successfully.");
    }

    public async Task<Result<RoleDto>> UpdateAsync(long id, UpdateRoleRequest request, CancellationToken cancellationToken = default)
    {
        var role = await _db.Roles.FirstOrDefaultAsync(r => r.Id == id && !r.IsDeleted, cancellationToken);
        if (role is null)
        {
            return Result<RoleDto>.NotFoundError($"Role with id {id} was not found.");
        }

        var codeExists = await _db.Roles.AnyAsync(
            r => r.Id != id && r.Code == request.Code && !r.IsDeleted,
            cancellationToken);

        if (codeExists)
        {
            return Result<RoleDto>.DuplicateRecordError($"Role code '{request.Code}' already exists.");
        }

        role.Code = request.Code.Trim();
        role.Name = request.Name.Trim();
        role.UpdatedAt = DateTime.UtcNow;

        await _db.SaveChangesAsync(cancellationToken);

        return Result<RoleDto>.Success(ToDto(role), "Role updated successfully.");
    }

    public async Task<Result<bool>> DeleteAsync(long id, CancellationToken cancellationToken = default)
    {
        var role = await _db.Roles.FirstOrDefaultAsync(r => r.Id == id && !r.IsDeleted, cancellationToken);
        if (role is null)
        {
            return Result<bool>.NotFoundError($"Role with id {id} was not found.");
        }

        if (role.IsSystem)
        {
            return Result<bool>.BadRequestError("System roles cannot be deleted.");
        }

        var hasUsers = await _db.AdminUsers.AnyAsync(u => u.RoleId == id && !u.IsDeleted, cancellationToken);
        if (hasUsers)
        {
            return Result<bool>.BadRequestError("Cannot delete a role that is assigned to users.");
        }

        role.IsDeleted = true;
        role.UpdatedAt = DateTime.UtcNow;

        await _db.SaveChangesAsync(cancellationToken);

        return Result<bool>.Success(true, "Role deleted successfully.");
    }

    private static RoleDto ToDto(Role role) =>
        new(role.Id, role.Code, role.Name, role.IsSystem);
}
