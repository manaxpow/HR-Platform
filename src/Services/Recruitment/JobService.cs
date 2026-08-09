using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

public class JobService : IJobService
{
    private readonly IJobRepository _jobRepository;
    private readonly IRecruitmentRequirementRepository _requirementRepository;
    private readonly IDepartmentRepository _departmentRepository;
    private readonly IPositionRepository _positionRepository;
    private readonly IEmployeeRepository _employeeRepository;

    public JobService(
        IJobRepository jobRepository,
        IRecruitmentRequirementRepository requirementRepository,
        IDepartmentRepository departmentRepository,
        IPositionRepository positionRepository,
        IEmployeeRepository employeeRepository)
    {
        _jobRepository = jobRepository;
        _requirementRepository = requirementRepository;
        _departmentRepository = departmentRepository;
        _positionRepository = positionRepository;
        _employeeRepository = employeeRepository;
    }

    public async Task<PagedResult<JobResponse>> GetJobsAsync(JobFilter filter)
    {
        var result = await _jobRepository.GetPagedAsync(filter);
        return new PagedResult<JobResponse>
        {
            Items = result.Items.Select(MapToResponse),
            TotalCount = result.TotalCount,
            Page = result.Page,
            PageSize = result.PageSize,
        };
    }

    public async Task<JobResponse> GetJobByIdAsync(Guid id)
    {
        var job = await _jobRepository.GetByIdAsync(id);
        if (job == null)
        {
            throw new KeyNotFoundException($"Job with ID {id} not found.");
        }
        return MapToResponse(job);
    }

    public async Task<JobResponse> CreateJobAsync(CreateJobRequest request)
    {
        var (requirement, department, position, hiringManager) = await LoadAndValidateReferencesAsync(
            request.RequirementId, request.DepartmentId, request.PositionId, request.HiringManagerId);

        var job = new Job
        {
            Id = Guid.NewGuid(),
            RequirementId = request.RequirementId,
            Requirement = requirement,
            DepartmentId = request.DepartmentId,
            Department = department,
            PositionId = request.PositionId,
            Position = position,
            HiringManagerId = request.HiringManagerId,
            HiringManager = hiringManager,
            Title = request.Title,
            Description = request.Description,
            Location = request.Location,
            EmploymentType = request.EmploymentType,
            Status = "Draft",
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow,
        };

        var created = await _jobRepository.CreateAsync(job);
        return MapToResponse(created);
    }

    public async Task<JobResponse> UpdateJobAsync(Guid id, UpdateJobRequest request)
    {
        var job = await _jobRepository.GetByIdAsync(id);
        if (job == null)
        {
            throw new KeyNotFoundException($"Job with ID {id} not found.");
        }

        var (requirement, department, position, hiringManager) = await LoadAndValidateReferencesAsync(
            request.RequirementId, request.DepartmentId, request.PositionId, request.HiringManagerId);

        job.RequirementId = request.RequirementId;
        job.Requirement = requirement;
        job.DepartmentId = request.DepartmentId;
        job.Department = department;
        job.PositionId = request.PositionId;
        job.Position = position;
        job.HiringManagerId = request.HiringManagerId;
        job.HiringManager = hiringManager;
        job.Title = request.Title;
        job.Description = request.Description;
        job.Location = request.Location;
        job.EmploymentType = request.EmploymentType;
        job.UpdatedAt = DateTime.UtcNow;

        await _jobRepository.UpdateAsync(job);
        return MapToResponse(job);
    }

    public async Task<JobResponse> PublishJobAsync(Guid id, PublishJobRequest request)
    {
        var job = await _jobRepository.GetByIdAsync(id);
        if (job == null)
        {
            throw new KeyNotFoundException($"Job with ID {id} not found.");
        }

        job.Publish(request.Notes);
        await _jobRepository.UpdateAsync(job);
        return MapToResponse(job);
    }

    public async Task<JobResponse> CloseJobAsync(Guid id, CloseJobRequest request)
    {
        var job = await _jobRepository.GetByIdAsync(id);
        if (job == null)
        {
            throw new KeyNotFoundException($"Job with ID {id} not found.");
        }

        job.Close(request.Notes);
        await _jobRepository.UpdateAsync(job);
        return MapToResponse(job);
    }

    public async Task<JobResponse> ArchiveJobAsync(Guid id)
    {
        var job = await _jobRepository.GetByIdAsync(id);
        if (job == null)
        {
            throw new KeyNotFoundException($"Job with ID {id} not found.");
        }

        job.Archive();
        await _jobRepository.UpdateAsync(job);
        return MapToResponse(job);
    }

    public async Task DeleteJobAsync(Guid id)
    {
        var job = await _jobRepository.GetByIdAsync(id);
        if (job == null)
        {
            throw new KeyNotFoundException($"Job with ID {id} not found.");
        }

        await _jobRepository.DeleteAsync(id);
    }

    private async Task<(RecruitmentRequirement, Department, Position, Employee)> LoadAndValidateReferencesAsync(
        Guid requirementId, Guid departmentId, Guid positionId, Guid hiringManagerId)
    {
        var requirement = await _requirementRepository.GetByIdAsync(requirementId);
        if (requirement == null)
        {
            throw new ArgumentException($"Requirement with ID {requirementId} does not exist.");
        }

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

        return (requirement, department, position, hiringManager);
    }

    private static JobResponse MapToResponse(Job job)
    {
        return new JobResponse
        {
            Id = job.Id,
            RequirementId = job.RequirementId,
            RequirementTitle = job.Requirement?.Title ?? string.Empty,
            DepartmentId = job.DepartmentId,
            DepartmentName = job.Department?.Name ?? string.Empty,
            PositionId = job.PositionId,
            PositionName = job.Position?.Title ?? string.Empty,
            HiringManagerId = job.HiringManagerId,
            HiringManagerName = job.HiringManager != null ? $"{job.HiringManager.FirstName} {job.HiringManager.LastName}".Trim() : string.Empty,
            Title = job.Title,
            Description = job.Description,
            Location = job.Location,
            EmploymentType = job.EmploymentType,
            Status = job.Status,
            PublishedAt = job.PublishedAt,
            ClosedAt = job.ClosedAt,
            CreatedAt = job.CreatedAt,
            UpdatedAt = job.UpdatedAt,
            PublishNotes = job.PublishNotes,
            ClosureNotes = job.ClosureNotes
        };
    }
}
