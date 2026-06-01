namespace RookiePhase2.Repositories.Repositories;

public class AssetRepository(AppDbContext context) : Repository<Asset>(context), IAssetRepository
{
    public async Task<Asset?> GetAssetByIdAsync(Guid id)
    {
        return await context.Assets.Include(x => x.Category).FirstOrDefaultAsync(u => u.Id == id);
    }
}