using Asp.Versioning;
using Microsoft.AspNetCore.Mvc;

namespace RookiePhase2.API.Controllers;

[ApiController]
[Tags("Authentication")]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/auth")]
public class AuthenticationController() : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Get()
    {
        return Ok("Hello World");
    }
}

