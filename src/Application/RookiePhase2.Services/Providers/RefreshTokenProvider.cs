using System.Security.Cryptography;
using RookiePhase2.Services.Abstraction.Providers;

namespace RookiePhase2.Services.Providers;

public class RefreshTokenProvider : IRefreshTokenProvider
{
    public string Generate()
    {
        return Convert.ToBase64String(
            RandomNumberGenerator.GetBytes(64));
    }
}