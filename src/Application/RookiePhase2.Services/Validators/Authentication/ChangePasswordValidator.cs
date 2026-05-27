using RookiePhase2.Contracts.Requests.Authentication;

namespace RookiePhase2.Services.Validators.Authentication;

public class ChangePasswordValidator : AbstractValidator<ChangePassword>
{
    public ChangePasswordValidator()
    {
        RuleFor(rule => rule.NewPassword)
            .NotEmpty()
            .WithMessage("New password must not be empty.")
            .MinimumLength(8)
            .WithMessage("New password must be at least 8 characters")
            .Matches("^(?=.*[a-z])(?=.*[A-Z])(?=.*[^a-zA-Z0-9]).+$")
            .WithMessage("The new password must contain at least 1 normal case character, 1 uppercase character, and 1 special character.");

        RuleFor(rule => rule.OldPassword)
            .NotEmpty()
            .WithMessage("Old password must not be empty.")
            .MinimumLength(8)
            .WithMessage("Old password must be at least 8 characters");
    }
}