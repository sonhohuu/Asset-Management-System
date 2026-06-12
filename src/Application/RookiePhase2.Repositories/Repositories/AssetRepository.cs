namespace RookiePhase2.Repositories.Repositories;

public class AssetRepository(AppDbContext context) : Repository<Asset>(context), IAssetRepository
{
    public async Task<int> CountAssetsAsync()
    {
        return await context.Assets.CountAsync();
    }

    public async Task<int> GetLatestAssetNumberByPrefixAsync(string prefix)
    {
        var latestAssetCode = await context.Assets
            .IgnoreQueryFilters()
            .Where(a => a.AssetCode.StartsWith(prefix))
            .OrderByDescending(a => a.AssetCode)
            .Select(a => a.AssetCode)
            .FirstOrDefaultAsync();

        if (string.IsNullOrWhiteSpace(latestAssetCode))
        {
            return 0;
        }

        var numberPart = latestAssetCode[prefix.Length..];
        return int.TryParse(numberPart, out var number) ? number : 0;
    }

    public Task<IPaginate<Asset>> GetAssetsAsync(
        Location location, string? search, List<AssetState>? states, List<Guid>? categoryIds,
        string sortBy, bool sortDesc, int page, int pageSize)
    {
        var query = context.Assets
            .Include(a => a.Category)
            .Where(u => u.Location == location);

        if (!string.IsNullOrWhiteSpace(search))
        {
            var lower = search.ToLower();
            query = query.Where(a =>
                a.AssetName.ToLower().Contains(lower) ||
                a.AssetCode.ToLower().Contains(lower));
        }

        if (states is { Count: > 0 })
        {
            query = query.Where(a => states.Contains(a.State));
        }

        if (categoryIds is { Count: > 0 })
        {
            query = query.Where(a => categoryIds.Contains(a.CategoryId));
        }

        query = (sortBy, sortDesc) switch
        {
            ("assetCode",   true)  => query.OrderByDescending(a => a.AssetCode).ThenByDescending(a => a.CreatedAtUtc),
            ("assetCode",   false) => query.OrderBy(a => a.AssetCode).ThenByDescending(a => a.CreatedAtUtc),
            ("assetName",   true)  => query.OrderByDescending(a => a.AssetName).ThenByDescending(a => a.CreatedAtUtc),
            ("assetName",   false) => query.OrderBy(a => a.AssetName).ThenByDescending(a => a.CreatedAtUtc),
            ("category",    true)  => query.OrderByDescending(a => a.Category.Name).ThenByDescending(a => a.CreatedAtUtc),
            ("category",    false) => query.OrderBy(a => a.Category.Name).ThenByDescending(a => a.CreatedAtUtc),
            ("state",       true)  => query.OrderByDescending(a =>
                a.State == AssetState.Assigned ? 0 :
                a.State == AssetState.Available ? 1 :
                a.State == AssetState.NotAvailable ? 2 :
                a.State == AssetState.Recycled ? 3 : 4).ThenByDescending(a => a.CreatedAtUtc),
            ("state",       false) => query.OrderBy(a =>
                a.State == AssetState.Assigned ? 0 :
                a.State == AssetState.Available ? 1 :
                a.State == AssetState.NotAvailable ? 2 :
                a.State == AssetState.Recycled ? 3 : 4).ThenByDescending(a => a.CreatedAtUtc),
            ("createdDate", true)  => query.OrderByDescending(a => a.CreatedAtUtc),
            ("createdDate", false) => query.OrderBy(a => a.CreatedAtUtc),
            ("lastModifiedDate", true) => query.OrderByDescending(a => a.LastModifiedAtUtc),
            ("lastModifiedDate", false) => query.OrderBy(a => a.LastModifiedAtUtc),
            (_,             true)  => query.OrderByDescending(a => a.AssetName).ThenByDescending(a => a.CreatedAtUtc),
            (_,             false) => query.OrderBy(a => a.AssetName).ThenByDescending(a => a.CreatedAtUtc),
        };

        IPaginate<Asset> result = new Paginate<Asset>(query, page, pageSize, 1);
        return Task.FromResult(result);
    }

    public async Task<Asset?> GetAssetByIdAsync(Guid id)
    {
        return await context.Assets
            .Include(x => x.Category)
            .Include(x => x.HistoricalAssignments
                .Where(h => h.State == AssignmentState.Returned || h.State == AssignmentState.Accepted))
                .ThenInclude(h => h.AssignedToUser)
            .Include(x => x.HistoricalAssignments
                .Where(h => h.State == AssignmentState.Returned || h.State == AssignmentState.Accepted))
                .ThenInclude(h => h.AssignedByUser)
            .FirstOrDefaultAsync(x => x.Id == id);
    }

    public async Task<Asset?> GetAssetByIdAsyncWithFullHistoriesAsync(Guid id)
    {
        return await context.Assets
            .Include(x => x.HistoricalAssignments
                .Where(h => h.State != AssignmentState.Declined))
            .Include(x => x.HistoricalAssignments
                .Where(h => h.State != AssignmentState.Declined))
            .FirstOrDefaultAsync(x => x.Id == id);
    }

    public async Task<bool> AnyAsync()
    {
        return await context.Assets.AnyAsync();
    }

    public async Task<Asset?> GetAssetByIdWithHistoricalAssignmentAsync(Guid id)
    {
        return await context.Assets
            .Include(item => item.Category)
            .Include(item => item.HistoricalAssignments)
            .FirstOrDefaultAsync(item => item.Id == id);
    }
}
