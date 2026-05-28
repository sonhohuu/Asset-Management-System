using RookiePhase2.Contracts.Responses.Validators;

namespace RookiePhase2.Services.Abstraction.Validation;

public interface IValidatorService
{
    public Task<ValidatorResponse> ValidateAsync<T>(T command);
    public Task ValidateAsync(object value);
}