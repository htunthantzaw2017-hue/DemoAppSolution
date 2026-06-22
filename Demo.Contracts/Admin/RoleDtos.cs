namespace Demo.Contracts.Admin;

public record RoleDto(long Id, string Code, string Name, bool IsSystem);

public record CreateRoleRequest(string Code, string Name);

public record UpdateRoleRequest(string Code, string Name);
