namespace RookiePhase2.ControllerTests.Tests.Assignments;

public class GetAssignmentByIdControllerTests : AssignmentControllerTestBase
{
    [Fact]
    public async Task GetAssignmentById_WhenSuccess_ReturnsOk()
    {
        // Arrange
        var detail = BuildAssignmentDetailResponse();
        ServiceMock
            .Setup(x => x.GetAssignmentByIdAsync(SampleId))
            .ReturnsAsync(TResult<AssignmentDetailResponse>.Success(detail));

        // Act
        var result = await Sut.GetAssignmentById(SampleId);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var response = Assert.IsType<ApiResponse<AssignmentDetailResponse?>>(okResult.Value);
        Assert.True(response.Success);
        Assert.Same(detail, response.Data);

        ServiceMock.Verify(x => x.GetAssignmentByIdAsync(SampleId), Times.Once);
    }

    [Fact]
    public async Task GetAssignmentById_WhenNotFound_ReturnsNotFound()
    {
        // Arrange
        ServiceMock
            .Setup(x => x.GetAssignmentByIdAsync(SampleId))
            .ReturnsAsync(TResult<AssignmentDetailResponse>.Failure("Assignment not found.", ErrorCodes.NOT_FOUND));

        // Act
        var result = await Sut.GetAssignmentById(SampleId);

        // Assert
        var notFoundResult = Assert.IsType<NotFoundObjectResult>(result);
        var response = Assert.IsType<ApiResponse<AssignmentDetailResponse>>(notFoundResult.Value);
        Assert.False(response.Success);
        Assert.Equal(ErrorCodes.NOT_FOUND.ToString(), response.ErrorCode);

        ServiceMock.Verify(x => x.GetAssignmentByIdAsync(SampleId), Times.Once);
    }
}
