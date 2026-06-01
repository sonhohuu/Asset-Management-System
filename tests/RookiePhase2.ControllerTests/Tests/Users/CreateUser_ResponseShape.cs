using RookiePhase2.Contracts.Requests.Users;
using RookiePhase2.ControllerTests.Tests.Users;
using RookiePhase2.Domain.Entities;
using RookiePhase2.Services.Common.Constants;
namespace RookiePhase2.ControllerTests.Tests.Users;

public class CreateUser_ResponseShape : UsersControllerTestBase
{
    [Fact]
    public async Task CreateUser_When_Service_Returns_Success_Should_Return_Ok()
    {
        // Arrange
        var request = BuildCreateUserRequest();
        var user = BuildUser();

        ServiceMock
            .Setup(x => x.CreateUser(request))
            .ReturnsAsync(TResult<User>.Success(user));

        // Act
        var result = await Sut.CreateUser(request, CancellationToken.None);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var response = Assert.IsType<ApiResponse<User?>>(okResult.Value);

        Assert.True(response.Success);
        Assert.Equal("Success", response.Message);
        Assert.Same(user, response.Data);

        ServiceMock.Verify(x => x.CreateUser(request), Times.Once);
    }

    [Fact]
    public async Task CreateUser_When_Service_Returns_Failure_Should_Return_BadRequest()
    {
        // Arrange
        var request = BuildCreateUserRequest();

        ServiceMock
            .Setup(x => x.CreateUser(request))
            .ReturnsAsync(TResult<User>.Failure("Invalid user data."));

        // Act
        var result = await Sut.CreateUser(request, CancellationToken.None);

        // Assert
        var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
        var response = Assert.IsType<ApiResponse<User>>(badRequestResult.Value);

        Assert.False(response.Success);
        Assert.Equal("Invalid user data.", response.Message);
        Assert.Null(response.Data);

        ServiceMock.Verify(x => x.CreateUser(request), Times.Once);
    }

    private static CreateUserRequest BuildCreateUserRequest() => new()
    {
        FirstName = "Duy",
        LastName = "Nguyen Van",
        DateOfBirth = "19/05/2002",
        JoinedDate = "25/05/2026",
        Gender = Gender.Male,
        Type = Role.Staff
    };

    private static User BuildUser() => new()
    {
        Id = Guid.NewGuid(),
        StaffCode = "SD0001",
        FirstName = "Duy",
        LastName = "Nguyen Van",
        Username = "duynv",
        PasswordHashed = "hashed-password",
        DateOfBirth = new DateTime(2002, 5, 19),
        JoinedDate = new DateTime(2026, 5, 25),
        Gender = Gender.Male,
        Role = Role.Staff,
        Location = Location.HCM,
        HasChangedPasswordFirstTime = false
    };
}