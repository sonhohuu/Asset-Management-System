using RookiePhase2.Services.Common.Constants;

namespace RookiePhase2.ServiceTests.Tests.Assignments;

public class DeleteAssignmentServiceTests : AssignmentServiceTestBase
{
    private static Assignment WfaAssignment() => new()
    {
        Id = SampleAssignmentId,
        State = AssignmentState.WaitingForAcceptance,
        Asset = new Asset { Id = SampleAssetId, State = AssetState.Assigned },
    };

    [Fact]
    public async Task DeleteAssignmentAsync_WhenAssignmentNotFound_ReturnsNotFound()
    {
        AssignmentRepoMock.Setup(r => r.GetAssignmentByIdAsync(SampleAssignmentId))
            .ReturnsAsync((Assignment?)null);

        var result = await Sut.DeleteAssignmentAsync(SampleAssignmentId);

        result.IsSuccess.Should().BeFalse();
        result.ErrorCode.Should().Be(ErrorCodes.NOT_FOUND);
        AssignmentRepoMock.Verify(r => r.DeleteAsync(It.IsAny<Assignment>()), Times.Never);
        AssignmentRepoMock.Verify(r => r.SaveChangesAsync(), Times.Never);
    }

    [Theory]
    [InlineData(AssignmentState.Accepted)]
    [InlineData(AssignmentState.Declined)]
    [InlineData(AssignmentState.WaitingForReturning)]
    [InlineData(AssignmentState.Returned)]
    public async Task DeleteAssignmentAsync_WhenStateIsNotWaitingForAcceptance_ReturnsBadRequest(
        AssignmentState state)
    {
        var assignment = WfaAssignment();
        assignment.State = state;
        AssignmentRepoMock.Setup(r => r.GetAssignmentByIdAsync(SampleAssignmentId))
            .ReturnsAsync(assignment);

        var result = await Sut.DeleteAssignmentAsync(SampleAssignmentId);

        result.IsSuccess.Should().BeFalse();
        result.ErrorCode.Should().Be(ErrorCodes.BAD_REQUEST);
        AssignmentRepoMock.Verify(r => r.DeleteAsync(It.IsAny<Assignment>()), Times.Never);
        AssignmentRepoMock.Verify(r => r.SaveChangesAsync(), Times.Never);
    }

    [Fact]
    public async Task DeleteAssignmentAsync_WhenStateIsWaitingForAcceptance_DeletesAndReturnsSuccess()
    {
        var assignment = WfaAssignment();
        AssignmentRepoMock.Setup(r => r.GetAssignmentByIdAsync(SampleAssignmentId))
            .ReturnsAsync(assignment);
        AssetRepoMock.Setup(r => r.UpdateAsync(assignment.Asset)).Returns(Task.CompletedTask);
        AssignmentRepoMock.Setup(r => r.DeleteAsync(assignment)).Returns(Task.CompletedTask);
        AssignmentRepoMock.Setup(r => r.SaveChangesAsync()).Returns(Task.CompletedTask);

        var result = await Sut.DeleteAssignmentAsync(SampleAssignmentId);

        result.IsSuccess.Should().BeTrue();
        assignment.Asset.State.Should().Be(AssetState.Available);
        AssetRepoMock.Verify(r => r.UpdateAsync(assignment.Asset), Times.Once);
        AssignmentRepoMock.Verify(r => r.DeleteAsync(assignment), Times.Once);
        AssignmentRepoMock.Verify(r => r.SaveChangesAsync(), Times.Once);
    }
}
