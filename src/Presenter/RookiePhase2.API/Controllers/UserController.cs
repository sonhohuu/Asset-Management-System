using Microsoft.AspNetCore.Authorization;
using RookiePhase2.Services.Common.Constants;
using RookiePhase2.Contracts.Requests.Users;
using RookiePhase2.Contracts.Responses.Users;
using RookiePhase2.Domain.Entities;

namespace RookiePhase2.API.Controllers;

[ApiController]
[Tags("Users")]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]
[Authorize(Policy = AppPolicy.AdminOnly)]
public class UserController(IUserService userService) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetUsers([FromQuery] GetUserListRequest request)
    {
        var result = await userService.GetUsersAsync(request);
        return Ok(ApiResponse<object>.Ok(result));
    }
    
    [HttpDelete("{id}", Name = "DisableUser")]
    public async Task<IActionResult> DisableUser(
        [FromRoute] Guid id,
        CancellationToken cancellationToken)
    {
        var result = await userService.DisableUser(id);
        return result.IsSuccess
            ? Ok(ApiResponse<object>.Ok(null))
            : BadRequest(ApiResponse<User>.Fail(result.Error, result.ErrorCode));

    }

    [HttpGet("{id}", Name = "GetUserById")]
    public async Task<IActionResult> GetUserById(
        [FromRoute] Guid id,
        CancellationToken cancellationToken)
    {
        var result = await userService.GetUserDetailAsync(id);
        return result.IsSuccess
            ? Ok(ApiResponse<GetUserDetailResponse>.Ok(result.Data))
            : BadRequest(ApiResponse<GetUserDetailResponse>.Fail(result.Error, result.ErrorCode));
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
