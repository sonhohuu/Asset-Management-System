using Microsoft.AspNetCore.Authorization;
using RookiePhase2.Contracts.Requests.Assets;
using RookiePhase2.Contracts.Requests.Assignments;
using RookiePhase2.Services.Common.Constants;

namespace RookiePhase2.API.Controllers;

[ApiController]
[Tags("Assets")]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]
[Authorize(Policy = AppPolicy.AdminOnly)]
public class AssetController(IAssetService assetService, IAssignmentService assignmentService) : BaseController
{
    [HttpGet]
    public async Task<IActionResult> GetAssets([FromQuery] GetAssetListRequest request)
    {
        var result = await assetService.GetAssetsAsync(request);
        return Ok(ApiResponse<object>.Ok(result));
    }

    [HttpGet("{id}", Name = "GetAssetById")]
    public async Task<IActionResult> GetAssetById([FromRoute] Guid id)
    {
        var result = await assetService.GetAssetByIdAsync(id);
        return HandleResult(result);
    }

    [HttpPost(Name = "CreateAsset")]
    public async Task<IActionResult> CreateAsset(
        [FromBody] CreateAssetRequest request,
        CancellationToken cancellationToken)
    {
        var result = await assetService.CreateAssetAsync(request);
        return HandleResult(result);
    }

    [HttpPut("{id}", Name = "UpdateAsset")]
    public async Task<IActionResult> UpdateAsset(
    [FromRoute] Guid id,
    [FromBody] UpdateAssetRequest request)
    {
        request.Id = id;
        var result = await assetService.UpdateAssetAsync(request);

        return HandleResult(result);
    }

    [HttpDelete("{id}", Name = "DeleteAsset")]
    public async Task<IActionResult> DeleteAssetAsync([FromRoute] Guid id, CancellationToken cancellationToken)
    {
        var result = await assetService.DeleteAsset(id);
        return result.IsSuccess
            ? Ok(ApiResponse<object>.Ok("Asset Deleted."))
            : BadRequest(ApiResponse<object>.Fail(result.Error, result.ErrorCode));
    }

    [HttpGet("history")]
    public async Task<IActionResult> GetAssignmentsByAssetId([FromQuery] GetAssignmentsByAssetIdRequest request)
    {
        var result = await assignmentService.GetAssetHistoryAssignmentsAsync(request);
        return HandleResult(result);
    }
}
