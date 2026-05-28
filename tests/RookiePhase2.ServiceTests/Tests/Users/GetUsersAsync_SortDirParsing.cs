namespace RookiePhase2.ServiceTests.Tests.Users;

public class GetUsersAsync_SortDirParsing : UserServiceTestBase
{
    public GetUsersAsync_SortDirParsing()
    {
        var admin = AdminUser(Location.HCM);
        RepoMock.Setup(r => r.GetUserByIdAsync(AdminId)).ReturnsAsync(admin);
        RepoMock.Setup(r => r.GetUsersAsync(
            It.IsAny<Location>(), It.IsAny<string?>(), It.IsAny<Role?>(),
            It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<int>(), It.IsAny<int>()))
            .ReturnsAsync(EmptyUserPage());
    }

    [Fact]
    public async Task GetUsersAsync_SortDirDesc_PassesSortDescTrueToRepo()
    {
        // Arrange
        var request = new GetUserListRequest { SortDir = "desc" };

        // Act
        await Sut.GetUsersAsync(request);

        // Assert
        RepoMock.Verify(r => r.GetUsersAsync(
            It.IsAny<Location>(), It.IsAny<string?>(), It.IsAny<Role?>(),
            It.IsAny<string>(), true, It.IsAny<int>(), It.IsAny<int>()),
            Times.Once);
    }

    [Fact]
    public async Task GetUsersAsync_SortDirAsc_PassesSortDescFalseToRepo()
    {
        // Arrange
        var request = new GetUserListRequest { SortDir = "asc" };

        // Act
        await Sut.GetUsersAsync(request);

        // Assert
        RepoMock.Verify(r => r.GetUsersAsync(
            It.IsAny<Location>(), It.IsAny<string?>(), It.IsAny<Role?>(),
            It.IsAny<string>(), false, It.IsAny<int>(), It.IsAny<int>()),
            Times.Once);
    }

    [Fact]
    public async Task GetUsersAsync_SortDirDESCUppercase_PassesSortDescTrueToRepo()
    {
        // Arrange
        var request = new GetUserListRequest { SortDir = "DESC" };

        // Act
        await Sut.GetUsersAsync(request);

        // Assert
        RepoMock.Verify(r => r.GetUsersAsync(
            It.IsAny<Location>(), It.IsAny<string?>(), It.IsAny<Role?>(),
            It.IsAny<string>(), true, It.IsAny<int>(), It.IsAny<int>()),
            Times.Once);
    }
}
