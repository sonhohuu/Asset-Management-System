using RookiePhase2.Contracts.Requests.Authentication;

namespace RookiePhase2.API.Controllers;

[ApiController]
[Tags("Authentication")]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/auth")]
public class AuthenticationController(
    IAuthenticationService authenticationService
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
}

