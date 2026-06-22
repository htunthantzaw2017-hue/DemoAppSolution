using Demo.Contracts;
using Demo.Contracts.Features.AdminUserFeature;

namespace Demo.Domain.Features.AdminUserFeature;

public interface IAdminUserService
{
    Task<Result<List<AdminUserDto>>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<Result<List<AdminUserDto>>> GetOnlineUsersAsync(CancellationToken cancellationToken = default);
    Task<Result<AdminUserDto>> GetByIdAsync(long id, CancellationToken cancellationToken = default);
    Task<Result<AdminUserDto>> CreateAsync(CreateAdminUserRequest request, CancellationToken cancellationToken = default);
    Task<Result<AdminUserDto>> UpdateAsync(long id, UpdateAdminUserRequest request, CancellationToken cancellationToken = default);
    Task<Result<bool>> DeleteAsync(long id, CancellationToken cancellationToken = default);
}
