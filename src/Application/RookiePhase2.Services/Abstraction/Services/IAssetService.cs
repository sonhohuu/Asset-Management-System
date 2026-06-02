using RookiePhase2.Contracts.Requests.Assets;
using RookiePhase2.Contracts.Responses.Assets;
using RookiePhase2.Services.Common.Models;

namespace RookiePhase2.Services.Abstraction.Services;

public interface IAssetService
{
    public Task<IPaginate<AssetListItemResponse>> GetAssetsAsync(GetAssetListRequest request);
    Task<TResult<AssetDetailResponse>> GetAssetByIdAsync(Guid id);
    Task<TResult> UpdateAssetAsync(UpdateAssetRequest request);
    Task<TResult> DeleteAsset(Guid id);

}
