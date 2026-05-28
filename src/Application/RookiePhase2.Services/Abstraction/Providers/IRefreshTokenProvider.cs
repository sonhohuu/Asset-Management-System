namespace RookiePhase2.Services.Abstraction.Providers;

public interface IRefreshTokenProvider
{
    public string Generate();
}