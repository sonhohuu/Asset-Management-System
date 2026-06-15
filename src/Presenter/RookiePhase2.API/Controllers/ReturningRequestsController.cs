using Microsoft.AspNetCore.Authorization;
using RookiePhase2.Contracts.Requests.ReturningRequests;
using RookiePhase2.Services.Common.Constants;

namespace RookiePhase2.API.Controllers;

[ApiController]
[Tags("Returning Requests")]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/returning-requests")]
[Authorize]
public class ReturningRequestsController(
    IReturningRequestService returningRequestService) : BaseController
{
    [HttpGet]
    [Authorize(Policy = AppPolicy.AdminOnly)]
    public async Task<IActionResult> GetReturningRequests(
        [FromQuery] GetReturningRequestListRequest request)
    {
        var result = await returningRequestService.GetReturningRequestsAsync(request);
        return Ok(ApiResponse<object>.Ok(result));
    }

    [HttpPost("{assignmentId:guid}", Name = "CreateReturningRequest")]
    public async Task<IActionResult> CreateReturningRequest([FromRoute] Guid assignmentId)
    {
        var result = await returningRequestService.CreateReturningRequest(assignmentId);

        if (result.IsSuccess)
        {
            return StatusCode(StatusCodes.Status201Created);
        }

        return HandleResult(result);
    }

    [HttpPost("{returningRequestId:guid}/cancel", Name = "CancelReturningRequest")]
    [Authorize(Policy = AppPolicy.AdminOnly)]
    public async Task<IActionResult> CancelReturningRequest([FromRoute] Guid returningRequestId)
    {
        var result = await returningRequestService.CancelReturningRequest(returningRequestId);

        if (result.IsSuccess)
        {
            return NoContent();
        }

        return HandleResult(result);
    }

    [HttpPut("complete/{id}")]
    [Authorize(Policy = AppPolicy.AdminOnly)]
    public async Task<IActionResult> CompleteRequest(Guid id)
    {
        var result = await returningRequestService.CompleteRequestAsync(id);
        if (!result.IsSuccess)
        {
            switch (result.ErrorCode)
            {
                case ErrorCodes.NOT_FOUND:
                    return NotFound(ApiResponse<string>.Fail(result.Error, result.ErrorCode));
                case ErrorCodes.BAD_REQUEST:
                    return BadRequest(ApiResponse<string>.Fail(result.Error, result.ErrorCode));
            }
        }
        return NoContent();
    }
}
