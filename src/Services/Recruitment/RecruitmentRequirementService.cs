using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

public class RecruitmentRequirementService : IRecruitmentRequirementService
{
    private readonly IRecruitmentRequirementRepository _requirementRepository;
    private readonly IDepartmentRepository _departmentRepository;
    private readonly IPositionRepository _positionRepository;
    private readonly IEmployeeRepository _employeeRepository;

    public RecruitmentRequirementService(
        IRecruitmentRequirementRepository requirementRepository,
        IDepartmentRepository departmentRepository,
        IPositionRepository positionRepository,
        IEmployeeRepository employeeRepository)
    {
        _requirementRepository = requirementRepository;
        _departmentRepository = departmentRepository;
        _positionRepository = positionRepository;
        _employeeRepository = employeeRepository;
    }

    public async Task<PagedResult<RequirementResponse>> GetRequirementsAsync(RequirementFilter filter)
    {
        var result = await _requirementRepository.GetPagedAsync(filter);
        return new PagedResult<RequirementResponse>
        {
            Items = result.Items.Select(MapToResponse),
            TotalCount = result.TotalCount,
            Page = result.Page,
            PageSize = result.PageSize,
        };
    }

    public async Task<RequirementResponse> GetRequirementByIdAsync(Guid id)
    {
        var requirement = await _requirementRepository.GetByIdAsync(id);
        if (requirement == null)
        {
            throw new KeyNotFoundException($"Requirement with ID {id} not found.");
        }

        return MapToResponse(requirement);
    }

    public async Task<RequirementResponse> CreateRequirementAsync(CreateRequirementRequest request)
    {
        var (department, position, hiringManager) = await LoadAndValidateReferencesAsync(request.DepartmentId, request.PositionId, request.HiringManagerId);

        var requirement = new RecruitmentRequirement
        {
            Id = Guid.NewGuid(),
            DepartmentId = request.DepartmentId,
            Department = department,
            PositionId = request.PositionId,
            Position = position,
            HiringManagerId = request.HiringManagerId,
            HiringManager = hiringManager,
            Title = request.Title,
            HiringQuantity = request.HiringQuantity,
            Priority = request.Priority,
            EmploymentType = request.EmploymentType,
            WorkLocation = request.WorkLocation,
            ExpectedStartDate = request.ExpectedStartDate,
            TargetCloseDate = request.TargetCloseDate,
            ReasonForHiring = request.ReasonForHiring,
            Description = request.Description,
            Status = "Pending",
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow,
        };

        var created = await _requirementRepository.CreateAsync(requirement);
        var loaded = await _requirementRepository.GetByIdAsync(created.Id);
        return MapToResponse(loaded!);
    }

    public async Task<RequirementResponse> UpdateRequirementAsync(Guid id, UpdateRequirementRequest request)
    {
        var requirement = await _requirementRepository.GetByIdAsync(id);
        if (requirement == null)
        {
            throw new KeyNotFoundException($"Requirement with ID {id} not found.");
        }

        var (department, position, hiringManager) = await LoadAndValidateReferencesAsync(request.DepartmentId, request.PositionId, request.HiringManagerId);

        requirement.DepartmentId = request.DepartmentId;
        requirement.Department = department;
        requirement.PositionId = request.PositionId;
        requirement.Position = position;
        requirement.HiringManagerId = request.HiringManagerId;
        requirement.HiringManager = hiringManager;
        requirement.Title = request.Title;
        requirement.HiringQuantity = request.HiringQuantity;
        requirement.Priority = request.Priority;
        requirement.EmploymentType = request.EmploymentType;
        requirement.WorkLocation = request.WorkLocation;
        requirement.ExpectedStartDate = request.ExpectedStartDate;
        requirement.TargetCloseDate = request.TargetCloseDate;
        requirement.ReasonForHiring = request.ReasonForHiring;
        requirement.Description = request.Description;
        requirement.UpdatedAt = DateTime.UtcNow;

        await _requirementRepository.UpdateAsync(requirement);
        return MapToResponse(requirement);
    }

    public async Task<RequirementResponse> ApproveRequirementAsync(Guid id, ApproveRequirementRequest request)
    {
        var requirement = await _requirementRepository.GetByIdAsync(id);
        if (requirement == null)
        {
            throw new KeyNotFoundException($"Requirement with ID {id} not found.");
        }

        requirement.Approve(request.Notes);
        await _requirementRepository.UpdateAsync(requirement);
        return MapToResponse(requirement);
    }

    public async Task<RequirementResponse> RejectRequirementAsync(Guid id, RejectRequirementRequest request)
    {
        var requirement = await _requirementRepository.GetByIdAsync(id);
        if (requirement == null)
        {
            throw new KeyNotFoundException($"Requirement with ID {id} not found.");
        }

        requirement.Reject(request.Reason);
        await _requirementRepository.UpdateAsync(requirement);
        return MapToResponse(requirement);
    }

    public async Task<RequirementResponse> CloseRequirementAsync(Guid id, CloseRequirementRequest request)
    {
        var requirement = await _requirementRepository.GetByIdAsync(id);
        if (requirement == null)
        {
            throw new KeyNotFoundException($"Requirement with ID {id} not found.");
        }

        requirement.Close(request.Notes);
        await _requirementRepository.UpdateAsync(requirement);
        return MapToResponse(requirement);
    }

    public async Task DeleteRequirementAsync(Guid id)
    {
        var requirement = await _requirementRepository.GetByIdAsync(id);
        if (requirement == null)
        {
            throw new KeyNotFoundException($"Requirement with ID {id} not found.");
        }

        await _requirementRepository.DeleteAsync(id);
    }

    private async Task<(Department, Position, Employee)> LoadAndValidateReferencesAsync(Guid departmentId, Guid positionId, Guid hiringManagerId)
    {
        var department = await _departmentRepository.GetByIdAsync(departmentId);
        if (department == null)
        {
            throw new ArgumentException($"Department with ID {departmentId} does not exist.");
        }

        var position = await _positionRepository.GetByIdAsync(positionId);
        if (position == null)
        {
            throw new ArgumentException($"Position with ID {positionId} does not exist.");
        }

        var hiringManager = await _employeeRepository.GetByIdAsync(hiringManagerId);
        if (hiringManager == null)
        {
            throw new ArgumentException($"Hiring Manager with ID {hiringManagerId} does not exist.");
        }

        return (department, position, hiringManager);
    }

    private static RequirementResponse MapToResponse(RecruitmentRequirement requirement)
    {
        return new RequirementResponse
        {
            Id = requirement.Id,
            DepartmentId = requirement.DepartmentId,
            DepartmentName = requirement.Department?.Name ?? string.Empty,
            PositionId = requirement.PositionId,
            PositionName = requirement.Position?.Title ?? string.Empty,
            HiringManagerId = requirement.HiringManagerId,
            HiringManagerName = requirement.HiringManager != null ? $"{requirement.HiringManager.FirstName} {requirement.HiringManager.LastName}".Trim() : string.Empty,
            Title = requirement.Title,
            HiringQuantity = requirement.HiringQuantity,
            Priority = requirement.Priority,
            EmploymentType = requirement.EmploymentType,
            WorkLocation = requirement.WorkLocation,
            ExpectedStartDate = requirement.ExpectedStartDate,
            TargetCloseDate = requirement.TargetCloseDate,
            ReasonForHiring = requirement.ReasonForHiring,
            Description = requirement.Description,
            Status = requirement.Status,
            ApprovalNotes = requirement.ApprovalNotes,
            RejectionReason = requirement.RejectionReason,
            ClosureNotes = requirement.ClosureNotes,
            CreatedAt = requirement.CreatedAt,
            UpdatedAt = requirement.UpdatedAt,
        };
    }
}
