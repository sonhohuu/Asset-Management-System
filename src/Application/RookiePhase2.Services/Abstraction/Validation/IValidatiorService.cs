namespace RookiePhase2.Services.Abstraction.Validation;

public interface IValidatorService
{
    public Task ValidateAsync<T>(T command);
    public Task ValidateAsync(object value);
}