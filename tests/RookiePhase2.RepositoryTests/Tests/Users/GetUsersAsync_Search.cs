namespace RookiePhase2.RepositoryTests.Tests.Users;

public class GetUsersAsync_Search : UserRepositoryTestBase
{
    [Fact]
    public async Task GetUsersAsync_PartialFirstNameSearch_ReturnsMatchingUsers()
    {
        // Arrange
        await SeedAsync(
            MakeUser(firstName: "Alice", lastName: "Smith"),
            MakeUser(firstName: "Bob",   lastName: "Jones"));

        // Act
        var result = await Sut.GetUsersAsync(Location.HCM, "ali", null, "JoinedDate", true, 1, 10);

        // Assert
        result.Total.Should().Be(1);
        result.Items[0].FirstName.Should().Be("Alice");
    }

    [Fact]
    public async Task GetUsersAsync_UppercaseNameSearch_ReturnsCaseInsensitiveMatch()
    {
        // Arrange
        await SeedAsync(MakeUser(firstName: "Alice", lastName: "Smith"));

        // Act
        var result = await Sut.GetUsersAsync(Location.HCM, "ALICE", null, "JoinedDate", true, 1, 10);

        // Assert
        result.Total.Should().Be(1);
    }

    [Fact]
    public async Task GetUsersAsync_PartialStaffCodeSearch_ReturnsMatchingUsers()
    {
        // Arrange
        await SeedAsync(
            MakeUser(staffCode: "SD0001"),
            MakeUser(staffCode: "SD0002"));

        // Act
        var result = await Sut.GetUsersAsync(Location.HCM, "SD000", null, "JoinedDate", true, 1, 10);

        // Assert
        result.Total.Should().Be(2);
    }

    [Fact]
    public async Task GetUsersAsync_ExactStaffCodeSearch_ReturnsSingleUser()
    {
        // Arrange
        await SeedAsync(
            MakeUser(staffCode: "SD0001"),
            MakeUser(staffCode: "SD0002"));

        // Act
        var result = await Sut.GetUsersAsync(Location.HCM, "SD0001", null, "JoinedDate", true, 1, 10);

        // Assert
        result.Total.Should().Be(1);
        result.Items[0].StaffCode.Should().Be("SD0001");
    }

    [Fact]
    public async Task GetUsersAsync_NullSearch_ReturnsAllUsersInLocation()
    {
        // Arrange
        await SeedAsync(MakeUser(), MakeUser(), MakeUser());

        // Act
        var result = await Sut.GetUsersAsync(Location.HCM, null, null, "JoinedDate", true, 1, 10);

        // Assert
        result.Total.Should().Be(3);
    }

    [Fact]
    public async Task GetUsersAsync_EmptySearch_ReturnsAllUsersInLocation()
    {
        // Arrange
        await SeedAsync(MakeUser(), MakeUser(), MakeUser());

        // Act
        var result = await Sut.GetUsersAsync(Location.HCM, "", null, "JoinedDate", true, 1, 10);

        // Assert
        result.Total.Should().Be(3);
    }

    [Fact]
    public async Task GetUsersAsync_SearchWithNoMatch_ReturnsEmpty()
    {
        // Arrange
        await SeedAsync(
            MakeUser(firstName: "Alice"),
            MakeUser(firstName: "Bob"));

        // Act
        var result = await Sut.GetUsersAsync(Location.HCM, "xyz", null, "JoinedDate", true, 1, 10);

        // Assert
        result.Total.Should().Be(0);
        result.Items.Should().BeEmpty();
    }
}
