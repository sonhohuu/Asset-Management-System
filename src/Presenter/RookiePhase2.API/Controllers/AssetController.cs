using Microsoft.AspNetCore.Authorization;
using RookiePhase2.Contracts.Assets.Request;
using RookiePhase2.Services.Common.Constants;

namespace RookiePhase2.API.Controllers;

[ApiController]
[Tags("Assets")]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]
[Authorize(Policy = AppPolicy.AdminOnly)]
public class AssetController(IAssetService assetService) : BaseController
{
    [HttpPut("{id}", Name = "UpdateAsset")]
    public async Task<IActionResult> UpdateAsset(
    [FromRoute] Guid id,
    [FromBody] UpdateAssetRequest request)
    {
        request.Id = id;
        var result = await assetService.UpdateAssetAsync(request);

        return HandleResult(result);
    }

    [HttpGet("{id}", Name = "GetAssetById")]
    public async Task<IActionResult> GetAssetById([FromRoute] Guid id)
    {
        var result = await assetService.GetAssetByIdAsync(id);
        return HandleResult(result);
    }
}
