namespace RookiePhase2.ControllerTests.Tests.Assignments;

public class DeleteAssignmentControllerTests : AssignmentControllerTestBase
{
    [Fact]
    public async Task DeleteAssignment_WhenSuccess_ReturnsOk()
    {
        ServiceMock.Setup(x => x.DeleteAssignmentAsync(SampleId))
            .ReturnsAsync(TResult.Success());

        var result = await Sut.DeleteAssignment(SampleId, CancellationToken.None);

        var ok = Assert.IsType<OkObjectResult>(result);
        var response = Assert.IsType<ApiResponse<object>>(ok.Value);
        Assert.True(response.Success);
        Assert.Equal("Success", response.Message);
        ServiceMock.Verify(x => x.DeleteAssignmentAsync(SampleId), Times.Once);
    }

    [Fact]
    public async Task DeleteAssignment_WhenNotFound_ReturnsNotFound()
    {
        ServiceMock.Setup(x => x.DeleteAssignmentAsync(SampleId))
            .ReturnsAsync(TResult.Failure("Assignment Not Found.", ErrorCodes.NOT_FOUND));

        var result = await Sut.DeleteAssignment(SampleId, CancellationToken.None);

        var notFound = Assert.IsType<NotFoundObjectResult>(result);
        var response = Assert.IsType<ApiResponse<object>>(notFound.Value);
        Assert.False(response.Success);
        Assert.Equal("NOT_FOUND", response.ErrorCode);
        ServiceMock.Verify(x => x.DeleteAssignmentAsync(SampleId), Times.Once);
    }

    [Fact]
    public async Task DeleteAssignment_WhenBadRequest_ReturnsBadRequest()
    {
        ServiceMock.Setup(x => x.DeleteAssignmentAsync(SampleId))
            .ReturnsAsync(TResult.Failure(
                "Only assignments in 'Waiting for Acceptance' state can be deleted.",
                ErrorCodes.BAD_REQUEST));

        var result = await Sut.DeleteAssignment(SampleId, CancellationToken.None);

        var bad = Assert.IsType<BadRequestObjectResult>(result);
        var response = Assert.IsType<ApiResponse<object>>(bad.Value);
        Assert.False(response.Success);
        Assert.Equal("BAD_REQUEST", response.ErrorCode);
        ServiceMock.Verify(x => x.DeleteAssignmentAsync(SampleId), Times.Once);
    }
}
