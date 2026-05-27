namespace RookiePhase2.ServiceTests.Tests.Users;

public class GetUsersAsync_Pagination_Service : UserServiceTestBase
{
    public GetUsersAsync_Pagination_Service()
    {
        var admin = AdminUser(Location.HCM);
        RepoMock.Setup(r => r.GetUserByIdAsync(AdminId)).ReturnsAsync(admin);
    }

    [Fact]
    public async Task GetUsersAsync_RepoReturnsTotal_TotalPreservedInResult()
    {
        // Arrange
        var page = new Paginate<User>(Array.Empty<User>(), 1, 5, 1) { Total = 42 };
        RepoMock.Setup(r => r.GetUsersAsync(
            It.IsAny<Location>(), It.IsAny<string?>(), It.IsAny<Role?>(),
            It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<int>(), It.IsAny<int>()))
            .ReturnsAsync(page);
        var request = new GetUserListRequest();

        // Act
        var result = await Sut.GetUsersAsync(request);

        // Assert
        result.Total.Should().Be(42);
    }

    [Fact]
    public async Task GetUsersAsync_RepoReturnsTotalPages_TotalPagesPreservedInResult()
    {
        // Arrange
        var page = new Paginate<User>(Array.Empty<User>(), 1, 5, 1) { Total = 42, TotalPages = 9 };
        RepoMock.Setup(r => r.GetUsersAsync(
            It.IsAny<Location>(), It.IsAny<string?>(), It.IsAny<Role?>(),
            It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<int>(), It.IsAny<int>()))
            .ReturnsAsync(page);
        var request = new GetUserListRequest();

        // Act
        var result = await Sut.GetUsersAsync(request);

        // Assert
        result.TotalPages.Should().Be(9);
    }

    [Fact]
    public async Task GetUsersAsync_DefaultRequest_ForwardsPageSize5ToRepo()
    {
        // Arrange
        RepoMock.Setup(r => r.GetUsersAsync(
            It.IsAny<Location>(), It.IsAny<string?>(), It.IsAny<Role?>(),
            It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<int>(), It.IsAny<int>()))
            .ReturnsAsync(EmptyUserPage());
        var request = new GetUserListRequest(); // default PageSize = 5

        // Act
        await Sut.GetUsersAsync(request);

        // Assert
        RepoMock.Verify(r => r.GetUsersAsync(
            It.IsAny<Location>(), It.IsAny<string?>(), It.IsAny<Role?>(),
            It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<int>(), 5),
            Times.Once);
    }
}
