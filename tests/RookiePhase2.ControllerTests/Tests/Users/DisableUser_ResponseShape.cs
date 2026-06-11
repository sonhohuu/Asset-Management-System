namespace RookiePhase2.ControllerTests.Tests.Users;

public class DisableUser_ResponseShape : UsersControllerTestBase
{
    [Fact]
    public async Task DisableUser_WhenServiceReturnsSuccess_ShouldReturnOk()
    {
        ServiceMock
            .Setup(x => x.DisableUser(SampleId))
            .ReturnsAsync(TResult.Success());

        var result = await Sut.DisableUser(SampleId, CancellationToken.None);

        var okResult = Assert.IsType<OkObjectResult>(result);
        var response = Assert.IsType<ApiResponse<object>>(okResult.Value);

        response.Success.Should().BeTrue();
        response.Message.Should().Be("Operation completed successfully");
        response.Data.Should().BeNull();
    }

    [Fact]
    public async Task DisableUser_WhenServiceReturnsFailure_ShouldReturnBadRequest()
    {
        ServiceMock
            .Setup(x => x.DisableUser(SampleId))
            .ReturnsAsync(TResult.Failure("User can't disable yourself", ErrorCodes.BAD_REQUEST));

        var result = await Sut.DisableUser(SampleId, CancellationToken.None);

        var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
        var response = Assert.IsType<ApiResponse<object>>(badRequestResult.Value);

        response.Success.Should().BeFalse();
        response.Message.Should().Be("User can't disable yourself");
        response.ErrorCode.Should().Be(ErrorCodes.BAD_REQUEST.ToString());
    }
}
