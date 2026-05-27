namespace RookiePhase2.RepositoryTests.Tests.Users;

public class GetUsersAsync_LocationFilter : UserRepositoryTestBase
{
    [Fact]
    public async Task GetUsersAsync_LocationHCM_ReturnsOnlyHCMUsers()
    {
        // Arrange
        await SeedAsync(
            MakeUser(location: Location.HCM),
            MakeUser(location: Location.HCM),
            MakeUser(location: Location.HCM),
            MakeUser(location: Location.HN),
            MakeUser(location: Location.HN));

        // Act
        var result = await Sut.GetUsersAsync(Location.HCM, null, null, "JoinedDate", true, 1, 10);

        // Assert
        result.Total.Should().Be(3);
        result.Items.Should().OnlyContain(u => u.Location == Location.HCM);
    }

    [Fact]
    public async Task GetUsersAsync_LocationHN_ReturnsOnlyHNUsers()
    {
        // Arrange
        await SeedAsync(
            MakeUser(location: Location.HCM),
            MakeUser(location: Location.HCM),
            MakeUser(location: Location.HCM),
            MakeUser(location: Location.HN),
            MakeUser(location: Location.HN));

        // Act
        var result = await Sut.GetUsersAsync(Location.HN, null, null, "JoinedDate", true, 1, 10);

        // Assert
        result.Total.Should().Be(2);
        result.Items.Should().OnlyContain(u => u.Location == Location.HN);
    }

    [Fact]
    public async Task GetUsersAsync_NoUsersInLocation_ReturnsEmpty()
    {
        // Arrange
        await SeedAsync(
            MakeUser(location: Location.HCM),
            MakeUser(location: Location.HCM));

        // Act
        var result = await Sut.GetUsersAsync(Location.HN, null, null, "JoinedDate", true, 1, 10);

        // Assert
        result.Total.Should().Be(0);
        result.Items.Should().BeEmpty();
    }
}
