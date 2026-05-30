using System.Globalization;
using RookiePhase2.Contracts.Requests.Users;
namespace RookiePhase2.Services.Validators.User;

public sealed class CreateUserRequestValidator : AbstractValidator<CreateUserRequest>
{
    public CreateUserRequestValidator()
    {
        // First name
        RuleFor(request => request.FirstName)
            //.Cascade(CascadeMode.StopOnFirstFailure)
            .NotEmpty().WithMessage("First name is required.")
            .MinimumLength(1)
            .WithMessage("First name must be at least 1 char.")
            .MaximumLength(50)
            .WithMessage("First name doesn't more than 50 chars.")
            .Matches(@"^[\p{L}]+$")
            .WithMessage("First name must not contain numbers, special characters or space.");

        // Last name
        RuleFor(request => request.LastName)
            //.Cascade(CascadeMode.StopOnFirstFailure)
            .NotEmpty().WithMessage("Last name is required.")
            .MinimumLength(1)
            .WithMessage("Last name must be at least 1 char.")
            .MaximumLength(50)
            .WithMessage("Last name doesn't more than 50 chars.")
            .Matches(@"^[\p{L}]+(?: [\p{L}]+)*$")
            .WithMessage("Last name must not contain numbers, special characters or more than 2 adjacent spaces");

        RuleFor(request => request.DateOfBirth)
          //.Cascade(CascadeMode.StopOnFirstFailure)
          .NotEmpty()
          .WithMessage("Please Select Date of Birth")
          .Must(UserRequestValidator.BeValidDate)
          .WithMessage("Date of Birth must be in format dd/MM/yyyy");

        RuleFor(request => request.JoinedDate)
            //.Cascade(CascadeMode.StopOnFirstFailure)
            .NotEmpty()
            .WithMessage("Please select Joined Date")
            .Must(UserRequestValidator.BeValidDate)
            .WithMessage("Joined Date must be in format dd/MM/yyyy");

        RuleFor(request => request)
            //.Cascade(CascadeMode.StopOnFirstFailure)
            .NotEmpty()
            .WithMessage("Please select a date")
            .Must(request => UserRequestValidator.BeAtLeast18(request.DateOfBirth))
            .WithMessage("User is under 18. Please select a different date");

        RuleFor(request => request)
            //.Cascade(CascadeMode.StopOnFirstFailure)
            .Must(request => UserRequestValidator.JoinedDateAfter18YearsOld(request.DateOfBirth, request.JoinedDate))
            .WithMessage("User under the age of 18 may not join company. Please select a different date");

        RuleFor(request => request)
            //.Cascade(CascadeMode.StopOnFirstFailure)
            .Must(request => UserRequestValidator.NotWeekend(request.JoinedDate))
            .WithMessage("Joined date is Saturday or Sunday. Please select a different date");

        // Gender
        RuleFor(request => request.Gender)
            //.Cascade(CascadeMode.StopOnFirstFailure)
            .IsInEnum()
            .WithMessage("Invalid Gender");

        // Role
        RuleFor(request => request.Type)
            //.Cascade(CascadeMode.StopOnFirstFailure)
            .IsInEnum()
            .WithMessage("Invalid Role");
    }
}