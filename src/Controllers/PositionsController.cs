using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("[controller]")]
public class PositionsController : ControllerBase
{
    private readonly IPositionService _positionService;

    public PositionsController(IPositionService positionService)
    {
        _positionService = positionService;
    }

    [HttpGet]
    [Authorize(Roles = "Admin,HR,Employee")]
    public async Task<IActionResult> GetPositions(
        [FromQuery] Guid? departmentId,
        [FromQuery] string? search,
        [FromQuery] bool? status,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10)
    {
        var result = await _positionService.GetPositionsAsync(departmentId, search, status, page, pageSize);
        return Ok(result);
    }

    [HttpPost]
    [Authorize(Roles = "Admin,HR")]
    public async Task<IActionResult> CreatePosition([FromBody] CreatePositionRequest request)
    {
        var position = await _positionService.CreatePositionAsync(request);

        // Note: There's no GetPosition endpoint as per README, returning Created directly with the object.
        return Created(string.Empty, position);
    }

    [HttpPatch("{positionId}")]
    [Authorize(Roles = "Admin,HR")]
    public async Task<IActionResult> UpdatePosition(Guid positionId, [FromBody] UpdatePositionRequest request)
    {
        var position = await _positionService.UpdatePositionAsync(positionId, request);
        return Ok(position);
    }
}
