using RookiePhase2.Contracts.Assets.Request;
using RookiePhase2.Contracts.Assets.Response;
using RookiePhase2.Services.Common.Models;

namespace RookiePhase2.Services.Abstraction.Services;

public interface IAssetService
{
    Task<TResult> UpdateAssetAsync(UpdateAssetRequest request);
    Task<TResult<AssetDetailResponse>> GetAssetByIdAsync(Guid id);
}