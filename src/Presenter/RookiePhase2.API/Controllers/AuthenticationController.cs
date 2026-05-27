using Microsoft.AspNetCore.Authorization;
using RookiePhase2.Contracts.Requests.Authentication;
using RookiePhase2.Repositories.Interface;

namespace RookiePhase2.API.Controllers;

[ApiController]
[Tags("Authentication")]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/auth")]
public class AuthenticationController(
    IAuthenticationService authenticationService,
    ICurrentUserService currentUserService
) : ControllerBase
{
    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] SignInRequest request)
    {
        return Ok(await authenticationService.LoginAsync(request));
    }

    [HttpPost("refresh-token")]
    public async Task<IActionResult> RefreshToken([FromBody] string refreshToken)
    {
        var result = await authenticationService.RefreshToken(refreshToken);
        if (result.ErrorCode == Services.Common.Constants.ErrorCodes.UNAUTHORIZED)
            return Unauthorized();
        else return Ok(result);
    }

    [Authorize]
    [HttpPost("change-password-first-time")]
    public async Task<IActionResult> ChangePasswordFirstTime([FromBody] ChangePasswordFirstTime changePassword)
    {
        var result =
            await authenticationService.ChangePasswordFirstTimeAsync(currentUserService.UserId, changePassword);
        if (!result.IsSuccess)
        {
            switch (result.ErrorCode)
            {
                case Services.Common.Constants.ErrorCodes.BAD_REQUEST:
                    return BadRequest(result);
                case Services.Common.Constants.ErrorCodes.UNAUTHORIZED:
                    return Unauthorized(result);
            }
        }
        return Ok(result);
    }

    [Authorize]
    [HttpPost("change-password")]
    public async Task<IActionResult> ChangePassword([FromBody] ChangePassword changePassword)
    {
        var result = await authenticationService.ChangePasswordAsync(currentUserService.UserId, changePassword);
        if (!result.IsSuccess)
        {
            switch (result.ErrorCode)
            {
                case Services.Common.Constants.ErrorCodes.UNAUTHORIZED:
                    return Unauthorized(result);
                case Services.Common.Constants.ErrorCodes.BAD_REQUEST:
                    return BadRequest(result);
            }
        }
        return Ok(result);
    }
}

