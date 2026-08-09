using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

public class PositionService : IPositionService
{
    private readonly IPositionRepository _positionRepository;
    private readonly IDepartmentRepository _departmentRepository;

    public PositionService(IPositionRepository positionRepository, IDepartmentRepository departmentRepository)
    {
        _positionRepository = positionRepository;
        _departmentRepository = departmentRepository;
    }

    public async Task<PagedResult<PositionResponse>> GetPositionsAsync(Guid? departmentId, string? search, bool? status, int page, int pageSize)
    {
        var result = await _positionRepository.GetPagedAsync(departmentId, search, status, page, pageSize);

        return new PagedResult<PositionResponse>
        {
            Items = result.Items.Select(MapToResponse),
            TotalCount = result.TotalCount,
            Page = result.Page,
            PageSize = result.PageSize,
        };
    }

    public async Task<PositionResponse> CreatePositionAsync(CreatePositionRequest request)
    {
        var exists = await _positionRepository.ExistsByCodeAsync(request.Code);
        if (exists)
        {
            throw new ArgumentException($"Position with code '{request.Code}' already exists.");
        }

        var departmentExists = await _departmentRepository.ExistsAsync(request.DepartmentId);
        if (!departmentExists)
        {
            throw new ArgumentException($"Department with ID {request.DepartmentId} does not exist.");
        }

        var position = new Position
        {
            Id = Guid.NewGuid(),
            DepartmentId = request.DepartmentId,
            Title = request.Title,
            Code = request.Code,
            Description = request.Description,
            IsActive = true,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow,
        };

        var created = await _positionRepository.CreateAsync(position);
        return MapToResponse(created);
    }

    public async Task<PositionResponse> UpdatePositionAsync(Guid id, UpdatePositionRequest request)
    {
        var position = await _positionRepository.GetByIdAsync(id);
        if (position == null)
        {
            throw new KeyNotFoundException($"Position with ID {id} not found.");
        }

        var departmentExists = await _departmentRepository.ExistsAsync(request.DepartmentId);
        if (!departmentExists)
        {
            throw new ArgumentException($"Department with ID {request.DepartmentId} does not exist.");
        }

        position.DepartmentId = request.DepartmentId;
        position.Title = request.Title;
        position.Code = request.Code;
        position.Description = request.Description;
        position.IsActive = request.IsActive;
        position.UpdatedAt = DateTime.UtcNow;

        await _positionRepository.UpdateAsync(position);
        return MapToResponse(position);
    }

    private static PositionResponse MapToResponse(Position position)
    {
        return new PositionResponse
        {
            Id = position.Id,
            DepartmentId = position.DepartmentId,
            Title = position.Title,
            Code = position.Code,
            Description = position.Description,
            IsActive = position.IsActive,
            CreatedAt = position.CreatedAt,
            UpdatedAt = position.UpdatedAt,
        };
    }
}
