namespace RookiePhase2.Services.Services;

public class DateTimeService : IDateTimeService
{
    public DateTime UtcNow => DateTime.UtcNow;

    public DateTimeOffset OffsetUtcNow => DateTimeOffset.UtcNow;

    public (DateTime, DateTime) GetFirstAndLastDateOfCurrentWeek()
    {
        var now = UtcNow;
        // Lấy ngày đầu tiên của tuần hiện tại (tính từ thứ Hai)
        var startOfWeek = now.AddDays(-(int)now.DayOfWeek + (int)DayOfWeek.Monday);
        // Ngày cuối cùng của tuần hiện tại
        var endOfWeek = startOfWeek.AddDays(6);

        return (startOfWeek, endOfWeek);
    }
}
