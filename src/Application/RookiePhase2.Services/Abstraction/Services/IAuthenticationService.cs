using RookiePhase2.Contracts.Requests;
using RookiePhase2.Services.Common.Models;

namespace RookiePhase2.Services.Abstraction.Services;

public interface IAuthenticationService
{
    public Task<ApiResponse<string>> LoginAsync(SignInRequest request);
}