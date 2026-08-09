using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

public class EmployeeService : IEmployeeService
{
    private readonly IEmployeeRepository _employeeRepository;

    public EmployeeService(IEmployeeRepository employeeRepository)
    {
        _employeeRepository = employeeRepository;
    }

    public async Task<PagedResult<EmployeeResponse>> GetEmployeesAsync(string? search, Guid? departmentId, Guid? positionId, string? status, int page, int pageSize)
    {
        var result = await _employeeRepository.GetPagedAsync(search, departmentId, positionId, status, page, pageSize);

        return new PagedResult<EmployeeResponse>
        {
            Items = result.Items.Select(MapToResponse),
            TotalCount = result.TotalCount,
            Page = result.Page,
            PageSize = result.PageSize,
        };
    }

    public async Task<EmployeeResponse> GetEmployeeByIdAsync(Guid id, bool includeDepartment, bool includePosition)
    {
        var employee = await _employeeRepository.GetByIdAsync(id, includeDepartment, includePosition);
        if (employee == null)
        {
            throw new KeyNotFoundException($"Employee with ID {id} not found.");
        }

        return MapToResponse(employee);
    }

    public async Task<EmployeeResponse> CreateEmployeeAsync(CreateEmployeeRequest request)
    {
        var employee = new Employee
        {
            Id = Guid.NewGuid(),
            DepartmentId = request.DepartmentId,
            PositionId = request.PositionId,
            EmployeeCode = request.EmployeeCode,
            FirstName = request.FirstName,
            LastName = request.LastName,
            WorkEmail = request.WorkEmail,
            Phone = request.Phone,
            HireDate = request.HireDate,
            EmploymentType = request.EmploymentType,
            Status = request.Status,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow,
        };

        var created = await _employeeRepository.CreateAsync(employee);
        return MapToResponse(created);
    }

    public async Task<EmployeeResponse> UpdateEmployeeAsync(Guid id, UpdateEmployeeRequest request)
    {
        var employee = await _employeeRepository.GetByIdAsync(id);
        if (employee == null)
        {
            throw new KeyNotFoundException($"Employee with ID {id} not found.");
        }

        employee.DepartmentId = request.DepartmentId;
        employee.PositionId = request.PositionId;
        employee.EmployeeCode = request.EmployeeCode;
        employee.FirstName = request.FirstName;
        employee.LastName = request.LastName;
        employee.WorkEmail = request.WorkEmail;
        employee.Phone = request.Phone;
        employee.HireDate = request.HireDate;
        employee.EmploymentType = request.EmploymentType;
        employee.Status = request.Status;
        employee.UpdatedAt = DateTime.UtcNow;

        await _employeeRepository.UpdateAsync(employee);
        return MapToResponse(employee);
    }

    private static EmployeeResponse MapToResponse(Employee employee)
    {
        return new EmployeeResponse
        {
            Id = employee.Id,
            DepartmentId = employee.DepartmentId,
            PositionId = employee.PositionId,
            EmployeeCode = employee.EmployeeCode,
            FirstName = employee.FirstName,
            LastName = employee.LastName,
            WorkEmail = employee.WorkEmail,
            Phone = employee.Phone,
            HireDate = employee.HireDate,
            EmploymentType = employee.EmploymentType,
            Status = employee.Status,
            CreatedAt = employee.CreatedAt,
            UpdatedAt = employee.UpdatedAt,
        };
    }
}
