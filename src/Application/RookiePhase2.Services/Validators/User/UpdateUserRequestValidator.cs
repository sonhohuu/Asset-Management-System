using System.Globalization;
using Azure.Core;
using RookiePhase2.Contracts.Requests.Users;
using RookiePhase2.Services.Validators.User;

public sealed class UpdateUserRequestValidator : AbstractValidator<UpdateUserRequest>
{
    public UpdateUserRequestValidator()
    {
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
            .Must(request => UserRequestValidator.JoinedDateAfter18YearsOld(request.DateOfBirth,request.JoinedDate))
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