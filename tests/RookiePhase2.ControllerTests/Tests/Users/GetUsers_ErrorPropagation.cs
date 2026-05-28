using RookiePhase2.Contracts.Requests.Users;

namespace RookiePhase2.ControllerTests.Tests.Users;

public class GetUsers_ErrorPropagation : UsersControllerTestBase
{
    [Fact]
    public async Task GetUsers_ServiceThrowsNotFoundException_ExceptionPropagates()
    {
        // Arrange
        ServiceMock.Setup(s => s.GetUsersAsync(It.IsAny<GetUserListRequest>()))
            .ThrowsAsync(new NotFoundException("Admin user not found"));
        var request = new GetUserListRequest();

        // Act
        var act = async () => await Sut.GetUsers(request);

        // Assert
        await act.Should().ThrowAsync<NotFoundException>()
            .WithMessage("Admin user not found");
    }
}
