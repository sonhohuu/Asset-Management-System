using RookiePhase2.Contracts.Requests.Authentication;
using RookiePhase2.Contracts.Responses.Authentication;
using RookiePhase2.Domain.Abstraction;
using RookiePhase2.Services.Common.Models;
using RookiePhase2.Services.Validators.Authentication;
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
    public async Task<TResult> ChangePasswordAsync(Guid? userId, ChangePassword changePassword)
    {
        if (userId == null)
            return TResult.Failure("Unauthorized!", ErrorCodes.UNAUTHORIZED);
        User? userCheck = await userRepository.GetUserByIdAsync((Guid)userId);
        if (userCheck == null)
            return TResult.Failure("User not exists.", ErrorCodes.UNAUTHORIZED);
        if (!userCheck!.HasChangedPasswordFirstTime)
            return TResult.Failure("User needs to change password for first time logging in.", ErrorCodes.BAD_REQUEST);

        //Validator
        ValidatorResponse validationResult = await validatorService.ValidateAsync<ChangePassword>(changePassword);
        if (!validationResult.IsSuccess) return TResult.ValidationFailure(
            validationResult.Errors.ToDictionary(
                item => item.Key,
                item => item.Value.ToArray()));

        if (!passwordHasher.Verify(changePassword.OldPassword, userCheck.PasswordHashed))
            return TResult.Failure("Wrong password!", ErrorCodes.BAD_REQUEST);
        userCheck.PasswordHashed = passwordHasher.Hash(changePassword.NewPassword);
        await userRepository.UpdateAsync(userCheck);
        await userRepository.SaveChangesAsync();
        return TResult.Success();
    }

    public async Task<TResult> ChangePasswordFirstTimeAsync(Guid? userId, ChangePasswordFirstTime changePassword)
    {
        if (userId == null)
            return TResult.Failure("Unauthorized!", ErrorCodes.UNAUTHORIZED);

        User? userFetch = await userRepository.GetUserByIdAsync((Guid)userId);
        if (userFetch == null)
            TResult.Failure("Unauthorized!", ErrorCodes.UNAUTHORIZED);
        if (userFetch!.HasChangedPasswordFirstTime)
            return TResult.Failure("User has already changed password!", ErrorCodes.BAD_REQUEST);

        //Validator
        ValidatorResponse validationResult = await validatorService.ValidateAsync<ChangePasswordFirstTime>(changePassword);
        if (!validationResult.IsSuccess) return TResult.ValidationFailure(
            validationResult.Errors.ToDictionary(
                item => item.Key,
                item => item.Value.ToArray()));

        userFetch.PasswordHashed = passwordHasher.Hash(changePassword.NewPassword);
        userFetch.HasChangedPasswordFirstTime = true;
        await userRepository.UpdateAsync(userFetch);
        await userRepository.SaveChangesAsync();
        return TResult.Success();
    }

    public async Task<TResult<SignInResponse>> LoginAsync(SignInRequest request)
    {
        ValidatorResponse validator = await validatorService.ValidateAsync<SignInRequest>(request);
        if (!validator.IsSuccess) return TResult<SignInResponse>.ValidationFailure(
            validator.Errors.ToDictionary(
                x => x.Key,
                x => x.Value.ToArray()));
        User? user = await userRepository.GetUserByUsernameAsync(request.Username);
        if (user == null) 
            return TResult<SignInResponse>.Failure("Username or password is incorrect. Please try again.", ErrorCodes.BAD_REQUEST);
            
        if (user == null || user.DeletedAtUtc.HasValue) 
            return TResult<SignInResponse>.Failure("Your account is disabled. Please contact with IT Team.", ErrorCodes.FORBIDDEN);
        
        if (user == null || !passwordHasher.Verify(request.Password, user.PasswordHashed))
        {
            return TResult<SignInResponse>.Failure("Username or password is incorrect. Please try again.", ErrorCodes.BAD_REQUEST);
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
            Username = user.Username,
            HasChangedPasswordFirstTime = user.HasChangedPasswordFirstTime,
            RefreshToken = refreshTokenGenerated.TokenHashed
        });
    }

    public async Task<TResult> LogoutAsync(Guid? userId)
    {
        if (userId == null) 
            return TResult.Failure("You do not have permission!", ErrorCodes.UNAUTHORIZED);

        List<RefreshToken> refreshTokens = await refreshTokenRepository.GetRefreshTokensByUserAndNotRevoked((Guid) userId);
        foreach (RefreshToken item in refreshTokens)
        {
            item.RevokedAt = DateTime.UtcNow;
        }
        return TResult.Success();
    }

    public async Task<TResult<SignInResponse>> RefreshTokenAsync(string refreshToken)
    {
        RefreshToken? refreshTokenCheck = await refreshTokenRepository.GetRefreshTokenByTokenAndUser(refreshToken);

        if (refreshTokenCheck == null)
            return TResult<SignInResponse>.Failure("Token not found!", ErrorCodes.UNAUTHORIZED);

        if (refreshTokenCheck.ExpiresAt < DateTime.UtcNow)
        {
            refreshTokenCheck.RevokedAt = refreshTokenCheck.ExpiresAt;
            await refreshTokenRepository.UpdateAsync(refreshTokenCheck);
            return TResult<SignInResponse>.Failure("Unauthorized!", ErrorCodes.UNAUTHORIZED);
        }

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
            Username = refreshTokenCheck.User.Username,
            HasChangedPasswordFirstTime = refreshTokenCheck.User.HasChangedPasswordFirstTime,
            RefreshToken = refreshTokenGenerated.TokenHashed
        });
    }
}