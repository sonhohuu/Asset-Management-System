using RookiePhase2.Domain.Entities;

namespace RookiePhase2.Domain.Repositories;

public interface IAssetRepository : IRepository<Asset>
{
    public Task<int> CountAssetsAsync();
    public Task<int> GetLatestAssetNumberByPrefixAsync(string prefix);
    Task<IPaginate<Asset>> GetAssetsAsync(
        Location location,
        string? search,
        List<AssetState>? states,
        List<Guid>? categoryIds,
        string sortBy,
        bool sortDesc,
        int page,
        int pageSize);
    Task<Asset?> GetAssetByIdAsync(Guid id);
    Task<Asset?> GetAssetByIdWithHistoricalAssignmentAsync(Guid id);
    Task<Asset?> GetAssetByIdAsyncWithFullHistoriesAsync(Guid id);
    public Task<bool> AnyAsync();
}
