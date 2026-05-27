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
            .Matches(@"^[\p{L}]+(?: [\p{L}]+)*$")
            .WithMessage("First name must not contain numbers, special characters or more than one space.");

        // Last name
        RuleFor(request => request.LastName)
            //.Cascade(CascadeMode.StopOnFirstFailure)
            .NotEmpty().WithMessage("Last name is required.")
            .MinimumLength(1)
            .WithMessage("Last name must be at least 1 char.")
            .MaximumLength(50)
            .WithMessage("Last name doesn't more than 50 chars.")
            .Matches(@"^[\p{L}]+(?: [\p{L}]+)*$")
            .WithMessage("Last name must not contain numbers, special characters or more than one space");

        RuleFor(request => request.DateOfBirth)
            //.Cascade(CascadeMode.StopOnFirstFailure)
            .NotEmpty()
            .WithMessage("Please Select Date of Birth")
            .Must(BeValidDob)
            .WithMessage("Date of Birth must be in format dd/MM/yyyy");

        RuleFor(request => request.JoinedDate)
            //.Cascade(CascadeMode.StopOnFirstFailure)
            .NotEmpty()
            .WithMessage("Please select Joined Date")
            .Must(BeValidDate)
            .WithMessage("Joined Date must be in format dd/MM/yyyy");

        RuleFor(request => request)
            //.Cascade(CascadeMode.StopOnFirstFailure)
            .NotEmpty()
            .WithMessage("Please select a date")
            .Must(BeAtLeast18)
            .WithMessage("User is under 18. Please select a different date");

        RuleFor(request => request)
            //.Cascade(CascadeMode.StopOnFirstFailure)
            .Must(JoinedDateAfter18YearsOld)
            .WithMessage("User under the age of 18 may not join company. Please select a different date");

        RuleFor(request => request)
            //.Cascade(CascadeMode.StopOnFirstFailure)
            .Must(JoinedDateNotWeekend)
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

    private bool BeValidDob(string dob)
    {
        return DateTime.TryParseExact(
            dob,
            "dd/MM/yyyy",
            CultureInfo.InvariantCulture,
            DateTimeStyles.None,
            out _);
    }

    private bool BeValidDate(string date)
    {
        return DateTime.TryParseExact(
            date,
            "dd/MM/yyyy",
            CultureInfo.InvariantCulture,
            DateTimeStyles.None,
            out _);
    }

    // Birthday >= 18 Age
    private bool BeAtLeast18(CreateUserRequest request)
    {
        if (!DateTime.TryParseExact(
                request.DateOfBirth,
                "dd/MM/yyyy",
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out var dob))
            return false;

        var today = DateTime.Today;

        var age = today.Year - dob.Year;

        if (dob.Date > today.AddYears(-age))
            age--;

        return age >= 18;
    }

    // JoinedDate have to after 18th birthday
    private bool JoinedDateAfter18YearsOld(CreateUserRequest request)
    {
        if (!DateTime.TryParseExact(
                request.DateOfBirth,
                "dd/MM/yyyy",
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out var dob))
            return false;

        if (!DateTime.TryParseExact(
                request.JoinedDate,
                "dd/MM/yyyy",
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out var joinedDate))
            return false;

        return joinedDate >= dob.AddYears(18);
    }

    // Unable to join at weekend
    private bool JoinedDateNotWeekend(CreateUserRequest request)
    {
        if (!DateTime.TryParseExact(
                request.JoinedDate,
                "dd/MM/yyyy",
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out var joinedDate))
            return false;

        return joinedDate.DayOfWeek != DayOfWeek.Saturday
               && joinedDate.DayOfWeek != DayOfWeek.Sunday;
    }
}