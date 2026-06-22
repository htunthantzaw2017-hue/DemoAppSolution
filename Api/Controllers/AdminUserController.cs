using System.Threading.Tasks;
using Demo.Contracts;
using Demo.Contracts.Features.AdminUserFeature;
using Demo.Domain.Features.AdminUserFeature;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AdminUserController : ControllerBase
{
    private readonly IAdminUserService _adminUserService;

    public AdminUserController(IAdminUserService adminUserService)
    {
        _adminUserService = adminUserService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var result = await _adminUserService.GetAllAsync();
        if (!result.IsSuccess) return BadRequest(result);
        return Ok(result);
    }
}
