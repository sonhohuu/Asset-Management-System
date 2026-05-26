using RookiePhase2.Contracts.Requests.Authentication;
using RookiePhase2.Contracts.Responses.Authentication;
using RookiePhase2.Domain.Abstraction;
using RookiePhase2.Services.Common.Models;
using RookiePhase2.Services.Validators.Users;
using FluentValidation.Results;
using FluentValidation;
using RookiePhase2.Contracts.Responses.Validators;
using RookiePhase2.Domain.Enums;
using RookiePhase2.Services.Abstraction.Providers;

namespace RookiePhase2.Services.Services;

public class AuthenticationService(
    IUserRepository userRepository,
    IPasswordHasher passwordHasher,
    IValidatorService validatorService,
    IJwtService jwtService,
    IRefreshTokenRepository refreshTokenRepository,
    IConfiguration configuration,
    IRefreshTokenProvider refreshTokenProvider) : IAuthenticationService
{
    public async Task<TResult<SignInResponse>> LoginAsync(SignInRequest request)
    {
        ValidatorResponse validator = await validatorService.ValidateAsync<SignInRequest>(request);
        if (!validator.IsSuccess) return TResult<SignInResponse>.ValidationFailure(
            validator.Errors.ToDictionary(
                x => x.Key,
                x => x.Value.ToArray()));
        User? user = await userRepository.GetUserByUsername(request.Username);
        if (user == null || !passwordHasher.Verify(request.Password, user.PasswordHashed))
        {
            return TResult<SignInResponse>.Failure("Username or password is wrong!");
        }
        var token = jwtService.GenerateAccessToken(user);
        RefreshToken refreshTokenGenerated = new RefreshToken()
        {
            UserId = user.Id,
            ExpiresAt = DateTime.UtcNow
                .AddDays(Int32.Parse(configuration["JwtSettings:RefreshTokenExpirationDays"] ?? "7")),
            ReplaceByTokenId = Guid.NewGuid(),
            TokenHashed = refreshTokenProvider.Generate()
        };
        await refreshTokenRepository.InsertAsync(refreshTokenGenerated);
        await refreshTokenRepository.SaveChangesAsync();

        return TResult<SignInResponse>.Success(new SignInResponse()
        {
            Role = (int)user.Role,
            Location = (int)user.Location,
            AccessToken = token,
            HasChangedPasswordFirstTime = user.HasChangedPasswordFirstTime,
            RefreshToken = refreshTokenGenerated.TokenHashed
        });
    }

    public async Task<TResult<SignInResponse>> RefreshToken(string refreshToken)
    {
        RefreshToken? refreshTokenCheck = await refreshTokenRepository.GetRefreshTokenByTokenAndUser(refreshToken);

        if (refreshTokenCheck == null)
            return TResult<SignInResponse>.Failure("Token not found!", ErrorCodes.UNAUTHORIZED);

        if (refreshTokenCheck.ExpiresAt < DateTime.UtcNow)
            return TResult<SignInResponse>.Failure("Unauthorized!", ErrorCodes.UNAUTHORIZED);

        //handle
        refreshTokenCheck.RevokedAt = DateTime.UtcNow;
        await refreshTokenRepository.UpdateAsync(refreshTokenCheck);
        RefreshToken refreshTokenGenerated = new RefreshToken()
        {
            UserId = refreshTokenCheck.UserId,
            ExpiresAt = DateTime.UtcNow
                .AddDays(Int32.Parse(configuration["JwtSettings:RefreshTokenExpirationDays"] ?? "7")),
            ReplaceByTokenId = refreshTokenCheck.Id,
            TokenHashed = refreshTokenProvider.Generate()
        };
        await refreshTokenRepository.InsertAsync(refreshTokenGenerated);
        await refreshTokenRepository.SaveChangesAsync();

        string accessToken = jwtService.GenerateAccessToken(refreshTokenCheck.User);
        return TResult<SignInResponse>.Success(new SignInResponse()
        {
            Location = (int)refreshTokenCheck.User.Location,
            Role = (int)refreshTokenCheck.User.Role,
            AccessToken = accessToken,
            HasChangedPasswordFirstTime = refreshTokenCheck.User.HasChangedPasswordFirstTime,
            RefreshToken = refreshTokenGenerated.TokenHashed
        });
    }
}