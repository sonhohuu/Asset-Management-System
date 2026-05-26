using Asp.Versioning;
using Microsoft.AspNetCore.Mvc;
using RookiePhase2.Contracts.Requests;
using RookiePhase2.Services.Abstraction.Services;
using RookiePhase2.Services.Common.Models;

namespace RookiePhase2.API.Controllers;

[ApiController]
[Tags("Authentication")]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/auth")]
public class AuthenticationController(
    IAuthenticationService authenticationService
) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Get()
    {
        return Ok("Hello World");
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] SignInRequest request)
    {
        return Ok(await authenticationService.LoginAsync(request));
    }
}

