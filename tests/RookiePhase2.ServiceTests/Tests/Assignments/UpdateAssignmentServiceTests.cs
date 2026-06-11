using RookiePhase2.Contracts.Requests.Assignments;
using RookiePhase2.Services.Common.Constants;

namespace RookiePhase2.ServiceTests.Tests.Assignments;

public class UpdateAssignmentServiceTests : AssignmentServiceTestBase
{
    // ──────────────────────────────────────────────────────────────────────────
    // Shared test data
    // ──────────────────────────────────────────────────────────────────────────

    // Distinct from SampleAssetId, AdminUserId, SampleUserId, SampleAssignmentId
    private static readonly Guid OldAssetId = Guid.Parse("00000000-0000-0000-0000-000000000050");

    private static UpdateAssignmentRequest ValidUpdateRequest() => new()
    {
        Id = SampleAssignmentId,
        AssetId = SampleAssetId,
        AssignedToUserId = SampleUserId,
        AssignedDate = DateTime.UtcNow.Date.AddDays(1),
        Note = "Updated note",
    };

    private static UpdateAssignmentRequest ValidUpdateRequestWith(
        Guid? id = null,
        Guid? assetId = null,
        Guid? assignedToUserId = null,
        DateTime? assignedDate = null,
        bool useDefaultDate = false,
        string? note = null)
    {
        var r = ValidUpdateRequest();
        if (id.HasValue) r.Id = id.Value;
        if (assetId.HasValue) r.AssetId = assetId.Value;
        if (assignedToUserId.HasValue) r.AssignedToUserId = assignedToUserId.Value;
        if (assignedDate.HasValue) r.AssignedDate = assignedDate.Value;
        if (useDefaultDate) r.AssignedDate = default;
        if (note != null) r.Note = note;
        return r;
    }

    /// <summary>
    /// Assignment whose current asset is OldAssetId (≠ SampleAssetId).
    /// Used for happy-path tests so the two GetAssetByIdAsync calls inside the
    /// service hit distinct mock setups:
    ///   1st call → SampleAssetId  (new asset from request — checked Available)
    ///   2nd call → OldAssetId     (old asset being released back to Available)
    /// </summary>
    private static Assignment WaitingAssignment(Guid? currentAssetId = null) => new()
    {
        Id = SampleAssignmentId,
        AssetId = currentAssetId ?? OldAssetId,
        AssignedToUserId = SampleUserId,
        AssignedByUserId = AdminUserId,
        AssignedDate = DateTime.UtcNow.Date.AddDays(1),
        State = AssignmentState.WaitingForAcceptance,
        Note = "Original note",
    };

    /// <summary>
    /// Full happy-path setup. The assignment holds OldAssetId; the request targets
    /// SampleAssetId — so both asset fetches resolve against distinct mock entries.
    /// </summary>
    private void SetupUpdateHappyPath(Assignment? assignment = null)
    {
        assignment ??= WaitingAssignment();

        AssignmentRepoMock
            .Setup(r => r.GetAssignmentByIdAsync(SampleAssignmentId))
            .ReturnsAsync(assignment);

        // New asset (request.AssetId) — must be Available
        AssetRepoMock
            .Setup(r => r.GetAssetByIdAsync(SampleAssetId))
            .ReturnsAsync(ExistingAsset());                  // Id = SampleAssetId, Available

        // Old asset (assignment.AssetId before update) — released back to Available
        AssetRepoMock
            .Setup(r => r.GetAssetByIdAsync(OldAssetId))
            .ReturnsAsync(ExistingAsset(OldAssetId));        // Id = OldAssetId, Available

        UserRepoMock
            .Setup(r => r.GetUserByIdAsync(SampleUserId))
            .ReturnsAsync(ExistingUser());
    }

    // ══════════════════════════════════════════════════════════════════════════
    // 1. Validation failures (FluentValidation)
    // ══════════════════════════════════════════════════════════════════════════

    [Fact]
    public async Task UpdateAssignment_IdEmpty_ReturnsFailure()
    {
        var result = await Sut.UpdateAssignmentAsync(ValidUpdateRequestWith(id: Guid.Empty));

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("Id");
    }

    [Fact]
    public async Task UpdateAssignment_AssetIdEmpty_ReturnsFailure()
    {
        var result = await Sut.UpdateAssignmentAsync(ValidUpdateRequestWith(assetId: Guid.Empty));

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("Asset");
    }

    [Fact]
    public async Task UpdateAssignment_AssignedToUserIdEmpty_ReturnsFailure()
    {
        var result = await Sut.UpdateAssignmentAsync(ValidUpdateRequestWith(assignedToUserId: Guid.Empty));

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("Assigned User");
    }

    [Fact]
    public async Task UpdateAssignment_AssignedDateIsDefault_ReturnsFailure()
    {
        var result = await Sut.UpdateAssignmentAsync(ValidUpdateRequestWith(useDefaultDate: true));

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("Assigned Date");
    }

    [Fact]
    public async Task UpdateAssignment_AssignedDateInPast_ReturnsFailure()
    {
        var result = await Sut.UpdateAssignmentAsync(
            ValidUpdateRequestWith(assignedDate: DateTime.UtcNow.Date.AddDays(-1)));

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("Assigned Date");
    }

    [Fact]
    public async Task UpdateAssignment_NoteEmpty_ReturnsFailure()
    {
        var result = await Sut.UpdateAssignmentAsync(ValidUpdateRequestWith(note: ""));

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("Note");
    }

    [Fact]
    public async Task UpdateAssignment_NoteTooShort_ReturnsFailure()
    {
        var result = await Sut.UpdateAssignmentAsync(ValidUpdateRequestWith(note: "x"));

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("Note");
    }

    [Fact]
    public async Task UpdateAssignment_NoteTooLong_ReturnsFailure()
    {
        var result = await Sut.UpdateAssignmentAsync(ValidUpdateRequestWith(note: new string('a', 501)));

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("Note");
    }

    [Fact]
    public async Task UpdateAssignment_ValidationFails_NoRepoCallsMade()
    {
        await Sut.UpdateAssignmentAsync(ValidUpdateRequestWith(id: Guid.Empty));

        AssignmentRepoMock.Verify(r => r.GetAssignmentByIdAsync(It.IsAny<Guid>()), Times.Never);
        AssignmentRepoMock.Verify(r => r.UpdateAsync(It.IsAny<Assignment>()), Times.Never);
        AssetRepoMock.Verify(r => r.GetAssetByIdAsync(It.IsAny<Guid>()), Times.Never);
    }

    // ══════════════════════════════════════════════════════════════════════════
    // 2. Assignment lookup failures
    // ══════════════════════════════════════════════════════════════════════════

    [Fact]
    public async Task UpdateAssignment_AssignmentNotFound_ReturnsNotFound()
    {
        AssignmentRepoMock
            .Setup(r => r.GetAssignmentByIdAsync(SampleAssignmentId))
            .ReturnsAsync((Assignment?)null);

        var result = await Sut.UpdateAssignmentAsync(ValidUpdateRequest());

        result.IsSuccess.Should().BeFalse();
        result.ErrorCode.Should().Be(ErrorCodes.NOT_FOUND);
    }

    [Fact]
    public async Task UpdateAssignment_AssignmentNotFound_DoesNotCheckAssetOrUserOrSave()
    {
        AssignmentRepoMock
            .Setup(r => r.GetAssignmentByIdAsync(SampleAssignmentId))
            .ReturnsAsync((Assignment?)null);

        await Sut.UpdateAssignmentAsync(ValidUpdateRequest());

        AssetRepoMock.Verify(r => r.GetAssetByIdAsync(It.IsAny<Guid>()), Times.Never);
        UserRepoMock.Verify(r => r.GetUserByIdAsync(It.IsAny<Guid>()), Times.Never);
        AssignmentRepoMock.Verify(r => r.UpdateAsync(It.IsAny<Assignment>()), Times.Never);
        AssignmentRepoMock.Verify(r => r.SaveChangesAsync(), Times.Never);
    }

    [Theory]
    [InlineData(AssignmentState.Accepted)]
    [InlineData(AssignmentState.Declined)]
    public async Task UpdateAssignment_AssignmentNotWaiting_ReturnsBadRequest(AssignmentState state)
    {
        var assignment = WaitingAssignment();
        assignment.State = state;

        AssignmentRepoMock
            .Setup(r => r.GetAssignmentByIdAsync(SampleAssignmentId))
            .ReturnsAsync(assignment);

        var result = await Sut.UpdateAssignmentAsync(ValidUpdateRequest());

        result.IsSuccess.Should().BeFalse();
        result.ErrorCode.Should().Be(ErrorCodes.BAD_REQUEST);
    }

    [Fact]
    public async Task UpdateAssignment_AssignmentNotWaiting_DoesNotCheckAssetOrUserOrSave()
    {
        var assignment = WaitingAssignment();
        assignment.State = AssignmentState.Accepted;

        AssignmentRepoMock
            .Setup(r => r.GetAssignmentByIdAsync(SampleAssignmentId))
            .ReturnsAsync(assignment);

        await Sut.UpdateAssignmentAsync(ValidUpdateRequest());

        AssetRepoMock.Verify(r => r.GetAssetByIdAsync(It.IsAny<Guid>()), Times.Never);
        UserRepoMock.Verify(r => r.GetUserByIdAsync(It.IsAny<Guid>()), Times.Never);
        AssignmentRepoMock.Verify(r => r.UpdateAsync(It.IsAny<Assignment>()), Times.Never);
        AssignmentRepoMock.Verify(r => r.SaveChangesAsync(), Times.Never);
    }

    // ══════════════════════════════════════════════════════════════════════════
    // 3. Asset lookup failures
    // ══════════════════════════════════════════════════════════════════════════

    [Fact]
    public async Task UpdateAssignment_AssetNotFound_ReturnsNotFound()
    {
        AssignmentRepoMock
            .Setup(r => r.GetAssignmentByIdAsync(SampleAssignmentId))
            .ReturnsAsync(WaitingAssignment());

        AssetRepoMock
            .Setup(r => r.GetAssetByIdAsync(SampleAssetId))
            .ReturnsAsync((Asset?)null);

        var result = await Sut.UpdateAssignmentAsync(ValidUpdateRequest());

        result.IsSuccess.Should().BeFalse();
        result.ErrorCode.Should().Be(ErrorCodes.NOT_FOUND);
        result.Error.Should().Contain("Asset");
    }

    [Fact]
    public async Task UpdateAssignment_AssetNotFound_DoesNotCheckUserOrSave()
    {
        AssignmentRepoMock
            .Setup(r => r.GetAssignmentByIdAsync(SampleAssignmentId))
            .ReturnsAsync(WaitingAssignment());

        AssetRepoMock
            .Setup(r => r.GetAssetByIdAsync(SampleAssetId))
            .ReturnsAsync((Asset?)null);

        await Sut.UpdateAssignmentAsync(ValidUpdateRequest());

        UserRepoMock.Verify(r => r.GetUserByIdAsync(It.IsAny<Guid>()), Times.Never);
        AssignmentRepoMock.Verify(r => r.UpdateAsync(It.IsAny<Assignment>()), Times.Never);
        AssignmentRepoMock.Verify(r => r.SaveChangesAsync(), Times.Never);
    }

    [Theory]
    [InlineData(AssetState.Assigned)]
    [InlineData(AssetState.NotAvailable)]
    [InlineData(AssetState.WaitingForRecycling)]
    [InlineData(AssetState.Recycled)]
    public async Task UpdateAssignment_AssetNotAvailable_ReturnsBadRequest(AssetState state)
    {
        AssignmentRepoMock
            .Setup(r => r.GetAssignmentByIdAsync(SampleAssignmentId))
            .ReturnsAsync(WaitingAssignment());

        AssetRepoMock
            .Setup(r => r.GetAssetByIdAsync(SampleAssetId))
            .ReturnsAsync(ExistingAsset(state));

        var result = await Sut.UpdateAssignmentAsync(ValidUpdateRequest());

        result.IsSuccess.Should().BeFalse();
        result.ErrorCode.Should().Be(ErrorCodes.BAD_REQUEST);
    }

    [Fact]
    public async Task UpdateAssignment_AssetNotAvailable_DoesNotCheckUserOrSave()
    {
        AssignmentRepoMock
            .Setup(r => r.GetAssignmentByIdAsync(SampleAssignmentId))
            .ReturnsAsync(WaitingAssignment());

        AssetRepoMock
            .Setup(r => r.GetAssetByIdAsync(SampleAssetId))
            .ReturnsAsync(ExistingAsset(AssetState.Assigned));

        await Sut.UpdateAssignmentAsync(ValidUpdateRequest());

        UserRepoMock.Verify(r => r.GetUserByIdAsync(It.IsAny<Guid>()), Times.Never);
        AssignmentRepoMock.Verify(r => r.UpdateAsync(It.IsAny<Assignment>()), Times.Never);
        AssignmentRepoMock.Verify(r => r.SaveChangesAsync(), Times.Never);
    }

    // ══════════════════════════════════════════════════════════════════════════
    // 4. Assigned-to user lookup failures
    // ══════════════════════════════════════════════════════════════════════════

    [Fact]
    public async Task UpdateAssignment_AssignedUserNotFound_ReturnsNotFound()
    {
        AssignmentRepoMock
            .Setup(r => r.GetAssignmentByIdAsync(SampleAssignmentId))
            .ReturnsAsync(WaitingAssignment());

        AssetRepoMock
            .Setup(r => r.GetAssetByIdAsync(SampleAssetId))
            .ReturnsAsync(ExistingAsset());

        UserRepoMock
            .Setup(r => r.GetUserByIdAsync(SampleUserId))
            .ReturnsAsync((User?)null);

        var result = await Sut.UpdateAssignmentAsync(ValidUpdateRequest());

        result.IsSuccess.Should().BeFalse();
        result.ErrorCode.Should().Be(ErrorCodes.NOT_FOUND);
        result.Error.Should().Contain("User");
    }

    [Fact]
    public async Task UpdateAssignment_AssignedUserNotFound_DoesNotSave()
    {
        AssignmentRepoMock
            .Setup(r => r.GetAssignmentByIdAsync(SampleAssignmentId))
            .ReturnsAsync(WaitingAssignment());

        AssetRepoMock
            .Setup(r => r.GetAssetByIdAsync(SampleAssetId))
            .ReturnsAsync(ExistingAsset());

        UserRepoMock
            .Setup(r => r.GetUserByIdAsync(SampleUserId))
            .ReturnsAsync((User?)null);

        await Sut.UpdateAssignmentAsync(ValidUpdateRequest());

        AssignmentRepoMock.Verify(r => r.UpdateAsync(It.IsAny<Assignment>()), Times.Never);
        AssignmentRepoMock.Verify(r => r.SaveChangesAsync(), Times.Never);
        AssetRepoMock.Verify(r => r.UpdateAsync(It.IsAny<Asset>()), Times.Never);
    }

    // ══════════════════════════════════════════════════════════════════════════
    // 5. Happy path
    // ══════════════════════════════════════════════════════════════════════════

    [Fact]
    public async Task UpdateAssignment_ValidRequest_ReturnsSuccess()
    {
        SetupUpdateHappyPath();

        var result = await Sut.UpdateAssignmentAsync(ValidUpdateRequest());

        result.IsSuccess.Should().BeTrue();
    }

    [Fact]
    public async Task UpdateAssignment_ValidRequest_CallsUpdateAndSaveChanges()
    {
        SetupUpdateHappyPath();

        await Sut.UpdateAssignmentAsync(ValidUpdateRequest());

        AssignmentRepoMock.Verify(r => r.UpdateAsync(It.IsAny<Assignment>()), Times.Once);
        AssignmentRepoMock.Verify(r => r.SaveChangesAsync(), Times.Once);
    }

    [Fact]
    public async Task UpdateAssignment_ValidRequest_PersistsAllFields()
    {
        var newAssetId = Guid.Parse("00000000-0000-0000-0000-000000000020");
        var newUserId = Guid.Parse("00000000-0000-0000-0000-000000000021");
        var newDate = DateTime.UtcNow.Date.AddDays(5);
        const string newNote = "Completely updated note";

        var captured = WaitingAssignment();          // AssetId = OldAssetId
        SetupUpdateHappyPath(captured);

        // Additional setup for the new asset/user the request points to
        AssetRepoMock
            .Setup(r => r.GetAssetByIdAsync(newAssetId))
            .ReturnsAsync(ExistingAsset(newAssetId));

        UserRepoMock
            .Setup(r => r.GetUserByIdAsync(newUserId))
            .ReturnsAsync(ExistingUser(newUserId));

        await Sut.UpdateAssignmentAsync(ValidUpdateRequestWith(
            assetId: newAssetId,
            assignedToUserId: newUserId,
            assignedDate: newDate,
            note: newNote));

        captured.AssetId.Should().Be(newAssetId);
        captured.AssignedToUserId.Should().Be(newUserId);
        captured.AssignedDate.Should().Be(newDate);
        captured.Note.Should().Be(newNote);
        captured.AssignedByUserId.Should().Be(AdminUserId);
    }

    [Fact]
    public async Task UpdateAssignment_ValidRequest_SetsNewAssetAssignedAndReleasesOldAsset()
    {
        var oldAsset = ExistingAsset(OldAssetId);
        var newAsset = ExistingAsset();               // Id = SampleAssetId

        AssignmentRepoMock
            .Setup(r => r.GetAssignmentByIdAsync(SampleAssignmentId))
            .ReturnsAsync(WaitingAssignment());        // AssetId = OldAssetId

        AssetRepoMock
            .Setup(r => r.GetAssetByIdAsync(SampleAssetId))
            .ReturnsAsync(newAsset);

        AssetRepoMock
            .Setup(r => r.GetAssetByIdAsync(OldAssetId))
            .ReturnsAsync(oldAsset);

        UserRepoMock
            .Setup(r => r.GetUserByIdAsync(SampleUserId))
            .ReturnsAsync(ExistingUser());

        await Sut.UpdateAssignmentAsync(ValidUpdateRequest());

        newAsset.State.Should().Be(AssetState.Assigned);
        oldAsset.State.Should().Be(AssetState.Available);
    }

    [Fact]
    public async Task UpdateAssignment_ValidRequest_UpdatesBothAssetsAndSaves()
    {
        AssignmentRepoMock
            .Setup(r => r.GetAssignmentByIdAsync(SampleAssignmentId))
            .ReturnsAsync(WaitingAssignment());        // AssetId = OldAssetId

        AssetRepoMock
            .Setup(r => r.GetAssetByIdAsync(SampleAssetId))
            .ReturnsAsync(ExistingAsset());

        AssetRepoMock
            .Setup(r => r.GetAssetByIdAsync(OldAssetId))
            .ReturnsAsync(ExistingAsset(OldAssetId));

        UserRepoMock
            .Setup(r => r.GetUserByIdAsync(SampleUserId))
            .ReturnsAsync(ExistingUser());

        await Sut.UpdateAssignmentAsync(ValidUpdateRequest());

        // Once for newAsset, once for oldAsset
        AssetRepoMock.Verify(r => r.UpdateAsync(It.IsAny<Asset>()), Times.Exactly(2));
        AssetRepoMock.Verify(r => r.SaveChangesAsync(), Times.Once);
    }
}