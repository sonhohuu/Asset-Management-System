using RookiePhase2.Contracts.Requests.Users;
using RookiePhase2.Services.Common.Constants;
using RookiePhase2.Services.Validators.User;

public sealed class UpdateUserRequestValidator : AbstractValidator<UpdateUserRequest>
{
    public UpdateUserRequestValidator()
    {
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