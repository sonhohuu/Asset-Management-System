using RookiePhase2.Contracts.Requests.Users;
using RookiePhase2.Contracts.Responses.Users;

namespace RookiePhase2.ControllerTests.Tests.Users;

public class GetUserPage_ResponseShape : UsersControllerTestBase
{
    [Fact]
    public async Task GetUserPage_WhenServiceReturnsSuccess_ShouldReturnOk()
    {
        var request = BuildGetUserPageLookupRequest();
        var pageLookup = BuildUserPageLookupResponse();

        ServiceMock
            .Setup(x => x.GetUserPageAsync(SampleId, request))
            .ReturnsAsync(TResult<UserPageLookupResponse>.Success(pageLookup));

        var result = await Sut.GetUserPage(SampleId, request);

        var okResult = Assert.IsType<OkObjectResult>(result);
        var response = Assert.IsType<ApiResponse<UserPageLookupResponse?>>(okResult.Value);

        response.Success.Should().BeTrue();
        response.Message.Should().Be("Success");
        response.Data.Should().BeEquivalentTo(pageLookup);

        ServiceMock.Verify(x => x.GetUserPageAsync(SampleId, request), Times.Once);
    }

    [Fact]
    public async Task GetUserPage_WhenServiceReturnsNotFound_ShouldReturnNotFound()
    {
        var request = BuildGetUserPageLookupRequest();

        ServiceMock
            .Setup(x => x.GetUserPageAsync(SampleId, request))
            .ReturnsAsync(TResult<UserPageLookupResponse>.Failure("User not found.", ErrorCodes.NOT_FOUND));

        var result = await Sut.GetUserPage(SampleId, request);

        var notFoundResult = Assert.IsType<NotFoundObjectResult>(result);
        var response = Assert.IsType<ApiResponse<UserPageLookupResponse>>(notFoundResult.Value);

        response.Success.Should().BeFalse();
        response.Message.Should().Be("User not found.");
        response.ErrorCode.Should().Be(ErrorCodes.NOT_FOUND.ToString());
    }
}
