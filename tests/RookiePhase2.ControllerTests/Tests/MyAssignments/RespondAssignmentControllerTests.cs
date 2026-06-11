using RookiePhase2.Contracts.Requests.Assignments;
using RookiePhase2.Repositories.Interface;
using RookiePhase2.Services.Common.Constants;

namespace RookiePhase2.ControllerTests.Tests.MyAssignments;

public class RespondAssignmentControllerTests
{
    private readonly Mock<IAssignmentService> _serviceMock = new();
    private readonly Mock<ICurrentUserService> _currentUserMock = new();
    private readonly MyAssignmentController _sut;

    private static readonly Guid SampleId =
        Guid.Parse("00000000-0000-0000-0000-000000000099");

    private static readonly Guid SampleUserId =
        Guid.Parse("00000000-0000-0000-0000-000000000001");

    private static readonly RespondAssignmentRequest AcceptRequest =
        new() { Action = AssignmentResponseAction.Accept };

    public RespondAssignmentControllerTests()
    {
        _sut = new MyAssignmentController(_serviceMock.Object, _currentUserMock.Object);
    }

    [Fact]
    public async Task RespondAssignment_WhenSuccess_ReturnsOk()
    {
        _currentUserMock.Setup(x => x.UserId).Returns(SampleUserId);
        _serviceMock.Setup(s => s.RespondAssignmentAsync(SampleId, SampleUserId, AcceptRequest))
            .ReturnsAsync(TResult.Success());

        var result = await _sut.RespondAssignment(SampleId, AcceptRequest);

        var ok = Assert.IsType<OkObjectResult>(result);
        var response = Assert.IsType<ApiResponse<object>>(ok.Value);
        Assert.True(response.Success);

        _serviceMock.Verify(s => s.RespondAssignmentAsync(SampleId, SampleUserId, AcceptRequest), Times.Once);
    }

    [Fact]
    public async Task RespondAssignment_WhenNoUserId_ReturnsUnauthorized()
    {
        _currentUserMock.Setup(x => x.UserId).Returns((Guid?)null);

        var result = await _sut.RespondAssignment(SampleId, AcceptRequest);

        Assert.IsType<UnauthorizedResult>(result);
        _serviceMock.Verify(s => s.RespondAssignmentAsync(It.IsAny<Guid>(), It.IsAny<Guid>(), It.IsAny<RespondAssignmentRequest>()), Times.Never);
    }

    [Fact]
    public async Task RespondAssignment_WhenNotFound_ReturnsNotFound()
    {
        _currentUserMock.Setup(x => x.UserId).Returns(SampleUserId);
        _serviceMock.Setup(s => s.RespondAssignmentAsync(SampleId, SampleUserId, AcceptRequest))
            .ReturnsAsync(TResult.Failure("Assignment not found.", ErrorCodes.NOT_FOUND));

        var result = await _sut.RespondAssignment(SampleId, AcceptRequest);

        var notFound = Assert.IsType<NotFoundObjectResult>(result);
        var response = Assert.IsType<ApiResponse<object>>(notFound.Value);
        Assert.False(response.Success);
    }

    [Fact]
    public async Task RespondAssignment_WhenBadRequest_ReturnsBadRequest()
    {
        _currentUserMock.Setup(x => x.UserId).Returns(SampleUserId);
        _serviceMock.Setup(s => s.RespondAssignmentAsync(SampleId, SampleUserId, AcceptRequest))
            .ReturnsAsync(TResult.Failure("Only 'Waiting for Acceptance' assignments can be responded to.", ErrorCodes.BAD_REQUEST));

        var result = await _sut.RespondAssignment(SampleId, AcceptRequest);

        var badRequest = Assert.IsType<BadRequestObjectResult>(result);
        var response = Assert.IsType<ApiResponse<object>>(badRequest.Value);
        Assert.False(response.Success);
    }
}
