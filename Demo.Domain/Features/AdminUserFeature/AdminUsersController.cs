using Demo.Contracts;
using Demo.Contracts.Features.AdminUserFeature;
using Demo.Domain.Common;
using Microsoft.AspNetCore.Mvc;

namespace Demo.Domain.Features.AdminUserFeature;

[ApiController]
[Route("api/[controller]")]
public class AdminUsersController : ControllerBase
{
    private readonly IAdminUserService _adminUserService;

    public AdminUsersController(IAdminUserService adminUserService)
    {
        _adminUserService = adminUserService;
    }

    [HttpGet]
    public async Task<ActionResult<Result<List<AdminUserDto>>>> GetAll(CancellationToken cancellationToken)
    {
        var result = await _adminUserService.GetAllAsync(cancellationToken);
        return result.ToActionResult();
    }

    [HttpGet("{id:long}")]
    public async Task<ActionResult<Result<AdminUserDto>>> GetById(long id, CancellationToken cancellationToken)
    {
        var result = await _adminUserService.GetByIdAsync(id, cancellationToken);
        return result.ToActionResult();
    }

    [HttpPost]
    public async Task<ActionResult<Result<AdminUserDto>>> Create(CreateAdminUserRequest request, CancellationToken cancellationToken)
    {
        var result = await _adminUserService.CreateAsync(request, cancellationToken);
        return result.ToCreatedResult(this, nameof(GetById), new { id = result.Data?.Id });
    }

    [HttpPut("{id:long}")]
    public async Task<ActionResult<Result<AdminUserDto>>> Update(long id, UpdateAdminUserRequest request, CancellationToken cancellationToken)
    {
        var result = await _adminUserService.UpdateAsync(id, request, cancellationToken);
        return result.ToActionResult();
    }

    [HttpDelete("{id:long}")]
    public async Task<ActionResult<Result<bool>>> Delete(long id, CancellationToken cancellationToken)
    {
        var result = await _adminUserService.DeleteAsync(id, cancellationToken);
        return result.ToActionResult();
    }
}
