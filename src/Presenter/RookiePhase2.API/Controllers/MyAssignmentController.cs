using Microsoft.AspNetCore.Authorization;
using RookiePhase2.Contracts.Requests.Assignments;
using RookiePhase2.Repositories.Interface;

namespace RookiePhase2.API.Controllers;

[ApiController]
[Tags("My Assignments")]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/my-assignment")]
[Authorize]
public class MyAssignmentController(
    IAssignmentService assignmentService,
    ICurrentUserService currentUserService) : BaseController
{
    [HttpGet(Name = "GetMyAssignments")]
    public async Task<IActionResult> GetMyAssignments([FromQuery] GetMyAssignmentListRequest request)
    {
        var result = await assignmentService.GetMyAssignmentsAsync(request);
        return Ok(ApiResponse<object>.Ok(result));
    }

    [HttpGet("{id}", Name = "GetMyAssignmentById")]
    public async Task<IActionResult> GetMyAssignmentById([FromRoute] Guid id)
    {
        if (!currentUserService.UserId.HasValue) return Unauthorized();
        var result = await assignmentService.GetMyAssignmentByIdAsync(id, currentUserService.UserId.Value);
        return HandleResult(result);
    }

    [HttpPost("{id}/respond", Name = "RespondAssignment")]
    public async Task<IActionResult> RespondAssignment(
        [FromRoute] Guid id,
        [FromBody] RespondAssignmentRequest request)
    {
        if (!currentUserService.UserId.HasValue) return Unauthorized();
        var result = await assignmentService.RespondAssignmentAsync(id, currentUserService.UserId.Value, request);
        return result.IsSuccess
            ? Ok(ApiResponse<object>.Ok("Assignment response recorded."))
            : HandleResult(result);
    }
}
