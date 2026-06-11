using Microsoft.AspNetCore.Authorization;
using RookiePhase2.Services.Common.Constants;
using RookiePhase2.Contracts.Requests.Users;

namespace RookiePhase2.API.Controllers;

[ApiController]
[Tags("Users")]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]
[Authorize(Policy = AppPolicy.AdminOnly)]
public class UserController(IUserService userService) : BaseController
{
    [HttpGet]
    public async Task<IActionResult> GetUsers([FromQuery] GetUserListRequest request)
    {
        var result = await userService.GetUsersAsync(request);
        return Ok(ApiResponse<object>.Ok(result));
    }

    [HttpGet("page-of/{id}", Name = "GetUserPage")]
    public async Task<IActionResult> GetUserPage(
        [FromRoute] Guid id,
        [FromQuery] GetUserPageLookupRequest request)
    {
        var result = await userService.GetUserPageAsync(id, request);
        return HandleResult(result);
    }
    
    [HttpDelete("{id}", Name = "DisableUser")]
    public async Task<IActionResult> DisableUser(
        [FromRoute] Guid id,
        CancellationToken cancellationToken)
    {
        var result = await userService.DisableUser(id);
        return HandleResult(result);

    }

    [HttpGet("{id}", Name = "GetUserById")]
    public async Task<IActionResult> GetUserById(
        [FromRoute] Guid id,
        CancellationToken cancellationToken)
    {
        var result = await userService.GetUserDetailAsync(id);
        return HandleResult(result);
    }

    [HttpPost(Name = "CreateUser")]
    public async Task<IActionResult> CreateUser(
        [FromBody] CreateUserRequest request,
        CancellationToken cancellationToken)
    {
        var result = await userService.CreateUser(request);
        return HandleResult(result);
    }

    [HttpPut("{id}", Name = "UpdateUser")]
    public async Task<IActionResult> UpdateUser(
    [FromRoute] Guid id,
    [FromBody] UpdateUserRequest request)
    {
        var result = await userService.UpdateUserAsync(id, request);

        return HandleResult(result);
    }

}
