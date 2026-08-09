using System;
using System.Threading.Tasks;

public interface IJobRepository
{
    Task<PagedResult<Job>> GetPagedAsync(JobFilter filter);
    Task<Job?> GetByIdAsync(Guid id);
    Task<Job> CreateAsync(Job job);
    Task UpdateAsync(Job job);
    Task DeleteAsync(Guid id);
}
