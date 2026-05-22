using Asp.Versioning;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[ApiVersion("2.0")]
[Tags("Authentication")]
[Route("api/v{version:apiVersion}/auth")]
public class AuthenticationV2Controller() : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Get()
    {
        return Ok("Hello World");
    }
}