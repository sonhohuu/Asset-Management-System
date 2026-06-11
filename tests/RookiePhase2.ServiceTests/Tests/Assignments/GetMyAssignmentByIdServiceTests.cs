using RookiePhase2.Services.Common.Constants;

namespace RookiePhase2.ServiceTests.Tests.Assignments;

public class GetMyAssignmentByIdServiceTests : AssignmentServiceTestBase
{
    private static Assignment AssignmentOwnedBy(Guid userId) => new()
    {
        Id = SampleAssignmentId,
        AssignedToUserId = userId,
        Asset = new Asset
        {
            AssetCode = "LA000001",
            AssetName = "Laptop Dell XPS",
            Specification = "Core i7, 16GB RAM",
        },
        AssignedToUser = new User { Username = "johndoe" },
        AssignedByUser = new User { Username = "adminuser" },
        AssignedDate = new DateTime(2026, 1, 10),
        State = AssignmentState.WaitingForAcceptance,
        Note = "Handle with care",
    };

    [Fact]
    public async Task GetMyAssignmentByIdAsync_WhenAssignmentNotFound_ReturnsNotFound()
    {
        // Arrange
        AssignmentRepoMock.Setup(r => r.GetAssignmentByIdAsync(SampleAssignmentId))
            .ReturnsAsync((Assignment?)null);

        // Act
        var result = await Sut.GetMyAssignmentByIdAsync(SampleAssignmentId, SampleUserId);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorCode.Should().Be(ErrorCodes.NOT_FOUND);
        result.Error.Should().Contain("Assignment");
    }

    [Fact]
    public async Task GetMyAssignmentByIdAsync_WhenNotOwner_ReturnsNotFound()
    {
        // Arrange
        var assignment = AssignmentOwnedBy(AdminUserId); // different from SampleUserId
        AssignmentRepoMock.Setup(r => r.GetAssignmentByIdAsync(SampleAssignmentId))
            .ReturnsAsync(assignment);

        // Act
        var result = await Sut.GetMyAssignmentByIdAsync(SampleAssignmentId, SampleUserId);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorCode.Should().Be(ErrorCodes.NOT_FOUND);
    }

    [Fact]
    public async Task GetMyAssignmentByIdAsync_WhenOwner_ReturnsMappedResponse()
    {
        // Arrange
        var assignment = AssignmentOwnedBy(SampleUserId);
        AssignmentRepoMock.Setup(r => r.GetAssignmentByIdAsync(SampleAssignmentId))
            .ReturnsAsync(assignment);

        // Act
        var result = await Sut.GetMyAssignmentByIdAsync(SampleAssignmentId, SampleUserId);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Data.Id.Should().Be(assignment.Id);
        result.Data.AssetCode.Should().Be(assignment.Asset.AssetCode);
        result.Data.AssetName.Should().Be(assignment.Asset.AssetName);
        result.Data.Specification.Should().Be(assignment.Asset.Specification);
        result.Data.AssignedTo.Should().Be(assignment.AssignedToUser.Username);
        result.Data.AssignedBy.Should().Be(assignment.AssignedByUser.Username);
        result.Data.AssignedDate.Should().Be(DateOnly.FromDateTime(assignment.AssignedDate));
        result.Data.State.Should().Be((int)assignment.State);
        result.Data.Note.Should().Be(assignment.Note);
    }
}
