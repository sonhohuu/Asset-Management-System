namespace RookiePhase2.ServiceTests.Tests.Providers;

public class DateTimeServiceTests
{
    private readonly DateTimeService _service = new();

    [Fact]
    public void UtcNow_ShouldReturnCurrentUtcTime()
    {
        // Arrange
        var before = DateTime.UtcNow;

        // Act
        var result = _service.UtcNow;

        var after = DateTime.UtcNow;

        // Assert
        result.Should().BeOnOrAfter(before);
        result.Should().BeOnOrBefore(after);
    }

    [Fact]
    public void OffsetUtcNow_ShouldReturnCurrentUtcOffsetTime()
    {
        // Arrange
        var before = DateTimeOffset.UtcNow;

        // Act
        var result = _service.OffsetUtcNow;

        var after = DateTimeOffset.UtcNow;

        // Assert
        result.Should().BeOnOrAfter(before);
        result.Should().BeOnOrBefore(after);
    }

    [Fact]
    public void GetFirstAndLastDateOfCurrentWeek_ShouldReturnSevenDayRange()
    {
        // Act
        var (startDate, endDate) = _service.GetFirstAndLastDateOfCurrentWeek();

        // Assert
        (endDate - startDate).Days.Should().Be(6);
    }

    [Fact]
    public void GetFirstAndLastDateOfCurrentWeek_ShouldReturnMondayAndSunday()
    {
        // Act
        var (startDate, endDate) = _service.GetFirstAndLastDateOfCurrentWeek();

        // Assert
        startDate.DayOfWeek.Should().Be(DayOfWeek.Monday);
        endDate.DayOfWeek.Should().Be(DayOfWeek.Sunday);
    }

    [Fact]
    public void GetFirstAndLastDateOfCurrentWeek_ShouldContainCurrentDate()
    {
        // Arrange
        var now = DateTime.UtcNow.Date;

        // Act
        var (startDate, endDate) = _service.GetFirstAndLastDateOfCurrentWeek();

        // Assert
        now.Should().BeOnOrAfter(startDate.Date);
        now.Should().BeOnOrBefore(endDate.Date);
    }
}