using Microsoft.AspNetCore.Authorization;
using RookiePhase2.Contracts.Requests.ReturningRequests;
using RookiePhase2.Services.Common.Constants;

namespace RookiePhase2.API.Controllers;

[ApiController]
[Tags("Returning Requests")]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/returning-requests")]
[Authorize(Policy = AppPolicy.AdminOnly)]
public class ReturningRequestsController(
    IReturningRequestService returningRequestService) : BaseController
{
    [HttpGet]
    public async Task<IActionResult> GetReturningRequests(
        [FromQuery] GetReturningRequestListRequest request)
    {
        var result = await returningRequestService.GetReturningRequestsAsync(request);
        return Ok(ApiResponse<object>.Ok(result));
    }
}
