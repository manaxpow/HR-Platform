using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("[controller]")]
public class EmployeesController : ControllerBase
{
    private readonly IEmployeeService _employeeService;

    public EmployeesController(IEmployeeService employeeService)
    {
        _employeeService = employeeService;
    }

    [HttpGet]
    [Authorize(Roles = "Admin,HR")]
    public async Task<IActionResult> GetEmployees(
        [FromQuery] string? search,
        [FromQuery] Guid? departmentId,
        [FromQuery] Guid? positionId,
        [FromQuery] string? status,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10)
    {
        var result = await _employeeService.GetEmployeesAsync(search, departmentId, positionId, status, page, pageSize);
        return Ok(result);
    }

    [HttpGet("{employeeId}")]
    [Authorize(Roles = "Admin,HR,Self")]
    public async Task<IActionResult> GetEmployee(Guid employeeId, [FromQuery] bool includeDepartment = false, [FromQuery] bool includePosition = false)
    {
        var employee = await _employeeService.GetEmployeeByIdAsync(employeeId, includeDepartment, includePosition);
        return Ok(employee);
    }

    [HttpPost]
    [Authorize(Roles = "Admin,HR")]
    public async Task<IActionResult> CreateEmployee([FromBody] CreateEmployeeRequest request)
    {
        var employee = await _employeeService.CreateEmployeeAsync(request);
        return CreatedAtAction(nameof(GetEmployee), new { employeeId = employee.Id }, employee);
    }

    [HttpPatch("{employeeId}")]
    [Authorize(Roles = "Admin,HR")]
    public async Task<IActionResult> UpdateEmployee(Guid employeeId, [FromBody] UpdateEmployeeRequest request)
    {
        var employee = await _employeeService.UpdateEmployeeAsync(employeeId, request);
        return Ok(employee);
    }
}
