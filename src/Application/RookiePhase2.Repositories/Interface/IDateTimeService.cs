namespace RookiePhase2.Repositories.Interface;

public interface IDateTimeService
{
    public DateTime UtcNow { get; }
    public DateTimeOffset OffsetUtcNow { get; }
    public (DateTime, DateTime) GetFirstAndLastDateOfCurrentWeek();
}
