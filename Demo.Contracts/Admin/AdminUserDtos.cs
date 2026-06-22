namespace Demo.Contracts.Features.AdminUserFeature;

public record AdminUserDto(
    long Id,
    string UserName,
    string Email,
    long RoleId,
    string RoleName,
    bool IsActive,
    bool IsOnline,
    DateTime? LastLoginAt,
    DateTime? LastActivityAt
);

public record CreateAdminUserRequest(
    string UserName,
    string Email,
    string Password,
    long RoleId
);

public record UpdateAdminUserRequest(
    string UserName,
    string Email,
    long RoleId,
    bool IsActive
);
