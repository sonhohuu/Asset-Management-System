using System.Globalization;

namespace RookiePhase2.Services.Validators.User;

public static class UserRequestValidator
{
    private static readonly string[] DateFormats =
    [
        "d/M/yyyy",
        "dd/M/yyyy",
        "d/MM/yyyy",
        "dd/MM/yyyy"
    ];

    public static bool TryParseDate(string value, out DateTime date)
    {
        return DateTime.TryParseExact(
            value,
            DateFormats,
            CultureInfo.InvariantCulture,
            DateTimeStyles.None,
            out date);
    }

    public static bool BeValidDate(string value)
    {
        return TryParseDate(value, out _);
    }

    public static bool BeAtLeast18(string dobValue)
    {
        if (!TryParseDate(dobValue, out var dob))
            return false;

        var today = DateTime.Today;
        var age = today.Year - dob.Year;

        if (dob.Date > today.AddYears(-age))
            age--;

        return age >= 18;
    }

    public static bool JoinedDateAfter18YearsOld(
        string dobValue,
        string joinedDateValue)
    {
        if (!TryParseDate(dobValue, out var dob))
            return false;

        if (!TryParseDate(joinedDateValue, out var joinedDate))
            return false;

        return joinedDate >= dob.AddYears(18);
    }

    public static bool NotWeekend(string joinedDateValue)
    {
        if (!TryParseDate(joinedDateValue, out var joinedDate))
            return false;

        return joinedDate.DayOfWeek != DayOfWeek.Saturday
            && joinedDate.DayOfWeek != DayOfWeek.Sunday;
    }
}