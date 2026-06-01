using RookiePhase2.Domain.Entities;

namespace RookiePhase2.Domain.Repositories;

public interface IRefreshTokenRepository : IRepository<RefreshToken>
{
    public Task<RefreshToken?> GetRefreshTokenByTokenAndUser(string token);

    public Task<List<RefreshToken>> GetRefreshTokensByUserAndNotRevoked(Guid userId);
}