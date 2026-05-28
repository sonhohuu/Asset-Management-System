namespace RookiePhase2.RepositoryTests.Tests.Users;

public class GetUsersAsync_Pagination : UserRepositoryTestBase
{
    [Fact]
    public async Task GetUsersAsync_Page1PageSize5_Returns5Items()
    {
        // Arrange
        await SeedAsync(
            MakeUser(), MakeUser(), MakeUser(), MakeUser(), MakeUser(),
            MakeUser(), MakeUser(), MakeUser());

        // Act
        var result = await Sut.GetUsersAsync(Location.HCM, null, null, "JoinedDate", true, page: 1, pageSize: 5);

        // Assert
        result.Items.Count.Should().Be(5);
        result.Total.Should().Be(8);
        result.TotalPages.Should().Be(2);
    }

    [Fact]
    public async Task GetUsersAsync_Page2PageSize5_ReturnsRemainingItems()
    {
        // Arrange
        await SeedAsync(
            MakeUser(), MakeUser(), MakeUser(), MakeUser(), MakeUser(),
            MakeUser(), MakeUser(), MakeUser());

        // Act
        var result = await Sut.GetUsersAsync(Location.HCM, null, null, "JoinedDate", true, page: 2, pageSize: 5);

        // Assert
        result.Items.Count.Should().Be(3);
    }

    [Fact]
    public async Task GetUsersAsync_PageSizeExceedsTotal_ReturnsAllItems()
    {
        // Arrange
        await SeedAsync(MakeUser(), MakeUser(), MakeUser());

        // Act
        var result = await Sut.GetUsersAsync(Location.HCM, null, null, "JoinedDate", true, page: 1, pageSize: 10);

        // Assert
        result.Items.Count.Should().Be(3);
        result.TotalPages.Should().Be(1);
    }

    [Fact]
    public async Task GetUsersAsync_TypeFilterAndPagination_ReturnsCorrectPage()
    {
        // Arrange
        await SeedAsync(
            MakeUser(role: Role.Staff), MakeUser(role: Role.Staff), MakeUser(role: Role.Staff),
            MakeUser(role: Role.Staff), MakeUser(role: Role.Staff), MakeUser(role: Role.Staff),
            MakeUser(role: Role.Admin), MakeUser(role: Role.Admin),
            MakeUser(role: Role.Admin), MakeUser(role: Role.Admin));

        // Act
        var result = await Sut.GetUsersAsync(Location.HCM, null, Role.Staff, "JoinedDate", true, page: 1, pageSize: 3);

        // Assert
        result.Items.Count.Should().Be(3);
        result.Total.Should().Be(6);
    }
}
