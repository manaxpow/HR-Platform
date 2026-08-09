using System;
using System.Threading.Tasks;

public interface IRecruitmentRequirementService
{
    Task<PagedResult<RequirementResponse>> GetRequirementsAsync(RequirementFilter filter);

    Task<RequirementResponse> GetRequirementByIdAsync(Guid id);

    Task<RequirementResponse> CreateRequirementAsync(CreateRequirementRequest request);

    Task<RequirementResponse> UpdateRequirementAsync(Guid id, UpdateRequirementRequest request);

    Task<RequirementResponse> ApproveRequirementAsync(Guid id, ApproveRequirementRequest request);

    Task<RequirementResponse> RejectRequirementAsync(Guid id, RejectRequirementRequest request);

    Task<RequirementResponse> CloseRequirementAsync(Guid id, CloseRequirementRequest request);

    Task DeleteRequirementAsync(Guid id);
}
