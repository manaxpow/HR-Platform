using System;
using System.Threading.Tasks;

public interface IRecruitmentRequirementRepository
{
    Task<PagedResult<RecruitmentRequirement>> GetPagedAsync(RequirementFilter filter);

    Task<RecruitmentRequirement?> GetByIdAsync(Guid id);

    Task<RecruitmentRequirement> CreateAsync(RecruitmentRequirement requirement);

    Task UpdateAsync(RecruitmentRequirement requirement);

    Task DeleteAsync(Guid id);
}
