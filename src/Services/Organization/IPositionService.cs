using System;
using System.Threading.Tasks;

public interface IPositionService
{
    Task<PagedResult<PositionResponse>> GetPositionsAsync(Guid? departmentId, string? search, bool? status, int page, int pageSize);

    Task<PositionResponse> CreatePositionAsync(CreatePositionRequest request);

    Task<PositionResponse> UpdatePositionAsync(Guid id, UpdatePositionRequest request);
}
