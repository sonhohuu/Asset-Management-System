using RookiePhase2.Contracts.Requests.Authentication;
using RookiePhase2.Contracts.Responses.Authentication;
using RookiePhase2.Services.Common.Models;

namespace RookiePhase2.Services.Abstraction.Services;

public interface IAuthenticationService
{
    public Task<TResult<SignInResponse>> LoginAsync(SignInRequest request);
    public Task<TResult<SignInResponse>> RefreshToken(string refreshToken);
}