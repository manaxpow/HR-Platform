using System;
using System.Collections.Generic;
using System.Threading.Tasks;

public interface IDepartmentRepository
{
    Task<PagedResult<Department>> GetPagedAsync(string? search, bool? status, int page, int pageSize);

    Task<Department?> GetByIdAsync(Guid id, bool includeEmployees = false, bool includePositions = false);

    Task<Department> CreateAsync(Department department);

    Task UpdateAsync(Department department);

    Task<bool> ExistsByCodeAsync(string code);

    Task<bool> ExistsAsync(Guid id);
}
