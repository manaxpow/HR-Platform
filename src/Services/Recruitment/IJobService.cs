using System;
using System.Threading.Tasks;

public interface IJobService
{
    Task<PagedResult<JobResponse>> GetJobsAsync(JobFilter filter);
    Task<JobResponse> GetJobByIdAsync(Guid id);
    Task<JobResponse> CreateJobAsync(CreateJobRequest request);
    Task<JobResponse> UpdateJobAsync(Guid id, UpdateJobRequest request);
    Task<JobResponse> PublishJobAsync(Guid id, PublishJobRequest request);
    Task<JobResponse> CloseJobAsync(Guid id, CloseJobRequest request);
    Task<JobResponse> ArchiveJobAsync(Guid id);
    Task DeleteJobAsync(Guid id);
}
