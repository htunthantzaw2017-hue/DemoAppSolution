using Demo.Contracts;
using Demo.Contracts.Admin;

namespace Demo.Domain.Features.RoleFeature;

public interface IRoleService
{
    Task<Result<List<RoleDto>>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<Result<RoleDto>> GetByIdAsync(long id, CancellationToken cancellationToken = default);
    Task<Result<RoleDto>> CreateAsync(CreateRoleRequest request, CancellationToken cancellationToken = default);
    Task<Result<RoleDto>> UpdateAsync(long id, UpdateRoleRequest request, CancellationToken cancellationToken = default);
    Task<Result<bool>> DeleteAsync(long id, CancellationToken cancellationToken = default);
}
