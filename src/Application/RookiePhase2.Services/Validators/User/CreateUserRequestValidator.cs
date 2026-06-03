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
            .NotEmpty().WithMessage(string.Format(MessageKey.Required, "First Name"))
            .MinimumLength(1)
            .WithMessage(string.Format(MessageKey.Length, "First name", 1, 50))
            .MaximumLength(50)
            .WithMessage(string.Format(MessageKey.Length, "First name", 1, 50))
            .Matches(@"^[\p{L}]+(?: [\p{L}]+)*$")
            .WithMessage(string.Format(MessageKey.UserNameFormat, "First name"));

        // Last name
        RuleFor(request => request.LastName)
            //.Cascade(CascadeMode.StopOnFirstFailure)
            .NotEmpty().WithMessage(string.Format(MessageKey.Required, "Last Name"))
            .MinimumLength(1)
            .WithMessage(string.Format(MessageKey.Length, "Last name", 1, 50))
            .MaximumLength(50)
            .WithMessage(string.Format(MessageKey.Length, "Last name", 1, 50))
            .Matches(@"^[\p{L}]+(?: [\p{L}]+)*$")
            .WithMessage(string.Format(MessageKey.UserNameFormat, "Last name"));

        RuleFor(request => request.DateOfBirth)
          //.Cascade(CascadeMode.StopOnFirstFailure)
          .NotEmpty()
          .WithMessage(string.Format(MessageKey.Required, "Date of Birth"))
          .Must(UserRequestValidator.BeValidDate)
          .WithMessage(string.Format(MessageKey.DateFormat, "Date of Birth"));

        RuleFor(request => request.JoinedDate)
            //.Cascade(CascadeMode.StopOnFirstFailure)
            .NotEmpty()
            .WithMessage(string.Format(MessageKey.Required, "Joined Date"))
            .Must(UserRequestValidator.BeValidDate)
            .WithMessage(string.Format(MessageKey.DateFormat, "Joined Date"));

        RuleFor(request => request)
            //.Cascade(CascadeMode.StopOnFirstFailure)
            .NotNull()
            .Must(request => UserRequestValidator.BeAtLeast18(request.DateOfBirth))
            .WithMessage(string.Format(MessageKey.UnderAge18));

        RuleFor(request => request)
            //.Cascade(CascadeMode.StopOnFirstFailure)
            .NotNull()
            .Must(request => UserRequestValidator.JoinedDateAfter18YearsOld(request.DateOfBirth, request.JoinedDate))
            .WithMessage(string.Format(MessageKey.UnderAge18JoinCompany));

        RuleFor(request => request)
            //.Cascade(CascadeMode.StopOnFirstFailure)
            .NotNull()
            .Must(request => UserRequestValidator.NotWeekend(request.JoinedDate))
            .WithMessage(string.Format(MessageKey.WeekendDay, "Joined date"));

        // Gender
        RuleFor(request => request.Gender)
            //.Cascade(CascadeMode.StopOnFirstFailure)
            .IsInEnum()
            .WithMessage(string.Format(MessageKey.InvalidValue, "Gender"));

        // Role
        RuleFor(request => request.Type)
            //.Cascade(CascadeMode.StopOnFirstFailure)
            .IsInEnum()
            .WithMessage(string.Format(MessageKey.InvalidValue, "Role"));
    }
}