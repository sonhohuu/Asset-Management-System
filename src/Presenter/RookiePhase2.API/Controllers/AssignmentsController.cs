using Microsoft.AspNetCore.Authorization;
using RookiePhase2.Services.Common.Constants;

namespace RookiePhase2.API.Controllers;

[ApiController]
[Tags("Assignments")]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/assignments")]
[Authorize(Policy = AppPolicy.AdminOnly)]
public class AssignmentsController : ControllerBase
{
    
}