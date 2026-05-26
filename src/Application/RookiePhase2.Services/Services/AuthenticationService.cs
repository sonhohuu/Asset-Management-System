using RookiePhase2.Contracts.Requests;
using RookiePhase2.Domain.Abstraction;
using RookiePhase2.Services.Common.Models;

namespace RookiePhase2.Services.Services;

public class AuthenticationService(
    IUserRepository userRepository,
    IPasswordHasher passwordHasher,
    IJwtService jwtService) : IAuthenticationService
{
    public async Task<ApiResponse<string>> LoginAsync(SignInRequest request)
    {

        return ApiResponse<string>.Ok("Success");
    }
}