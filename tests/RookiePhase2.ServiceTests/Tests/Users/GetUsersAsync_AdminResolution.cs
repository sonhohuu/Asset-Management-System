namespace RookiePhase2.ServiceTests.Tests.Users;

public class GetUsersAsync_AdminResolution : UserServiceTestBase
{
    [Fact]
    public async Task GetUsersAsync_AdminExists_PassesAdminLocationToRepo()
    {
        // Arrange
        var admin = AdminUser(Location.HCM);
        RepoMock.Setup(r => r.GetUserByIdAsync(AdminId)).ReturnsAsync(admin);
        RepoMock.Setup(r => r.GetUsersAsync(
            It.IsAny<Location>(), It.IsAny<string?>(), It.IsAny<Role?>(),
            It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<int>(), It.IsAny<int>()))
            .ReturnsAsync(EmptyUserPage());
        var request = new GetUserListRequest();

        // Act
        await Sut.GetUsersAsync(request);

        // Assert
        RepoMock.Verify(r => r.GetUsersAsync(
            Location.HCM, It.IsAny<string?>(), It.IsAny<Role?>(),
            It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<int>(), It.IsAny<int>()),
            Times.Once);
    }

    [Fact]
    public async Task GetUsersAsync_AdminNotFound_ThrowsNotFoundException()
    {
        // Arrange
        RepoMock.Setup(r => r.GetUserByIdAsync(It.IsAny<Guid>())).ReturnsAsync((User?)null);
        var request = new GetUserListRequest();

        // Act
        var act = async () => await Sut.GetUsersAsync(request);

        // Assert
        await act.Should().ThrowAsync<NotFoundException>();
    }

    [Fact]
    public async Task GetUsersAsync_AllParamsProvided_ForwardsAllParamsToRepo()
    {
        // Arrange
        var admin = AdminUser(Location.HCM);
        RepoMock.Setup(r => r.GetUserByIdAsync(AdminId)).ReturnsAsync(admin);
        RepoMock.Setup(r => r.GetUsersAsync(
            It.IsAny<Location>(), It.IsAny<string?>(), It.IsAny<Role?>(),
            It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<int>(), It.IsAny<int>()))
            .ReturnsAsync(EmptyUserPage());
        var request = new GetUserListRequest
        {
            Search   = "alice",
            Type     = Role.Staff,
            SortBy   = "StaffCode",
            SortDir  = "asc",
            Page     = 2,
            PageSize = 5,
        };

        // Act
        await Sut.GetUsersAsync(request);

        // Assert
        RepoMock.Verify(r => r.GetUsersAsync(
            Location.HCM, "alice", Role.Staff, "StaffCode", false, 2, 5),
            Times.Once);
    }
}
