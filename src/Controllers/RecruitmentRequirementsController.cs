using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("recruitment/requirements")]
public class RecruitmentRequirementsController : ControllerBase
{
    private readonly IRecruitmentRequirementService _requirementService;

    public RecruitmentRequirementsController(IRecruitmentRequirementService requirementService)
    {
        _requirementService = requirementService;
    }

    [HttpGet]
    [Authorize(Roles = "HR")]
    public async Task<IActionResult> GetRequirements([FromQuery] RequirementFilter filter)
    {
        var result = await _requirementService.GetRequirementsAsync(filter);
        return Ok(result);
    }

    [HttpGet("{requirementId}")]
    [Authorize(Roles = "HR")]
    public async Task<IActionResult> GetRequirement(Guid requirementId)
    {
        var requirement = await _requirementService.GetRequirementByIdAsync(requirementId);
        return Ok(requirement);
    }

    [HttpPost]
    [Authorize(Roles = "HR")]
    public async Task<IActionResult> CreateRequirement([FromBody] CreateRequirementRequest request)
    {
        var requirement = await _requirementService.CreateRequirementAsync(request);
        return CreatedAtAction(nameof(GetRequirement), new { requirementId = requirement.Id }, requirement);
    }

    [HttpPatch("{requirementId}")]
    [Authorize(Roles = "HR")]
    public async Task<IActionResult> UpdateRequirement(Guid requirementId, [FromBody] UpdateRequirementRequest request)
    {
        var requirement = await _requirementService.UpdateRequirementAsync(requirementId, request);
        return Ok(requirement);
    }

    [HttpPost("{requirementId}/approve")]
    [Authorize(Roles = "HR")]
    public async Task<IActionResult> ApproveRequirement(Guid requirementId, [FromBody] ApproveRequirementRequest request)
    {
        var requirement = await _requirementService.ApproveRequirementAsync(requirementId, request);
        return Ok(requirement);
    }

    [HttpPost("{requirementId}/reject")]
    [Authorize(Roles = "HR")]
    public async Task<IActionResult> RejectRequirement(Guid requirementId, [FromBody] RejectRequirementRequest request)
    {
        var requirement = await _requirementService.RejectRequirementAsync(requirementId, request);
        return Ok(requirement);
    }

    [HttpPost("{requirementId}/close")]
    [Authorize(Roles = "HR")]
    public async Task<IActionResult> CloseRequirement(Guid requirementId, [FromBody] CloseRequirementRequest request)
    {
        var requirement = await _requirementService.CloseRequirementAsync(requirementId, request);
        return Ok(requirement);
    }

    [HttpDelete("{requirementId}")]
    [Authorize(Roles = "HR")]
    public async Task<IActionResult> DeleteRequirement(Guid requirementId)
    {
        await _requirementService.DeleteRequirementAsync(requirementId);
        return NoContent();
    }
}
