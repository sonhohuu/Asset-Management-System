using RookiePhase2.Contracts.Responses.Validators;

namespace RookiePhase2.Services.Validators;

public class ValidatorService(
    IServiceProvider serviceProvider
) : IValidatorService
{
    public async Task<ValidatorResponse> ValidateAsync<T>(T command)
    {
        var validator = serviceProvider.GetService<IValidator<T>>();
        if (validator is null) return new ValidatorResponse()
        {
            IsSuccess = false,
            Errors = new Dictionary<string, List<string>>()
            {
                {
                    "command",
                    new List<string>()
                    {
                        "The command is null"
                    }
                }
            }
        };
        FluentValidation.Results.ValidationResult validationResult = validator.Validate(command);
        if (!validationResult.IsValid)
        {
            Dictionary<string, List<string>> errors = new Dictionary<string, List<string>>();
            foreach (var item in validationResult.Errors)
            {
                if (errors.ContainsKey(item.PropertyName))
                    errors[item.PropertyName].Add("Property " + item.PropertyName + " failed validation. Error: " + item.ErrorMessage);
                else errors.Add(item.PropertyName, new List<string>()
                {
                    "Property " + item.PropertyName + " failed validation. Error: " + item.ErrorMessage
                });
            }
            return new ValidatorResponse()
            {
                IsSuccess = false,
                Errors = errors
            };
        }
        return new ValidatorResponse()
        {
            IsSuccess = true
        };
    }

    public Task ValidateAsync(object value)
    {
        throw new NotImplementedException();
    }
}