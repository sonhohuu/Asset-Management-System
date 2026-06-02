using Microsoft.AspNetCore.Authorization;
using RookiePhase2.Contracts.Requests.Assets;
using RookiePhase2.Domain.Entities;
using RookiePhase2.Services.Common.Constants;

namespace RookiePhase2.API.Controllers;

[ApiController]
[Tags("Assets")]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]
[Authorize(Policy = AppPolicy.AdminOnly)]
public class AssetsController(IAssetService assetService) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAssets([FromQuery] GetAssetListRequest request)
    {
        var result = await assetService.GetAssetsAsync(request);
        return Ok(ApiResponse<object>.Ok(result));
    }

    // [HttpPost(Name = "CreateAsset")]
    // public async Task<IActionResult> CreateAsset(
    //     [FromBody] CreateAssetRequest request,
    //     CancellationToken cancellationToken)
    // {
    //     var result = await assetService.CreateAssetAsync(request);
    //     return result.IsSuccess
    //         ? Ok(ApiResponse<Asset>.Ok(result.Data))
    //         : BadRequest(ApiResponse<Asset>.Fail(result.Error, result.ErrorCode));
    // }
}
