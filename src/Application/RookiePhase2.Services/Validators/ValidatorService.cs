using FluentValidation;
using RookiePhase2.Services.Abstraction.Validation;
using Microsoft.Extensions.DependencyInjection;

namespace RookiePhase2.Services.Validators;

public class ValidatorService(
    IServiceProvider serviceProvider
) : IValidatorService
{
    public async Task ValidateAsync<T>(T command)
    {
        var validator = serviceProvider.GetService<IValidator<T>>();
        if (validator is null) return;
        await validator.ValidateAndThrowAsync(command);
    }

    public Task ValidateAsync(object value)
    {
        throw new NotImplementedException();
    }
}