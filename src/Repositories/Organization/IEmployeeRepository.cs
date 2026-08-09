using System;
using System.Collections.Generic;
using System.Threading.Tasks;

public interface IEmployeeRepository
{
    Task<PagedResult<Employee>> GetPagedAsync(string? search, Guid? departmentId, Guid? positionId, string? status, int page, int pageSize);

    Task<Employee?> GetByIdAsync(Guid id, bool includeDepartment = false, bool includePosition = false);

    Task<Employee> CreateAsync(Employee employee);

    Task UpdateAsync(Employee employee);

    Task<bool> ExistsByCodeOrEmailAsync(string employeeCode, string workEmail);

    Task<bool> ExistsAsync(Guid id);
}
