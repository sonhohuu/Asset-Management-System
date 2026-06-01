namespace RookiePhase2.Repositories.Repositories;

public class AssetRepository(AppDbContext context) : Repository<Asset>(context), IAssetRepository
{
    
}