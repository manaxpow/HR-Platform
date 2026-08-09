using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("[controller]")]
public class RolesController : ControllerBase
{
    private readonly IRoleService _roleService;

    public RolesController(IRoleService roleService)
    {
        _roleService = roleService;
    }

    [HttpGet]
    [Authorize(Roles = "Admin,HR")]
    public async Task<IActionResult> GetRoles([FromQuery] bool? status)
    {
        var roles = await _roleService.GetAllRolesAsync(status);
        return Ok(roles);
    }

    [HttpGet("{roleId}")]
    [Authorize(Roles = "Admin,HR")]
    public async Task<IActionResult> GetRole(Guid roleId)
    {
        var role = await _roleService.GetRoleByIdAsync(roleId);
        return Ok(role);
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> CreateRole([FromBody] CreateRoleRequest request)
    {
        var role = await _roleService.CreateRoleAsync(request);
        return CreatedAtAction(nameof(GetRole), new { roleId = role.Id }, role);
    }

    [HttpPatch("{roleId}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> UpdateRole(Guid roleId, [FromBody] UpdateRoleRequest request)
    {
        var role = await _roleService.UpdateRoleAsync(roleId, request);
        return Ok(role);
    }
}
