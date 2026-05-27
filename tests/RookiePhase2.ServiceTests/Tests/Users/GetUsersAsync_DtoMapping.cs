namespace RookiePhase2.ServiceTests.Tests.Users;

public class GetUsersAsync_DtoMapping : UserServiceTestBase
{
    private readonly User _staffUser = new()
    {
        Id             = Guid.NewGuid(),
        StaffCode      = "SD0042",
        FirstName      = "Nguyen",
        LastName       = "Van A",
        Username       = "nguyenvana",
        PasswordHashed = "secret",
        DateOfBirth    = new DateTime(1995, 3, 15),
        JoinedDate     = new DateTime(2022, 7, 1),
        Role           = Role.Staff,
        Location       = Location.HCM,
        HasChangedPasswordFirstTime = true,
    };

    public GetUsersAsync_DtoMapping()
    {
        var admin = AdminUser(Location.HCM);
        RepoMock.Setup(r => r.GetUserByIdAsync(AdminId)).ReturnsAsync(admin);
        RepoMock.Setup(r => r.GetUsersAsync(
            It.IsAny<Location>(), It.IsAny<string?>(), It.IsAny<Role?>(),
            It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<int>(), It.IsAny<int>()))
            .ReturnsAsync(UserPageOf(_staffUser));
    }

    [Fact]
    public async Task GetUsersAsync_UserWithStaffCode_MapsStaffCodeToDto()
    {
        // Arrange
        var request = new GetUserListRequest();

        // Act
        var result = await Sut.GetUsersAsync(request);

        // Assert
        result.Items[0].StaffCode.Should().Be("SD0042");
    }

    [Fact]
    public async Task GetUsersAsync_UserWithFirstAndLastName_FullNameIsConcatenated()
    {
        // Arrange
        var request = new GetUserListRequest();

        // Act
        var result = await Sut.GetUsersAsync(request);

        // Assert
        result.Items[0].FullName.Should().Be("Nguyen Van A");
    }

    [Fact]
    public async Task GetUsersAsync_UserWithUsername_MapsUsernameToDto()
    {
        // Arrange
        var request = new GetUserListRequest();

        // Act
        var result = await Sut.GetUsersAsync(request);

        // Assert
        result.Items[0].Username.Should().Be("nguyenvana");
    }

    [Fact]
    public async Task GetUsersAsync_UserWithJoinedDate_MapsJoinedDateToDto()
    {
        // Arrange
        var request = new GetUserListRequest();

        // Act
        var result = await Sut.GetUsersAsync(request);

        // Assert
        result.Items[0].JoinedDate.Should().Be(new DateTime(2022, 7, 1));
    }

    [Fact]
    public async Task GetUsersAsync_UserWithRoleStaff_MapsTypeAsStaffString()
    {
        // Arrange
        var request = new GetUserListRequest();

        // Act
        var result = await Sut.GetUsersAsync(request);

        // Assert
        result.Items[0].Type.Should().Be("Staff");
    }

    [Fact]
    public async Task GetUsersAsync_UserWithRoleAdmin_MapsTypeAsAdminString()
    {
        // Arrange
        var adminUser = new User
        {
            Id             = Guid.NewGuid(),
            StaffCode      = "SD0099",
            FirstName      = "Le",
            LastName       = "Thi B",
            Username       = "lethib",
            PasswordHashed = "hash",
            DateOfBirth    = new DateTime(1988, 1, 1),
            JoinedDate     = new DateTime(2019, 1, 1),
            Role           = Role.Admin,
            Location       = Location.HCM,
            HasChangedPasswordFirstTime = true,
        };
        RepoMock.Setup(r => r.GetUsersAsync(
            It.IsAny<Location>(), It.IsAny<string?>(), It.IsAny<Role?>(),
            It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<int>(), It.IsAny<int>()))
            .ReturnsAsync(UserPageOf(adminUser));
        var request = new GetUserListRequest();

        // Act
        var result = await Sut.GetUsersAsync(request);

        // Assert
        result.Items[0].Type.Should().Be("Admin");
    }
}
