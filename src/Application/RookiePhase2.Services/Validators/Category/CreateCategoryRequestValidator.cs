using RookiePhase2.Contracts.Requests.Categories;

namespace RookiePhase2.Services.Validators.Category;

public class CreateCategoryRequestValidator : AbstractValidator<CreateCategoryRequest>
{
    public CreateCategoryRequestValidator()
    {
        RuleFor(rule => rule.Name)
            .NotNull()
            .WithMessage("Category's name must not be null!")
            .NotEmpty()
            .WithMessage("Category's name must not be empty!")
            .MinimumLength(2)
            .WithMessage("Category's name must be more than 2 characters!")
            .MaximumLength(50)
            .WithMessage("Category's name must not be more than 50 characters!");
        
        RuleFor(rule => rule.Prefix)
            .NotNull()
            .WithMessage("Category's prefix must not be null!")
            .NotEmpty()
            .WithMessage("Category's prefix must not be empty!")
            .MinimumLength(1)
            .WithMessage("Category's prefix must be at least 1 character!")
            .MaximumLength(5)
            .WithMessage("Category's prefix must not be more than 5 characters!");
    }
}
