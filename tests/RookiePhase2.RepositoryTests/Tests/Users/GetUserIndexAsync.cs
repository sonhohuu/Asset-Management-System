using FluentAssertions;
using RookiePhase2.Domain.Entities;
using RookiePhase2.Domain.Enums;

namespace RookiePhase2.RepositoryTests.Tests.Users;

public class GetUserIndexPageAsync : UserRepositoryTestBase
{
    [Fact]
    public async Task GetOrderedUserIdsAsync_Should_Return_Users_By_Location()
    {
        // Arrange
        var hcmUser = MakeUser(location: Location.HCM);
        var hnUser = MakeUser(location: Location.HN);

        await SeedAsync(hcmUser, hnUser);

        // Act
        var result = await Sut.GetOrderedUserIdsAsync(
            Location.HCM,
            search: null,
            type: null,
            sortBy: "createdDate",
            sortDesc: true);

        // Assert
        result.Should().ContainSingle();
        result.Should().Contain(hcmUser.Id);
        result.Should().NotContain(hnUser.Id);
    }

    [Fact]
    public async Task GetOrderedUserIdsAsync_Should_Filter_By_Search_FullName()
    {
        // Arrange
        var matchedUser = MakeUser(
            firstName: "Nguyen",
            lastName: "Duy",
            username: "duynguyen");

        var otherUser = MakeUser(
            firstName: "Tran",
            lastName: "An",
            username: "tranans");

        await SeedAsync(matchedUser, otherUser);

        // Act
        var result = await Sut.GetOrderedUserIdsAsync(
            Location.HCM,
            search: "nguyen duy",
            type: null,
            sortBy: "createdDate",
            sortDesc: true);

        // Assert
        result.Should().ContainSingle();
        result[0].Should().Be(matchedUser.Id);
    }

    [Fact]
    public async Task GetOrderedUserIdsAsync_Should_Filter_By_Search_StaffCode()
    {
        // Arrange
        var matchedUser = MakeUser(staffCode: "SD1234");
        var otherUser = MakeUser(staffCode: "SD9999");

        await SeedAsync(matchedUser, otherUser);

        // Act
        var result = await Sut.GetOrderedUserIdsAsync(
            Location.HCM,
            search: "1234",
            type: null,
            sortBy: "createdDate",
            sortDesc: true);

        // Assert
        result.Should().ContainSingle();
        result[0].Should().Be(matchedUser.Id);
    }

    [Fact]
    public async Task GetOrderedUserIdsAsync_Should_Filter_By_Role()
    {
        // Arrange
        var staff = MakeUser(role: Role.Staff);
        var admin = MakeUser(role: Role.Admin);

        await SeedAsync(staff, admin);

        // Act
        var result = await Sut.GetOrderedUserIdsAsync(
            Location.HCM,
            search: null,
            type: Role.Admin,
            sortBy: "createdDate",
            sortDesc: true);

        // Assert
        result.Should().ContainSingle();
        result[0].Should().Be(admin.Id);
    }

    [Fact]
    public async Task GetOrderedUserIdsAsync_Should_Sort_By_StaffCode_Ascending()
    {
        // Arrange
        var user1 = MakeUser(staffCode: "SD0002");
        var user2 = MakeUser(staffCode: "SD0001");
        var user3 = MakeUser(staffCode: "SD0003");

        await SeedAsync(user1, user2, user3);

        // Act
        var result = await Sut.GetOrderedUserIdsAsync(
            Location.HCM,
            search: null,
            type: null,
            sortBy: "staffCode",
            sortDesc: false);

        // Assert
        result.Should().Equal(user2.Id, user1.Id, user3.Id);
    }

    [Fact]
    public async Task GetOrderedUserIdsAsync_Should_Sort_By_StaffCode_Descending()
    {
        // Arrange
        var user1 = MakeUser(staffCode: "SD0002");
        var user2 = MakeUser(staffCode: "SD0001");
        var user3 = MakeUser(staffCode: "SD0003");

        await SeedAsync(user1, user2, user3);

        // Act
        var result = await Sut.GetOrderedUserIdsAsync(
            Location.HCM,
            search: null,
            type: null,
            sortBy: "staffCode",
            sortDesc: true);

        // Assert
        result.Should().Equal(user3.Id, user1.Id, user2.Id);
    }

    [Fact]
    public async Task GetOrderedUserIdsAsync_Should_Sort_By_FullName_Ascending()
    {
        // Arrange
        var user1 = MakeUser(firstName: "Charlie", lastName: "Nguyen");
        var user2 = MakeUser(firstName: "Alice", lastName: "Tran");
        var user3 = MakeUser(firstName: "Bob", lastName: "Le");

        await SeedAsync(user1, user2, user3);

        // Act
        var result = await Sut.GetOrderedUserIdsAsync(
            Location.HCM,
            search: null,
            type: null,
            sortBy: "fullName",
            sortDesc: false);

        // Assert
        result.Should().Equal(user2.Id, user3.Id, user1.Id);
    }

    [Fact]
    public async Task GetOrderedUserIdsAsync_Should_Sort_By_Username_Ascending()
    {
        // Arrange
        var user1 = MakeUser(username: "charlie");
        var user2 = MakeUser(username: "alice");
        var user3 = MakeUser(username: "bob");

        await SeedAsync(user1, user2, user3);

        // Act
        var result = await Sut.GetOrderedUserIdsAsync(
            Location.HCM,
            search: null,
            type: null,
            sortBy: "username",
            sortDesc: false);

        // Assert
        result.Should().Equal(user2.Id, user3.Id, user1.Id);
    }

    [Fact]
    public async Task GetOrderedUserIdsAsync_Should_Sort_By_JoinedDate_Descending()
    {
        // Arrange
        var user1 = MakeUser(joinedDate: new DateTime(2024, 1, 1));
        var user2 = MakeUser(joinedDate: new DateTime(2025, 1, 1));
        var user3 = MakeUser(joinedDate: new DateTime(2023, 1, 1));

        await SeedAsync(user1, user2, user3);

        // Act
        var result = await Sut.GetOrderedUserIdsAsync(
            Location.HCM,
            search: null,
            type: null,
            sortBy: "joinedDate",
            sortDesc: true);

        // Assert
        result.Should().Equal(user2.Id, user1.Id, user3.Id);
    }

    [Fact]
    public async Task GetOrderedUserIdsAsync_Should_Use_JoinedDate_As_Default_Sort()
    {
        // Arrange
        var user1 = MakeUser(joinedDate: new DateTime(2024, 1, 1));
        var user2 = MakeUser(joinedDate: new DateTime(2025, 1, 1));
        var user3 = MakeUser(joinedDate: new DateTime(2023, 1, 1));

        await SeedAsync(user1, user2, user3);

        // Act
        var result = await Sut.GetOrderedUserIdsAsync(
            Location.HCM,
            search: null,
            type: null,
            sortBy: "invalidColumn",
            sortDesc: false);

        // Assert
        result.Should().Equal(user3.Id, user1.Id, user2.Id);
    }

    [Fact]
    public async Task CountAsync_Should_Return_Count_By_Predicate()
    {
        // Arrange
        var staff1 = MakeUser(role: Role.Staff);
        var staff2 = MakeUser(role: Role.Staff);
        var admin = MakeUser(role: Role.Admin);

        await SeedAsync(staff1, staff2, admin);

        // Act
        var result = await Sut.CountAsync(u => u.Role == Role.Staff);

        // Assert
        result.Should().Be(2);
    }
}