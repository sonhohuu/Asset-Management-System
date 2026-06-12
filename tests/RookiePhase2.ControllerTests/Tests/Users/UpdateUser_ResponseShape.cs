using RookiePhase2.Contracts.Requests.Users;
using RookiePhase2.Domain.Entities;

namespace RookiePhase2.ControllerTests.Tests.Users;

public class UpdateUser_ResponseShape : UsersControllerTestBase
{
    [Fact]
    public async Task UpdateUser_WhenServiceReturnsSuccess_ShouldReturnOk()
    {
        var request = BuildUpdateUserRequest();
        var user = BuildUserEntity();

        ServiceMock
            .Setup(x => x.UpdateUserAsync(SampleId, request))
            .ReturnsAsync(TResult<User>.Success(user));

        var result = await Sut.UpdateUser(SampleId, request);

        var okResult = Assert.IsType<OkObjectResult>(result);
        var response = Assert.IsType<ApiResponse<User?>>(okResult.Value);

        response.Success.Should().BeTrue();
        response.Message.Should().Be("Success");
        response.Data.Should().BeSameAs(user);
    }

    [Fact]
    public async Task UpdateUser_WhenServiceReturnsFailure_ShouldReturnBadRequest()
    {
        var request = BuildUpdateUserRequest();

        ServiceMock
            .Setup(x => x.UpdateUserAsync(SampleId, request))
            .ReturnsAsync(TResult<User>.Failure("User not found."));

        var result = await Sut.UpdateUser(SampleId, request);

        var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
        var response = Assert.IsType<ApiResponse<User>>(badRequestResult.Value);

        response.Success.Should().BeFalse();
        response.Message.Should().Be("User not found.");
        response.Data.Should().BeNull();
    }
}
