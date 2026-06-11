using RookiePhase2.Contracts.Requests.Assignments;
using RookiePhase2.Services.Common.Constants;

namespace RookiePhase2.ServiceTests.Tests.Assignments;

public class RespondAssignmentServiceTests : AssignmentServiceTestBase
{
    private static Assignment WfaAssignment(Guid userId) => new()
    {
        Id = SampleAssignmentId,
        AssignedToUserId = userId,
        State = AssignmentState.WaitingForAcceptance,
        Asset = new Asset { Id = SampleAssetId, State = AssetState.Assigned },
    };

    [Fact]
    public async Task RespondAssignmentAsync_WhenNotFound_ReturnsNotFound()
    {
        AssignmentRepoMock.Setup(r => r.GetAssignmentByIdAsync(SampleAssignmentId))
            .ReturnsAsync((Assignment?)null);

        var result = await Sut.RespondAssignmentAsync(
            SampleAssignmentId, SampleUserId, new RespondAssignmentRequest { Action = AssignmentResponseAction.Accept });

        result.IsSuccess.Should().BeFalse();
        result.ErrorCode.Should().Be(ErrorCodes.NOT_FOUND);
    }

    [Fact]
    public async Task RespondAssignmentAsync_WhenNotOwner_ReturnsNotFound()
    {
        AssignmentRepoMock.Setup(r => r.GetAssignmentByIdAsync(SampleAssignmentId))
            .ReturnsAsync(WfaAssignment(AdminUserId));

        var result = await Sut.RespondAssignmentAsync(
            SampleAssignmentId, SampleUserId, new RespondAssignmentRequest { Action = AssignmentResponseAction.Accept });

        result.IsSuccess.Should().BeFalse();
        result.ErrorCode.Should().Be(ErrorCodes.NOT_FOUND);
    }

    [Fact]
    public async Task RespondAssignmentAsync_WhenStateNotWFA_ReturnsBadRequest()
    {
        var assignment = WfaAssignment(SampleUserId);
        assignment.State = AssignmentState.Accepted;
        AssignmentRepoMock.Setup(r => r.GetAssignmentByIdAsync(SampleAssignmentId))
            .ReturnsAsync(assignment);

        var result = await Sut.RespondAssignmentAsync(
            SampleAssignmentId, SampleUserId, new RespondAssignmentRequest { Action = AssignmentResponseAction.Accept });

        result.IsSuccess.Should().BeFalse();
        result.ErrorCode.Should().Be(ErrorCodes.BAD_REQUEST);
    }

    [Fact]
    public async Task RespondAssignmentAsync_WhenAccept_SetsAcceptedState()
    {
        var assignment = WfaAssignment(SampleUserId);
        AssignmentRepoMock.Setup(r => r.GetAssignmentByIdAsync(SampleAssignmentId))
            .ReturnsAsync(assignment);

        var result = await Sut.RespondAssignmentAsync(
            SampleAssignmentId, SampleUserId, new RespondAssignmentRequest { Action = AssignmentResponseAction.Accept });

        result.IsSuccess.Should().BeTrue();
        assignment.State.Should().Be(AssignmentState.Accepted);
        assignment.Asset.State.Should().Be(AssetState.Assigned);
        AssetRepoMock.Verify(r => r.UpdateAsync(It.IsAny<Asset>()), Times.Never);
        AssignmentRepoMock.Verify(r => r.UpdateAsync(assignment), Times.Once);
        AssignmentRepoMock.Verify(r => r.SaveChangesAsync(), Times.Once);
    }

    [Fact]
    public async Task RespondAssignmentAsync_WhenDecline_SetsDeclinedAndReturnsAsset()
    {
        var assignment = WfaAssignment(SampleUserId);
        AssignmentRepoMock.Setup(r => r.GetAssignmentByIdAsync(SampleAssignmentId))
            .ReturnsAsync(assignment);

        var result = await Sut.RespondAssignmentAsync(
            SampleAssignmentId, SampleUserId, new RespondAssignmentRequest { Action = AssignmentResponseAction.Decline });

        result.IsSuccess.Should().BeTrue();
        assignment.State.Should().Be(AssignmentState.Declined);
        assignment.Asset.State.Should().Be(AssetState.Available);
        AssetRepoMock.Verify(r => r.UpdateAsync(assignment.Asset), Times.Once);
        AssignmentRepoMock.Verify(r => r.UpdateAsync(assignment), Times.Once);
        AssignmentRepoMock.Verify(r => r.SaveChangesAsync(), Times.Once);
    }
}
