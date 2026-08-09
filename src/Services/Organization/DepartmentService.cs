using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

public class DepartmentService : IDepartmentService
{
    private readonly IDepartmentRepository _departmentRepository;
    private readonly IEmployeeRepository _employeeRepository;

    public DepartmentService(IDepartmentRepository departmentRepository, IEmployeeRepository employeeRepository)
    {
        _departmentRepository = departmentRepository;
        _employeeRepository = employeeRepository;
    }

    public async Task<PagedResult<DepartmentResponse>> GetDepartmentsAsync(string? search, bool? status, int page, int pageSize)
    {
        var result = await _departmentRepository.GetPagedAsync(search, status, page, pageSize);

        return new PagedResult<DepartmentResponse>
        {
            Items = result.Items.Select(MapToResponse),
            TotalCount = result.TotalCount,
            Page = result.Page,
            PageSize = result.PageSize,
        };
    }

    public async Task<DepartmentResponse> GetDepartmentByIdAsync(Guid id, bool includeEmployees, bool includePositions)
    {
        var department = await _departmentRepository.GetByIdAsync(id, includeEmployees, includePositions);
        if (department == null)
        {
            throw new KeyNotFoundException($"Department with ID {id} not found.");
        }

        return MapToResponse(department);
    }

    public async Task<DepartmentResponse> CreateDepartmentAsync(CreateDepartmentRequest request)
    {
        var exists = await _departmentRepository.ExistsByCodeAsync(request.Code);
        if (exists)
        {
            throw new ArgumentException($"Department with code '{request.Code}' already exists.");
        }

        if (request.ManagerId.HasValue)
        {
            var managerExists = await _employeeRepository.ExistsAsync(request.ManagerId.Value);
            if (!managerExists)
            {
                throw new ArgumentException($"Manager with ID {request.ManagerId.Value} does not exist.");
            }
        }

        var department = new Department
        {
            Id = Guid.NewGuid(),
            ManagerId = request.ManagerId,
            Name = request.Name,
            Code = request.Code,
            Description = request.Description,
            IsActive = true,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow,
        };

        var created = await _departmentRepository.CreateAsync(department);
        return MapToResponse(created);
    }

    public async Task<DepartmentResponse> UpdateDepartmentAsync(Guid id, UpdateDepartmentRequest request)
    {
        var department = await _departmentRepository.GetByIdAsync(id);
        if (department == null)
        {
            throw new KeyNotFoundException($"Department with ID {id} not found.");
        }

        if (request.ManagerId.HasValue)
        {
            var managerExists = await _employeeRepository.ExistsAsync(request.ManagerId.Value);
            if (!managerExists)
            {
                throw new ArgumentException($"Manager with ID {request.ManagerId.Value} does not exist.");
            }
        }

        department.ManagerId = request.ManagerId;
        department.Name = request.Name;
        department.Code = request.Code;
        department.Description = request.Description;
        department.IsActive = request.IsActive;
        department.UpdatedAt = DateTime.UtcNow;

        await _departmentRepository.UpdateAsync(department);
        return MapToResponse(department);
    }

    private static DepartmentResponse MapToResponse(Department department)
    {
        return new DepartmentResponse
        {
            Id = department.Id,
            ManagerId = department.ManagerId,
            Name = department.Name,
            Code = department.Code,
            Description = department.Description,
            IsActive = department.IsActive,
            CreatedAt = department.CreatedAt,
            UpdatedAt = department.UpdatedAt,
        };
    }
}
