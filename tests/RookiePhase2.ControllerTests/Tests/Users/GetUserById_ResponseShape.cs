using RookiePhase2.Contracts.Responses.Users;

namespace RookiePhase2.ControllerTests.Tests.Users;

public class GetUserById_ResponseShape : UsersControllerTestBase
{
    [Fact]
    public async Task GetUserById_WhenServiceReturnsSuccess_ShouldReturnOk()
    {
        var userDetail = BuildUserDetailResponse();

        ServiceMock
            .Setup(x => x.GetUserDetailAsync(SampleId))
            .ReturnsAsync(TResult<GetUserDetailResponse>.Success(userDetail));

        var result = await Sut.GetUserById(SampleId, CancellationToken.None);

        var okResult = Assert.IsType<OkObjectResult>(result);
        var response = Assert.IsType<ApiResponse<GetUserDetailResponse?>>(okResult.Value);

        response.Success.Should().BeTrue();
        response.Message.Should().Be("Success");
        response.Data.Should().BeEquivalentTo(userDetail);
    }

    [Fact]
    public async Task GetUserById_WhenServiceReturnsNotFound_ShouldReturnNotFound()
    {
        ServiceMock
            .Setup(x => x.GetUserDetailAsync(SampleId))
            .ReturnsAsync(TResult<GetUserDetailResponse>.Failure("User not found.", ErrorCodes.NOT_FOUND));

        var result = await Sut.GetUserById(SampleId, CancellationToken.None);

        var notFoundResult = Assert.IsType<NotFoundObjectResult>(result);
        var response = Assert.IsType<ApiResponse<GetUserDetailResponse>>(notFoundResult.Value);

        response.Success.Should().BeFalse();
        response.Message.Should().Be("User not found.");
        response.ErrorCode.Should().Be(ErrorCodes.NOT_FOUND.ToString());
    }
}
