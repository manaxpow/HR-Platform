using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("[controller]")]
public class DepartmentsController : ControllerBase
{
    private readonly IDepartmentService _departmentService;

    public DepartmentsController(IDepartmentService departmentService)
    {
        _departmentService = departmentService;
    }

    [HttpGet]
    [Authorize(Roles = "Admin,HR,Employee")]
    public async Task<IActionResult> GetDepartments([FromQuery] string? search, [FromQuery] bool? status, [FromQuery] int page = 1, [FromQuery] int pageSize = 10)
    {
        var result = await _departmentService.GetDepartmentsAsync(search, status, page, pageSize);
        return Ok(result);
    }

    [HttpGet("{departmentId}")]
    [Authorize(Roles = "Admin,HR,Employee")]
    public async Task<IActionResult> GetDepartment(Guid departmentId, [FromQuery] bool includeEmployees = false, [FromQuery] bool includePositions = false)
    {
        var department = await _departmentService.GetDepartmentByIdAsync(departmentId, includeEmployees, includePositions);
        return Ok(department);
    }

    [HttpPost]
    [Authorize(Roles = "Admin,HR")]
    public async Task<IActionResult> CreateDepartment([FromBody] CreateDepartmentRequest request)
    {
        var department = await _departmentService.CreateDepartmentAsync(request);
        return CreatedAtAction(nameof(GetDepartment), new { departmentId = department.Id }, department);
    }

    [HttpPatch("{departmentId}")]
    [Authorize(Roles = "Admin,HR")]
    public async Task<IActionResult> UpdateDepartment(Guid departmentId, [FromBody] UpdateDepartmentRequest request)
    {
        var department = await _departmentService.UpdateDepartmentAsync(departmentId, request);
        return Ok(department);
    }
}
