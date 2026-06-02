using RookiePhase2.Contracts.Requests.Assets;
using RookiePhase2.Contracts.Responses.Assets;
using RookiePhase2.Services.Common.Exceptions;
using RookiePhase2.Services.Common.Models;
using RookiePhase2.Services.Validators.Asset;
using RookiePhase2.Domain.Abstraction;
using RookiePhase2.Domain.Enums;

namespace RookiePhase2.Services.Services;

public class AssetService(IAssetRepository assetRepository,
                          IValidatorService validatorService,
                          ICurrentUserService currentUserService) : IAssetService
{

    public async Task<IPaginate<AssetListItemResponse>> GetAssetsAsync(GetAssetListRequest request)
    {
        if (!Enum.TryParse<Location>(currentUserService.Location, out var adminLocation))
        {
            throw new NotFoundException("Admin location not found.");
        }

        var sortDesc = request.SortDir.Equals("desc", StringComparison.OrdinalIgnoreCase);
        var page = await assetRepository.GetAssetsAsync(
            adminLocation, request.Search?.Trim(), request.States, request.CategoryIds,
            request.SortBy, sortDesc, request.Page, request.PageSize);

        return new Paginate<AssetListItemResponse>
        {
            Page = page.Page,
            Size = page.Size,
            Total = page.Total,
            TotalPages = page.TotalPages,
            Items = page.Items.Select(a => new AssetListItemResponse
            {
                Id = a.Id,
                AssetCode = a.AssetCode,
                AssetName = a.AssetName,
                CategoryName = a.Category.Name,
                State = a.State
            }).ToList()
        };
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
        if (existingAsset == null)
            return TResult.Failure(string.Format(MessageKey.NotFound, "Asset"), ErrorCodes.NOT_FOUND);

        existingAsset.AssetName = request.Name;
        existingAsset.Specification = request.Specification;
        existingAsset.InstalledDate = request.InstalledDate.Date;
        existingAsset.State = request.State;

        await assetRepository.UpdateAsync(existingAsset);
        await assetRepository.SaveChangesAsync();

        return TResult.Success();
    }
    
    public async Task<TResult> DeleteAsset(Guid id)
    {
        var asset = await assetRepository.GetAssetByIdAsync(id);

        if (asset == null)
        {
            return TResult.Failure("Asset Not Found.", ErrorCodes.NOT_FOUND);
        }

        if (asset != null)
        {
            await assetRepository.DeleteAsync(asset);
            await assetRepository.SaveChangesAsync();
            return TResult.Success();
        }
        return TResult.Failure("Unable To Delete This Asset.", ErrorCodes.BAD_REQUEST);
    }

}
