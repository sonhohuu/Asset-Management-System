using Microsoft.AspNetCore.Authorization;
using RookiePhase2.Contracts.Requests;
using RookiePhase2.Contracts.Requests.Users;
using RookiePhase2.Domain.Entities;

namespace RookiePhase2.API.Controllers;

[ApiController]
[Tags("User")]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]
public class UserController(IUserService userService) : ControllerBase
{
    [HttpDelete("{id}", Name = "DisableUser")]
    public async Task<IActionResult> DisableUser(
        [FromRoute] Guid id,
        CancellationToken cancellationToken)
    {
        var result = await userService.DisableUser(id);
        return result.IsSuccess
            ? Ok(ApiResponse<object>.Ok(null))
            : throw new Exception(result.Error);

    }

    [HttpPost(Name = "CreateUser")]
    //[Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> CreateUser(
        [FromBody] CreateUserRequest request,
        CancellationToken cancellationToken)
    {
        var result = await userService.CreateUser(request);
        return result.IsSuccess
            ? Ok(ApiResponse<User>.Ok(result.Data))
            : BadRequest(ApiResponse<User>.Fail(result.Error, result.ErrorCode));
    }

    [HttpPut("{id}", Name = "UpdateUser")]
    //[Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> UpdateUser(
    [FromRoute] Guid id,
    [FromBody] UpdateUserRequest request)
    {
        var result = await userService.UpdateUserAsync(id, request);

        return result.IsSuccess
            ? Ok(ApiResponse<User>.Ok(result.Data))
            : BadRequest(ApiResponse<User>.Fail(result.Error, result.ErrorCode));
    }
}
