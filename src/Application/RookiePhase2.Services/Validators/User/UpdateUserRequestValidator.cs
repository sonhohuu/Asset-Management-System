using System.Globalization;
using RookiePhase2.Contracts.Requests.Users;

public sealed class UpdateUserRequestValidator : AbstractValidator<UpdateUserRequest>
{
    public UpdateUserRequestValidator()
    {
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
    private bool BeAtLeast18(UpdateUserRequest request)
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
    private bool JoinedDateAfter18YearsOld(UpdateUserRequest request)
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
    private bool JoinedDateNotWeekend(UpdateUserRequest request)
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