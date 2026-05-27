namespace RookiePhase2.RepositoryTests.Tests.Users;

public class GetUsersAsync_Sort : UserRepositoryTestBase
{
    [Fact]
    public async Task GetUsersAsync_SortByJoinedDateDesc_ReturnsMostRecentFirst()
    {
        // Arrange
        await SeedAsync(
            MakeUser(joinedDate: new DateTime(2020, 1, 1)),
            MakeUser(joinedDate: new DateTime(2021, 6, 1)),
            MakeUser(joinedDate: new DateTime(2023, 1, 1)));

        // Act
        var result = await Sut.GetUsersAsync(Location.HCM, null, null, "joinedDate", sortDesc: true, 1, 10);

        // Assert
        result.Items[0].JoinedDate.Should().Be(new DateTime(2023, 1, 1));
    }

    [Fact]
    public async Task GetUsersAsync_SortByJoinedDateAsc_ReturnsOldestFirst()
    {
        // Arrange
        await SeedAsync(
            MakeUser(joinedDate: new DateTime(2020, 1, 1)),
            MakeUser(joinedDate: new DateTime(2021, 6, 1)),
            MakeUser(joinedDate: new DateTime(2023, 1, 1)));

        // Act
        var result = await Sut.GetUsersAsync(Location.HCM, null, null, "joinedDate", sortDesc: false, 1, 10);

        // Assert
        result.Items[0].JoinedDate.Should().Be(new DateTime(2020, 1, 1));
    }

    [Fact]
    public async Task GetUsersAsync_SortByStaffCodeDesc_ReturnsHighestCodeFirst()
    {
        // Arrange
        await SeedAsync(
            MakeUser(staffCode: "SD0001"),
            MakeUser(staffCode: "SD0002"),
            MakeUser(staffCode: "SD0003"));

        // Act
        var result = await Sut.GetUsersAsync(Location.HCM, null, null, "staffCode", sortDesc: true, 1, 10);

        // Assert
        result.Items[0].StaffCode.Should().Be("SD0003");
    }

    [Fact]
    public async Task GetUsersAsync_SortByStaffCodeAsc_ReturnsLowestCodeFirst()
    {
        // Arrange
        await SeedAsync(
            MakeUser(staffCode: "SD0001"),
            MakeUser(staffCode: "SD0002"),
            MakeUser(staffCode: "SD0003"));

        // Act
        var result = await Sut.GetUsersAsync(Location.HCM, null, null, "staffCode", sortDesc: false, 1, 10);

        // Assert
        result.Items[0].StaffCode.Should().Be("SD0001");
    }

    [Fact]
    public async Task GetUsersAsync_SortByUsernameAsc_ReturnsAlphabeticalOrder()
    {
        // Arrange
        await SeedAsync(
            MakeUser(username: "charlie"),
            MakeUser(username: "alice"),
            MakeUser(username: "bob"));

        // Act
        var result = await Sut.GetUsersAsync(Location.HCM, null, null, "username", sortDesc: false, 1, 10);

        // Assert
        result.Items[0].Username.Should().Be("alice");
        result.Items[1].Username.Should().Be("bob");
        result.Items[2].Username.Should().Be("charlie");
    }

    [Fact]
    public async Task GetUsersAsync_UnknownSortBy_FallsBackToJoinedDateDesc()
    {
        // Arrange
        await SeedAsync(
            MakeUser(joinedDate: new DateTime(2020, 1, 1)),
            MakeUser(joinedDate: new DateTime(2023, 1, 1)));

        // Act
        var result = await Sut.GetUsersAsync(Location.HCM, null, null, "garbage", sortDesc: true, 1, 10);

        // Assert
        result.Items[0].JoinedDate.Should().Be(new DateTime(2023, 1, 1));
    }
}
