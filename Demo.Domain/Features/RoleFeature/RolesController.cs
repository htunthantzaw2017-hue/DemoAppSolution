using Demo.Contracts;
using Demo.Contracts.Admin;
using Demo.Domain.Common;
using Microsoft.AspNetCore.Mvc;

namespace Demo.Domain.Features.RoleFeature;

[ApiController]
[Route("api/[controller]")]
public class RolesController : ControllerBase
{
    private readonly IRoleService _roleService;

    public RolesController(IRoleService roleService)
    {
        _roleService = roleService;
    }

    [HttpGet]
    public async Task<ActionResult<Result<List<RoleDto>>>> GetAll(CancellationToken cancellationToken)
    {
        var result = await _roleService.GetAllAsync(cancellationToken);
        return result.ToActionResult();
    }

    [HttpGet("{id:long}")]
    public async Task<ActionResult<Result<RoleDto>>> GetById(long id, CancellationToken cancellationToken)
    {
        var result = await _roleService.GetByIdAsync(id, cancellationToken);
        return result.ToActionResult();
    }

    [HttpPost]
    public async Task<ActionResult<Result<RoleDto>>> Create(CreateRoleRequest request, CancellationToken cancellationToken)
    {
        var result = await _roleService.CreateAsync(request, cancellationToken);
        return result.ToCreatedResult(this, nameof(GetById), new { id = result.Data?.Id });
    }

    [HttpPut("{id:long}")]
    public async Task<ActionResult<Result<RoleDto>>> Update(long id, UpdateRoleRequest request, CancellationToken cancellationToken)
    {
        var result = await _roleService.UpdateAsync(id, request, cancellationToken);
        return result.ToActionResult();
    }

    [HttpDelete("{id:long}")]
    public async Task<ActionResult<Result<bool>>> Delete(long id, CancellationToken cancellationToken)
    {
        var result = await _roleService.DeleteAsync(id, cancellationToken);
        return result.ToActionResult();
    }
}
