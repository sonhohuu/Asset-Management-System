namespace RookiePhase2.Repositories.Repositories;

public class RefreshTokenRepository(AppDbContext context) : Repository<RefreshToken>(context), IRefreshTokenRepository
{
    public async Task<RefreshToken?> GetRefreshTokenByTokenAndUser(string token)
    {
        return await context.RefreshTokens
            .Include(item => item.User)
            .FirstOrDefaultAsync(item => item.TokenHashed.Equals(token));
    }
}