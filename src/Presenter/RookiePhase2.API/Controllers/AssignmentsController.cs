using Microsoft.AspNetCore.Authorization;
using RookiePhase2.Contracts.Requests.Assignments;
using RookiePhase2.Services.Common.Constants;

namespace RookiePhase2.API.Controllers;

[ApiController]
[Tags("Assignments")]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/assignments")]
[Authorize(Policy = AppPolicy.AdminOnly)]
public class AssignmentsController(IAssignmentService assignmentService) : BaseController
{
    [HttpGet]
    public async Task<IActionResult> GetAssignments(
        [FromQuery] GetAssignmentListRequest request)
    {
        var result = await assignmentService.GetAssignmentsAsync(request);
        return Ok(ApiResponse<object>.Ok(result));
    }

    [HttpPost(Name = "CreateAssignment")]
    public async Task<IActionResult> CreateAssignment(
        [FromBody] CreateAssignmentRequest request,
        CancellationToken cancellationToken)
    {
        var result = await assignmentService.CreateAssignmentAsync(request);
        return HandleResult(result);
    }

    [HttpGet("{id}", Name = "GetAssignmentById")]
    public async Task<IActionResult> GetAssignmentById([FromRoute] Guid id)
    {
        var result = await assignmentService.GetAssignmentByIdAsync(id);
        return HandleResult(result);
    }

    [HttpGet("with-fullname/{id}", Name = "GetAssignmentByIdWithFullName")]
    public async Task<IActionResult> GetAssignmentByIdWithFullNameAsync([FromRoute] Guid id)
    {
        var result = await assignmentService.GetAssignmentByIdWithFullNameAsync(id);
        return HandleResult(result);
    }

    [HttpDelete("{id}", Name = "DeleteAssignment")]
    public async Task<IActionResult> DeleteAssignment(
        [FromRoute] Guid id,
        CancellationToken cancellationToken)
    {
        var result = await assignmentService.DeleteAssignmentAsync(id);
        return result.IsSuccess
            ? Ok(ApiResponse<object>.Ok("Assignment Deleted."))
            : HandleResult(result);
    }

    [HttpPut("{id}", Name = "UpdateAssignment")]
    public async Task<IActionResult> UpdateAssignment(
    [FromRoute] Guid id,
    [FromBody] UpdateAssignmentRequest request)
    {
        request.Id = id;
        var result = await assignmentService.UpdateAssignmentAsync(request);

        return HandleResult(result);
    }
}
