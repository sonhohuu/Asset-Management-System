using RookiePhase2.Domain.Entities;

namespace RookiePhase2.Domain.Repositories;

public interface IAssetRepository : IRepository<Asset>
{
    Task<Asset?> GetAssetByIdAsync(Guid id);
}