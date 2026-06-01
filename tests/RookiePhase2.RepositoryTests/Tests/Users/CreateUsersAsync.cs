using RookiePhase2.RepositoryTests.Tests.Users;

namespace RookiePhase2.RepositoryTests.Tests.Users;

public class CreateUsersAsync : UserRepositoryTestBase
{
    [Fact]
    public async Task CountUserContainUsernameAsync_Should_Count_Exact_And_Number_Suffix_Usernames()
    {
        await SeedAsync(
            MakeUser(username: "duyn"),
            MakeUser(username: "duyn1"),
            MakeUser(username: "duyn2"),
            MakeUser(username: "duynl"),
            MakeUser(username: "duynabc"),
            MakeUser(username: "duyn123abc")
        );

        var result = await Sut.CountUserContainUsernameAsync("duyn");

        Assert.Equal(3, result);
    }

    [Fact]
    public async Task CountUserContainUsernameAsync_When_Only_Exact_Username_Exists_Should_Return_One()
    {
        await SeedAsync(
            MakeUser(username: "duyn")
        );

        var result = await Sut.CountUserContainUsernameAsync("duyn");

        Assert.Equal(1, result);
    }

    [Fact]
    public async Task CountUserContainUsernameAsync_When_No_Matching_Username_Should_Return_Zero()
    {
        await SeedAsync(
            MakeUser(username: "anlv"),
            MakeUser(username: "binhtmd"),
            MakeUser(username: "duyabc")
        );

        var result = await Sut.CountUserContainUsernameAsync("duyn");

        Assert.Equal(0, result);
    }

    [Fact]
    public async Task CountUserContainUsernameAsync_When_Db_Is_Empty_Should_Return_Zero()
    {
        var result = await Sut.CountUserContainUsernameAsync("duyn");

        Assert.Equal(0, result);
    }

    [Fact]
    public async Task GetLastestUserByStaffCodeAsync_Should_Return_Largest_StaffCode_Number()
    {
        await SeedAsync(
            MakeUser(staffCode: "SD0001", username: "user1"),
            MakeUser(staffCode: "SD0005", username: "user5"),
            MakeUser(staffCode: "SD0003", username: "user3")
        );

        var result = await Sut.GetLastestUserByStaffCodeAsync();

        Assert.Equal(5, result);
    }

    [Fact]
    public async Task GetLastestUserByStaffCodeAsync_When_StaffCode_Is_SD0010_Should_Return_10()
    {
        await SeedAsync(
            MakeUser(staffCode: "SD0010", username: "user10")
        );

        var result = await Sut.GetLastestUserByStaffCodeAsync();

        Assert.Equal(10, result);
    }

    [Fact]
    public async Task GetLastestUserByStaffCodeAsync_When_StaffCode_Is_SD9999_Should_Return_9999()
    {
        await SeedAsync(
            MakeUser(staffCode: "SD9999", username: "user9999")
        );

        var result = await Sut.GetLastestUserByStaffCodeAsync();

        Assert.Equal(9999, result);
    }
    [Fact]
    public async Task GetLastestUserByStaffCodeAsync_When_Db_Is_Empty_Should_Return_Zero()
    {
        // Act
        var result = await Sut.GetLastestUserByStaffCodeAsync();

        // Assert
        Assert.Equal(0, result);
    }
    [Fact]
    public async Task GetLastestUserByStaffCodeAsync_Should_Return_Largest_StaffCode()
    {
        // Arrange
        await SeedAsync(
            MakeUser(staffCode: "SD0001"),
            MakeUser(staffCode: "SD0009"),
            MakeUser(staffCode: "SD0010"),
            MakeUser(staffCode: "SD0005")
        );

        // Act
        var result = await Sut.GetLastestUserByStaffCodeAsync();

        // Assert
        Assert.Equal(10, result);
    }
    [Theory]
    [InlineData("SD0001", 1)]
    [InlineData("SD0010", 10)]
    [InlineData("SD0100", 100)]
    [InlineData("SD9999", 9999)]
    public async Task GetLastestUserByStaffCodeAsync_Should_Parse_Number_Correctly(
    string staffCode,
    int expected)
    {
        await SeedAsync(
            MakeUser(staffCode: staffCode)
        );

        var result = await Sut.GetLastestUserByStaffCodeAsync();

        Assert.Equal(expected, result);
    }
}
