using Microsoft.AspNetCore.Authorization;
using RookiePhase2.Contracts.Requests.Authentication;
using RookiePhase2.Contracts.Responses.Authentication;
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
        TResult<SignInResponse> result = await authenticationService.LoginAsync(request);
        switch (result.IsSuccess)
        {
            case true:
                Response.Cookies.Append(
                    "refreshToken",
                    result.Data.RefreshToken,
                    new CookieOptions
                    {
                        HttpOnly = true,
                        Secure = true,
                        SameSite = SameSiteMode.None,
                        Expires = DateTime.UtcNow.AddDays(7)
                    });
                return Ok(ApiResponse<SignInResponse>.Ok(result.Data));
            case false:
                switch (result.ErrorCode)
                {
                    case Services.Common.Constants.ErrorCodes.BAD_REQUEST:
                        return BadRequest(ApiResponse<SignInResponse>.Fail(result.Error, Services.Common.Constants.ErrorCodes.BAD_REQUEST));
                    case Services.Common.Constants.ErrorCodes.FORBIDDEN:
                        return BadRequest(ApiResponse<SignInResponse>.Fail(result.Error, Services.Common.Constants.ErrorCodes.FORBIDDEN));
                    default:
                        return BadRequest(ApiResponse<SignInResponse>.Fail(result.Error));
                }
        }
    }

    [HttpPost("refresh-token")]
    public async Task<IActionResult> RefreshToken()
    {
        if (!Request.Cookies.TryGetValue("refreshToken", out var refreshToken)) 
        {   
            return Unauthorized("Refresh token is missing.");
        } 
        TResult<SignInResponse> result = await authenticationService.RefreshTokenAsync(refreshToken);
        switch (result.IsSuccess)
        {
            case true:
                Response.Cookies.Append(
                    "refreshToken",
                    result.Data.RefreshToken,
                    new CookieOptions
                    {
                        HttpOnly = true,
                        Secure = true,
                        SameSite = SameSiteMode.None,
                        Expires = DateTime.UtcNow.AddDays(7)
                    });
                return Ok(ApiResponse<SignInResponse>.Ok(result.Data));
            case false:
                switch (result.ErrorCode)
                {
                    case Services.Common.Constants.ErrorCodes.UNAUTHORIZED:
                        Response.Cookies.Delete(
                            "refreshToken",
                            new CookieOptions
                            {
                                HttpOnly = true,
                                Secure = true,
                                SameSite = SameSiteMode.None,
                            });
                        return Unauthorized(ApiResponse<SignInResponse>.Fail(result.Error));
                    default:
                        Response.Cookies.Delete(
                            "refreshToken",
                            new CookieOptions
                            {
                                HttpOnly = true,
                                Secure = true,
                                SameSite = SameSiteMode.None,
                            });
                        return BadRequest(ApiResponse<SignInResponse>.Fail(result.Error));
                }
        }
    }

    [Authorize]
    [HttpPost("change-password-first-time")]
    public async Task<IActionResult> ChangePasswordFirstTime([FromBody] ChangePasswordFirstTime changePassword)
    {
        TResult result =
            await authenticationService.ChangePasswordFirstTimeAsync(currentUserService.UserId, changePassword);
        if (!result.IsSuccess)
        {
            switch (result.ErrorCode)
            {
                case Services.Common.Constants.ErrorCodes.BAD_REQUEST:
                    return BadRequest(ApiResponse<string>.Fail(result.Error));
                case Services.Common.Constants.ErrorCodes.UNAUTHORIZED:
                    return Unauthorized(ApiResponse<string>.Fail(result.Error));
            }
        }
        return NoContent();
    }

    [Authorize]
    [HttpPost("change-password")]
    public async Task<IActionResult> ChangePassword([FromBody] ChangePassword changePassword)
    {
        TResult result = await authenticationService.ChangePasswordAsync(currentUserService.UserId, changePassword);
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

    [HttpPost("logout")]
    public async Task<IActionResult> Logout()
    {
        TResult result = await authenticationService.LogoutAsync(currentUserService.UserId);
        switch (result.IsSuccess)
        {
            case true:
                Response.Cookies.Delete("refreshToken",
                    new CookieOptions
                    {
                        HttpOnly = true,
                        Secure = true,
                        SameSite = SameSiteMode.None,
                    });
                return NoContent();
                case false:
                    Response.Cookies.Delete("refreshToken",
                        new CookieOptions
                        {
                            HttpOnly = true,
                            Secure = true,
                            SameSite = SameSiteMode.None,
                        });
                    switch (result.ErrorCode)
                    {
                        case Services.Common.Constants.ErrorCodes.UNAUTHORIZED: 
                            return Unauthorized(ApiResponse<string>.Fail(result.Error));
                        default: 
                            return NoContent();
                    }
        }
    }
}

