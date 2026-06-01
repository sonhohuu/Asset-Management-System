using RookiePhase2.Contracts.Assets.Request;
using RookiePhase2.Contracts.Assets.Response;
using RookiePhase2.Services.Common.Models;
using RookiePhase2.Services.Validators.Asset;

namespace RookiePhase2.Services.Services;

public class AssetService(IValidatorService validatorService, IAssetRepository assetRepository) : IAssetService
{
    public async Task<TResult> UpdateAssetAsync(UpdateAssetRequest request)
    {
        UpdateAssetRequestValidator validator = new UpdateAssetRequestValidator();

        var validationResult = validator.Validate(request);
        if (!validationResult.IsValid)
        {
            var errors = string.Join(
                "\n",
                validationResult.Errors.Select(x => x.ErrorMessage)
            );

            return TResult.Failure(errors);
        }

        await validatorService.ValidateAsync(request);

        var existingAsset = await assetRepository.GetAssetByIdAsync(request.Id);
        if(existingAsset == null)
            return TResult.Failure(string.Format(MessageKey.NotFound, "Asset"), ErrorCodes.NOT_FOUND);

        existingAsset.AssetName = request.Name;
        existingAsset.Specification = request.Specification;
        existingAsset.InstalledDate = request.InstalledDate.Date;
        existingAsset.State = request.State;

        await assetRepository.UpdateAsync(existingAsset);
        await assetRepository.SaveChangesAsync();

        return TResult.Success();
    }

    public async Task<TResult<AssetDetailResponse>> GetAssetByIdAsync(Guid id)
    {
        var asset = await assetRepository.GetAssetByIdAsync(id);
        if (asset == null)
            return TResult<AssetDetailResponse>.Failure(
                string.Format(MessageKey.NotFound, "Asset"),
                ErrorCodes.NOT_FOUND);

        var response = new AssetDetailResponse
        {
            Id = asset.Id,
            AssetCode = asset.AssetCode,
            AssetName = asset.AssetName,
            Category = asset.Category.Name,
            Specification = asset.Specification,
            InstalledDate = asset.InstalledDate,
            State = asset.State,
            Location = asset.Location.ToString(),
        };

        return TResult<AssetDetailResponse>.Success(response);
    }

}