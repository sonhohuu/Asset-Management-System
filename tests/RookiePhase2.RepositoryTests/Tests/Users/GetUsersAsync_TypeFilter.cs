namespace RookiePhase2.RepositoryTests.Tests.Users;

public class GetUsersAsync_TypeFilter : UserRepositoryTestBase
{
    [Fact]
    public async Task GetUsersAsync_TypeAdmin_ReturnsOnlyAdmins()
    {
        // Arrange
        await SeedAsync(
            MakeUser(role: Role.Admin),
            MakeUser(role: Role.Admin),
            MakeUser(role: Role.Staff),
            MakeUser(role: Role.Staff),
            MakeUser(role: Role.Staff));

        // Act
        var result = await Sut.GetUsersAsync(Location.HCM, null, Role.Admin, "JoinedDate", true, 1, 10);

        // Assert
        result.Total.Should().Be(2);
        result.Items.Should().OnlyContain(u => u.Role == Role.Admin);
    }

    [Fact]
    public async Task GetUsersAsync_TypeStaff_ReturnsOnlyStaff()
    {
        // Arrange
        await SeedAsync(
            MakeUser(role: Role.Admin),
            MakeUser(role: Role.Admin),
            MakeUser(role: Role.Staff),
            MakeUser(role: Role.Staff),
            MakeUser(role: Role.Staff));

        // Act
        var result = await Sut.GetUsersAsync(Location.HCM, null, Role.Staff, "JoinedDate", true, 1, 10);

        // Assert
        result.Total.Should().Be(3);
        result.Items.Should().OnlyContain(u => u.Role == Role.Staff);
    }

    [Fact]
    public async Task GetUsersAsync_NullType_ReturnsAllRoles()
    {
        // Arrange
        await SeedAsync(
            MakeUser(role: Role.Admin),
            MakeUser(role: Role.Admin),
            MakeUser(role: Role.Staff),
            MakeUser(role: Role.Staff),
            MakeUser(role: Role.Staff));

        // Act
        var result = await Sut.GetUsersAsync(Location.HCM, null, null, "JoinedDate", true, 1, 10);

        // Assert
        result.Total.Should().Be(5);
    }
}
