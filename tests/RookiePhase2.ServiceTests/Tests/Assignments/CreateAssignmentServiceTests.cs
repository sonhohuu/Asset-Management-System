using RookiePhase2.Services.Common.Constants;

namespace RookiePhase2.ServiceTests.Tests.Assignments;

public class CreateAssignmentServiceTests : AssignmentServiceTestBase
{
    // ══════════════════════════════════════════════════════════════════════════
    // 1. Happy path
    // ══════════════════════════════════════════════════════════════════════════

    [Fact]
    public async Task CreateAssignment_ValidRequest_ReturnsSuccess()
    {
        SetupCreateHappyPath();

        var result = await Sut.CreateAssignmentAsync(ValidCreateRequest());

        result.IsSuccess.Should().BeTrue();
    }

    [Fact]
    public async Task CreateAssignment_ValidRequest_InsertsAssignmentAndSaves()
    {
        SetupCreateHappyPath();

        await Sut.CreateAssignmentAsync(ValidCreateRequest());

        AssignmentRepoMock.Verify(r => r.InsertAsync(It.IsAny<Assignment>()), Times.Once);
        AssignmentRepoMock.Verify(r => r.SaveChangesAsync(), Times.Once);
    }

    [Fact]
    public async Task CreateAssignment_ValidRequest_MapsFieldsCorrectly()
    {
        var request = ValidCreateRequest();
        SetupCreateHappyPath();

        Assignment? captured = null;
        AssignmentRepoMock.Setup(r => r.InsertAsync(It.IsAny<Assignment>()))
                          .Callback<Assignment>(a => captured = a);

        await Sut.CreateAssignmentAsync(request);

        captured.Should().NotBeNull();
        captured!.AssetId.Should().Be(request.AssetId);
        captured.AssignedToUserId.Should().Be(request.AssignedToUserId);
        captured.AssignedDate.Should().Be(request.AssignedDate);
        captured.AssignedByUserId.Should().Be(AdminUserId);
        captured.Note.Should().Be(request.Note);
        captured.State.Should().Be(AssignmentState.WaitingForAcceptance);
    }

    [Fact]
    public async Task CreateAssignment_ValidRequest_SetsAssetStateToAssignedAndUpdates()
    {
        var asset = ExistingAsset();
        AssetRepoMock.Setup(r => r.GetAssetByIdAsync(SampleAssetId)).ReturnsAsync(asset);
        UserRepoMock.Setup(r => r.GetUserByIdAsync(SampleUserId)).ReturnsAsync(ExistingUser());

        await Sut.CreateAssignmentAsync(ValidCreateRequest());

        asset.State.Should().Be(AssetState.Assigned);
        AssetRepoMock.Verify(r => r.UpdateAsync(It.Is<Asset>(a => a.Id == SampleAssetId)), Times.Once);
    }

    [Fact]
    public async Task CreateAssignment_ValidRequest_SavesAssetChanges()
    {
        SetupCreateHappyPath();

        await Sut.CreateAssignmentAsync(ValidCreateRequest());

        // SaveChangesAsync called twice: once for assignment, once for asset
        AssetRepoMock.Verify(r => r.SaveChangesAsync(), Times.Once);
    }

    // ══════════════════════════════════════════════════════════════════════════
    // 2. Asset not found
    // ══════════════════════════════════════════════════════════════════════════

    [Fact]
    public async Task CreateAssignment_AssetNotFound_ReturnsNotFound()
    {
        AssetRepoMock.Setup(r => r.GetAssetByIdAsync(SampleAssetId))
                     .ReturnsAsync((Asset?)null);

        var result = await Sut.CreateAssignmentAsync(ValidCreateRequest());

        result.IsSuccess.Should().BeFalse();
        result.ErrorCode.Should().Be(ErrorCodes.NOT_FOUND);
        result.Error.Should().Contain("Asset");
    }

    [Fact]
    public async Task CreateAssignment_AssetNotFound_DoesNotCheckUserOrSave()
    {
        AssetRepoMock.Setup(r => r.GetAssetByIdAsync(SampleAssetId))
                     .ReturnsAsync((Asset?)null);

        await Sut.CreateAssignmentAsync(ValidCreateRequest());

        UserRepoMock.Verify(r => r.GetUserByIdAsync(It.IsAny<Guid>()), Times.Never);
        AssignmentRepoMock.Verify(r => r.InsertAsync(It.IsAny<Assignment>()), Times.Never);
        AssignmentRepoMock.Verify(r => r.SaveChangesAsync(), Times.Never);
        AssetRepoMock.Verify(r => r.UpdateAsync(It.IsAny<Asset>()), Times.Never);
    }

    // ══════════════════════════════════════════════════════════════════════════
    // 3. Asset not available
    // ══════════════════════════════════════════════════════════════════════════

    [Theory]
    [InlineData(AssetState.Assigned)]
    [InlineData(AssetState.NotAvailable)]
    [InlineData(AssetState.WaitingForRecycling)]
    [InlineData(AssetState.Recycled)]
    public async Task CreateAssignment_AssetNotAvailable_ReturnsBadRequest(AssetState state)
    {
        AssetRepoMock.Setup(r => r.GetAssetByIdAsync(SampleAssetId))
                     .ReturnsAsync(ExistingAsset(state));

        var result = await Sut.CreateAssignmentAsync(ValidCreateRequest());

        result.IsSuccess.Should().BeFalse();
        result.ErrorCode.Should().Be(ErrorCodes.BAD_REQUEST);
    }

    [Fact]
    public async Task CreateAssignment_AssetNotAvailable_DoesNotCheckUserOrSave()
    {
        AssetRepoMock.Setup(r => r.GetAssetByIdAsync(SampleAssetId))
                     .ReturnsAsync(ExistingAsset(AssetState.Assigned));

        await Sut.CreateAssignmentAsync(ValidCreateRequest());

        UserRepoMock.Verify(r => r.GetUserByIdAsync(It.IsAny<Guid>()), Times.Never);
        AssignmentRepoMock.Verify(r => r.InsertAsync(It.IsAny<Assignment>()), Times.Never);
        AssignmentRepoMock.Verify(r => r.SaveChangesAsync(), Times.Never);
        AssetRepoMock.Verify(r => r.UpdateAsync(It.IsAny<Asset>()), Times.Never);
    }

    // ══════════════════════════════════════════════════════════════════════════
    // 4. Assigned-to user not found
    // ══════════════════════════════════════════════════════════════════════════

    [Fact]
    public async Task CreateAssignment_AssignedToUserNotFound_ReturnsNotFound()
    {
        AssetRepoMock.Setup(r => r.GetAssetByIdAsync(SampleAssetId))
                     .ReturnsAsync(ExistingAsset());
        UserRepoMock.Setup(r => r.GetUserByIdAsync(SampleUserId))
                    .ReturnsAsync((User?)null);

        var result = await Sut.CreateAssignmentAsync(ValidCreateRequest());

        result.IsSuccess.Should().BeFalse();
        result.ErrorCode.Should().Be(ErrorCodes.NOT_FOUND);
        result.Error.Should().Contain("User");
    }

    [Fact]
    public async Task CreateAssignment_AssignedToUserNotFound_DoesNotInsertOrSave()
    {
        AssetRepoMock.Setup(r => r.GetAssetByIdAsync(SampleAssetId))
                     .ReturnsAsync(ExistingAsset());
        UserRepoMock.Setup(r => r.GetUserByIdAsync(SampleUserId))
                    .ReturnsAsync((User?)null);

        await Sut.CreateAssignmentAsync(ValidCreateRequest());

        AssignmentRepoMock.Verify(r => r.InsertAsync(It.IsAny<Assignment>()), Times.Never);
        AssignmentRepoMock.Verify(r => r.SaveChangesAsync(), Times.Never);
        AssetRepoMock.Verify(r => r.UpdateAsync(It.IsAny<Asset>()), Times.Never);
    }

    // ══════════════════════════════════════════════════════════════════════════
    // 5. Check ordering
    // ══════════════════════════════════════════════════════════════════════════

    [Fact]
    public async Task CreateAssignment_AssetNotAvailableAndUserMissing_ReturnsAssetStateErrorFirst()
    {
        AssetRepoMock.Setup(r => r.GetAssetByIdAsync(SampleAssetId))
                     .ReturnsAsync(ExistingAsset(AssetState.Assigned));

        var result = await Sut.CreateAssignmentAsync(ValidCreateRequest());

        result.IsSuccess.Should().BeFalse();
        UserRepoMock.Verify(r => r.GetUserByIdAsync(It.IsAny<Guid>()), Times.Never);
    }

    // ══════════════════════════════════════════════════════════════════════════
    // 6. Validation failures
    // ══════════════════════════════════════════════════════════════════════════

    [Fact]
    public async Task CreateAssignment_EmptyAssetId_ReturnsFailureWithoutHittingAnyRepo()
    {
        var result = await Sut.CreateAssignmentAsync(ValidCreateRequestWith(assetId: Guid.Empty));

        result.IsSuccess.Should().BeFalse();
        AssetRepoMock.Verify(r => r.GetAssetByIdAsync(It.IsAny<Guid>()), Times.Never);
        UserRepoMock.Verify(r => r.GetUserByIdAsync(It.IsAny<Guid>()), Times.Never);
    }

    [Fact]
    public async Task CreateAssignment_EmptyAssignedToUserId_ReturnsFailure()
    {
        var result = await Sut.CreateAssignmentAsync(ValidCreateRequestWith(assignedToUserId: Guid.Empty));

        result.IsSuccess.Should().BeFalse();
        AssetRepoMock.Verify(r => r.GetAssetByIdAsync(It.IsAny<Guid>()), Times.Never);
    }

    [Fact]
    public async Task CreateAssignment_DefaultAssignedDate_ReturnsFailure()
    {
        var result = await Sut.CreateAssignmentAsync(ValidCreateRequestWith(useDefaultDate: true));

        result.IsSuccess.Should().BeFalse();
        AssetRepoMock.Verify(r => r.GetAssetByIdAsync(It.IsAny<Guid>()), Times.Never);
    }

    [Fact]
    public async Task CreateAssignment_PastAssignedDate_ReturnsFailure()
    {
        var result = await Sut.CreateAssignmentAsync(
            ValidCreateRequestWith(assignedDate: DateTime.UtcNow.Date.AddDays(-1)));

        result.IsSuccess.Should().BeFalse();
        AssetRepoMock.Verify(r => r.GetAssetByIdAsync(It.IsAny<Guid>()), Times.Never);
    }

    [Fact]
    public async Task CreateAssignment_EmptyNote_ReturnsFailure()
    {
        var result = await Sut.CreateAssignmentAsync(ValidCreateRequestWith(note: ""));

        result.IsSuccess.Should().BeFalse();
        AssetRepoMock.Verify(r => r.GetAssetByIdAsync(It.IsAny<Guid>()), Times.Never);
    }
}
