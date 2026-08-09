using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("jobs")]
[Authorize(Roles = "HR")]
public class JobsController : ControllerBase
{
    private readonly IJobService _jobService;

    public JobsController(IJobService jobService)
    {
        _jobService = jobService;
    }

    [HttpGet]
    public async Task<IActionResult> GetJobs([FromQuery] JobFilter filter)
    {
        var result = await _jobService.GetJobsAsync(filter);
        return Ok(result);
    }

    [HttpGet("{jobId}")]
    public async Task<IActionResult> GetJob(Guid jobId)
    {
        var job = await _jobService.GetJobByIdAsync(jobId);
        return Ok(job);
    }

    [HttpPost]
    public async Task<IActionResult> CreateJob([FromBody] CreateJobRequest request)
    {
        var job = await _jobService.CreateJobAsync(request);
        return CreatedAtAction(nameof(GetJob), new { jobId = job.Id }, job);
    }

    [HttpPatch("{jobId}")]
    public async Task<IActionResult> UpdateJob(Guid jobId, [FromBody] UpdateJobRequest request)
    {
        var job = await _jobService.UpdateJobAsync(jobId, request);
        return Ok(job);
    }

    [HttpDelete("{jobId}")]
    public async Task<IActionResult> DeleteJob(Guid jobId)
    {
        await _jobService.DeleteJobAsync(jobId);
        return NoContent();
    }

    [HttpPost("{jobId}/publish")]
    public async Task<IActionResult> PublishJob(Guid jobId, [FromBody] PublishJobRequest request)
    {
        var job = await _jobService.PublishJobAsync(jobId, request);
        return Ok(job);
    }

    [HttpPost("{jobId}/close")]
    public async Task<IActionResult> CloseJob(Guid jobId, [FromBody] CloseJobRequest request)
    {
        var job = await _jobService.CloseJobAsync(jobId, request);
        return Ok(job);
    }

    [HttpPost("{jobId}/archive")]
    public async Task<IActionResult> ArchiveJob(Guid jobId)
    {
        var job = await _jobService.ArchiveJobAsync(jobId);
        return Ok(job);
    }

    [HttpGet("summary")]
    public IActionResult GetJobSummary([FromQuery] Guid? departmentId)
    {
        // Placeholder for future summary implementation
        return Ok(new { Message = "Not implemented yet" });
    }
}
