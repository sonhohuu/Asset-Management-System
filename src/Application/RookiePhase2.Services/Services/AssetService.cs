using RookiePhase2.Contracts.Requests.Assets;
using RookiePhase2.Contracts.Responses.Assets;
using RookiePhase2.Services.Common.Exceptions;
using RookiePhase2.Services.Common.Models;
using RookiePhase2.Services.Validators.Asset;
using RookiePhase2.Domain.Enums;

namespace RookiePhase2.Services.Services;

public class AssetService(IAssetRepository assetRepository,
                          ICategoryRepository categoryRepository,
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
            CategoryId = asset.Category.Id,
            CategoryName = asset.Category.Name,
            Specification = asset.Specification,
            InstalledDate = DateTime.SpecifyKind(asset.InstalledDate, DateTimeKind.Utc),
            State = asset.State,
            Location = asset.Location.ToString(),
            HistoricalAssignments = asset.HistoricalAssignments.Select(a => new AssetHistoryAssignmentResponse
            {
                Id = a.Id,
                AssignedTo = a.AssignedToUser.Username,
                AssignedBy = a.AssignedByUser.Username,
                AssignedDate = DateTime.SpecifyKind(a.AssignedDate, DateTimeKind.Utc),
                ReturnedDate = a.ReturnedDate.HasValue ? DateTime.SpecifyKind(a.ReturnedDate.Value, DateTimeKind.Utc) : null
            }).ToList()
        };

        return TResult<AssetDetailResponse>.Success(response);
    }

    public async Task<TResult<AssetDetailResponse>> CreateAssetAsync(CreateAssetRequest request)
    {
        CreateAssetRequestValidator validator = new CreateAssetRequestValidator();

        var validationResult = validator.Validate(request);
        if (!validationResult.IsValid)
        {
            var errors = string.Join(
                "\n",
                validationResult.Errors.Select(x => x.ErrorMessage)
            );

            return TResult<AssetDetailResponse>.Failure(errors);
        }

        await validatorService.ValidateAsync(request);

        if (!Enum.TryParse<Location>(currentUserService.Location, out var adminLocation))
            return TResult<AssetDetailResponse>.Failure("Invalid current user location claim.");

        var category = await categoryRepository.GetCategoryByIdAsync(request.CategoryId);
        if (category == null)
            return TResult<AssetDetailResponse>.Failure(string.Format(MessageKey.NotFound, "Category"), ErrorCodes.NOT_FOUND);

        var assetCode = await GenerateAssetCodeAsync(category.Prefix);

        var asset = new Asset
        {
            AssetCode = assetCode,
            AssetName = request.AssetName,
            CategoryId = request.CategoryId,
            Specification = request.Specification,
            InstalledDate = request.InstalledDate,
            State = request.State,
            Location = adminLocation,
        };

        await assetRepository.InsertAsync(asset);
        await assetRepository.SaveChangesAsync();

        var response = new AssetDetailResponse
        {
            Id = asset.Id,
            AssetCode = asset.AssetCode,
            AssetName = asset.AssetName,
            CategoryId = category.Id,
            CategoryName = category.Name,
            Specification = asset.Specification,
            InstalledDate = asset.InstalledDate,
            State = asset.State,
            Location = asset.Location.ToString()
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

        var existingAsset = await assetRepository.GetAssetByIdWithHistoricalAssignmentAsync(request.Id);
        if (existingAsset == null)
            return TResult.Failure(string.Format(MessageKey.NotFound, "Asset"), ErrorCodes.NOT_FOUND);
        if (existingAsset.HistoricalAssignments.Any(item => item.State == AssignmentState.Accepted ||
                                                            item.State == AssignmentState.WaitingForAcceptance))
            return TResult.Failure(string.Format(MessageKey.InvalidAssignmentState), ErrorCodes.BAD_REQUEST);

        existingAsset.AssetName = request.Name;
        existingAsset.Specification = request.Specification;
        existingAsset.InstalledDate = request.InstalledDate;
        existingAsset.State = request.State;

        await assetRepository.UpdateAsync(existingAsset);
        await assetRepository.SaveChangesAsync();

        return TResult.Success();
    }

    public async Task<TResult> DeleteAsset(Guid id)
    {
        var asset = await assetRepository.GetAssetByIdAsyncWithFullHistoriesAsync(id);

        if (asset == null)
        {
            return TResult.Failure("Asset Not Found.", ErrorCodes.NOT_FOUND);
        }

        if (asset != null)
        {
            if (asset.State == AssetState.Assigned)
            {
                return TResult.Failure("Cannot delete an assigned asset.", ErrorCodes.BAD_REQUEST);
            }
            if (asset.HistoricalAssignments != null && asset.HistoricalAssignments.Any())
            {
                return TResult.Failure("Cannot delete an asset with historical assignments.", ErrorCodes.BAD_REQUEST);
            }

            await assetRepository.DeleteAsync(asset);
            await assetRepository.SaveChangesAsync();
            return TResult.Success();
        }
        return TResult.Failure("Unable To Delete This Asset.", ErrorCodes.BAD_REQUEST);
    }

    private async Task<string> GenerateAssetCodeAsync(string prefix)
    {
        var latestNumber = await assetRepository.GetLatestAssetNumberByPrefixAsync(prefix);
        var numberPart = (latestNumber + 1).ToString("D6");
        return $"{prefix}{numberPart}";
    }
}
