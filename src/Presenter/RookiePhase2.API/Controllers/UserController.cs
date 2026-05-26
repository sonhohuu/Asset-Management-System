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
}
