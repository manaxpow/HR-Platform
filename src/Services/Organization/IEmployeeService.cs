using System;
using System.Threading.Tasks;

public interface IEmployeeService
{
    Task<PagedResult<EmployeeResponse>> GetEmployeesAsync(string? search, Guid? departmentId, Guid? positionId, string? status, int page, int pageSize);

    Task<EmployeeResponse> GetEmployeeByIdAsync(Guid id, bool includeDepartment, bool includePosition);

    Task<EmployeeResponse> CreateEmployeeAsync(CreateEmployeeRequest request);

    Task<EmployeeResponse> UpdateEmployeeAsync(Guid id, UpdateEmployeeRequest request);
}
