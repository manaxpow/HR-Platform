using System;
using System.Threading.Tasks;

public interface IDepartmentService
{
    Task<PagedResult<DepartmentResponse>> GetDepartmentsAsync(string? search, bool? status, int page, int pageSize);

    Task<DepartmentResponse> GetDepartmentByIdAsync(Guid id, bool includeEmployees, bool includePositions);

    Task<DepartmentResponse> CreateDepartmentAsync(CreateDepartmentRequest request);

    Task<DepartmentResponse> UpdateDepartmentAsync(Guid id, UpdateDepartmentRequest request);
}
