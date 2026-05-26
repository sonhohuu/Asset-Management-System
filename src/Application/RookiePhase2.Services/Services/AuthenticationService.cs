using RookiePhase2.Contracts.Requests.Authentication;
using RookiePhase2.Contracts.Responses.Authentication;
using RookiePhase2.Domain.Abstraction;
using RookiePhase2.Services.Common.Models;
using RookiePhase2.Services.Validators.Users;
using FluentValidation.Results;
using FluentValidation;
using RookiePhase2.Contracts.Responses.Validators;
using RookiePhase2.Domain.Enums;

namespace RookiePhase2.Services.Services;

public class AuthenticationService(
    IUserRepository userRepository,
    IPasswordHasher passwordHasher,
    IValidatorService validatorService,
    IJwtService jwtService) : IAuthenticationService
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
        return TResult<SignInResponse>.Success(new SignInResponse()
        {
            Role = (int)user.Role,
            Location = (int)user.Location,
            Token = token,
            HasChangedPasswordFirstTime = user.HasChangedPasswordFirstTime
        });
    }
}