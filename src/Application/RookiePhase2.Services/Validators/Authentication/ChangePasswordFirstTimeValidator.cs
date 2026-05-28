using RookiePhase2.Contracts.Requests.Authentication;

namespace RookiePhase2.Services.Validators.Authentication;

public class ChangePasswordFirstTimeValidator : AbstractValidator<ChangePasswordFirstTime>
{
    public ChangePasswordFirstTimeValidator()
    {
        RuleFor(rule => rule.NewPassword)
            .NotEmpty()
            .WithMessage("Password must not be empty.")
            .MinimumLength(8)
            .WithMessage("Password must be at least 8 characters")
            .Matches("^(?=.*[a-z])(?=.*[A-Z])(?=.*[^a-zA-Z0-9]).+$")
            .WithMessage("The password must contain at least 1 normal case character, 1 uppercase character, and 1 special character.");
    }
}