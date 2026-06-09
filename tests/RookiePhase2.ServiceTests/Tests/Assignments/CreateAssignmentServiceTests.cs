using RookiePhase2.Contracts.Requests.Assignments;
using RookiePhase2.Services.Common.Constants;

namespace RookiePhase2.ServiceTests.Tests.Assignments;

public class CreateAssignmentServiceTests : AssignmentServiceTestBase
{
    // ── Success ───────────────────────────────────────────────────────────

    [Fact]
    public async Task CreateAssignment_ValidRequest_ReturnsSuccess()
    {
        // Arrange
        SetupHappyPath();

        // Act
        var result = await Sut.CreateAssignmentAsync(ValidRequest());

        // Assert
        result.IsSuccess.Should().BeTrue();
        AssignmentRepoMock.Verify(r => r.InsertAsync(It.IsAny<Assignment>()), Times.Once);
        AssignmentRepoMock.Verify(r => r.SaveChangesAsync(), Times.Once);
    }

    [Fact]
    public async Task CreateAssignment_ValidRequest_MapsFieldsCorrectly()
    {
        // Arrange
        var request = ValidRequest();
        SetupHappyPath();

        Assignment? captured = null;
        AssignmentRepoMock.Setup(r => r.InsertAsync(It.IsAny<Assignment>()))
                          .Callback<Assignment>(a => captured = a);

        // Act
        await Sut.CreateAssignmentAsync(request);

        // Assert
        captured.Should().NotBeNull();
        captured!.AssetId.Should().Be(request.AssetId);
        captured.AssignedToUserId.Should().Be(request.AssignedToUserId);
        captured.AssignedDate.Should().Be(request.AssignedDate);
        captured.AssignedByUserId.Should().Be(AdminUserId);  // taken from existingAssignUser.Id
        captured.Note.Should().Be(request.Note);
        captured.State.Should().Be(AssignmentState.WaitingForAcceptance);
    }

    // ── Assigning user (current logged-in user) not found ─────────────────

    [Fact]
    public async Task CreateAssignment_AssigningUserNotFound_ReturnsNotFoundError()
    {
        // Arrange — UserId resolves to Guid.Empty because UserId is null
        CurrentUserMock.Setup(x => x.UserId).Returns((Guid?)null);
        UserRepoMock.Setup(r => r.GetUserByIdAsync(Guid.Empty))
                    .ReturnsAsync((User?)null);

        // Act
        var result = await Sut.CreateAssignmentAsync(ValidRequest());

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorCode.Should().Be(ErrorCodes.NOT_FOUND);
        result.Error.Should().Contain("Assigning User");
    }

    [Fact]
    public async Task CreateAssignment_AssigningUserNotFound_DoesNotCheckAssetOrAssignedUser()
    {
        // Arrange
        CurrentUserMock.Setup(x => x.UserId).Returns((Guid?)null);
        UserRepoMock.Setup(r => r.GetUserByIdAsync(Guid.Empty))
                    .ReturnsAsync((User?)null);

        // Act
        await Sut.CreateAssignmentAsync(ValidRequest());

        // Assert — short-circuit: asset and assigned-user repos never touched
        AssetRepoMock.Verify(r => r.GetAssetByIdAsync(It.IsAny<Guid>()), Times.Never);
        UserRepoMock.Verify(r => r.GetUserByIdAsync(SampleUserId), Times.Never);
        AssignmentRepoMock.Verify(r => r.InsertAsync(It.IsAny<Assignment>()), Times.Never);
        AssignmentRepoMock.Verify(r => r.SaveChangesAsync(), Times.Never);
    }

    [Fact]
    public async Task CreateAssignment_AssigningUserIdIsNull_UsesEmptyGuidForLookup()
    {
        // Arrange
        CurrentUserMock.Setup(x => x.UserId).Returns((Guid?)null);
        UserRepoMock.Setup(r => r.GetUserByIdAsync(Guid.Empty))
                    .ReturnsAsync((User?)null);

        // Act
        await Sut.CreateAssignmentAsync(ValidRequest());

        // Assert — service passes Guid.Empty (from ?? Guid.Empty) to the repo
        UserRepoMock.Verify(r => r.GetUserByIdAsync(Guid.Empty), Times.Once);
    }

    // ── Asset not found ───────────────────────────────────────────────────

    [Fact]
    public async Task CreateAssignment_AssetNotFound_ReturnsNotFoundError()
    {
        // Arrange
        UserRepoMock.Setup(r => r.GetUserByIdAsync(AdminUserId))
                    .ReturnsAsync(ExistingAdminUser());
        AssetRepoMock.Setup(r => r.GetAssetByIdAsync(SampleAssetId))
                     .ReturnsAsync((Asset?)null);

        // Act
        var result = await Sut.CreateAssignmentAsync(ValidRequest());

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorCode.Should().Be(ErrorCodes.NOT_FOUND);
        result.Error.Should().Contain("Asset");
    }

    [Fact]
    public async Task CreateAssignment_AssetNotFound_DoesNotCheckAssignedUserOrSave()
    {
        // Arrange
        UserRepoMock.Setup(r => r.GetUserByIdAsync(AdminUserId))
                    .ReturnsAsync(ExistingAdminUser());
        AssetRepoMock.Setup(r => r.GetAssetByIdAsync(SampleAssetId))
                     .ReturnsAsync((Asset?)null);

        // Act
        await Sut.CreateAssignmentAsync(ValidRequest());

        // Assert
        UserRepoMock.Verify(r => r.GetUserByIdAsync(SampleUserId), Times.Never);
        AssignmentRepoMock.Verify(r => r.InsertAsync(It.IsAny<Assignment>()), Times.Never);
        AssignmentRepoMock.Verify(r => r.SaveChangesAsync(), Times.Never);
    }

    // ── Assigned-to user not found ────────────────────────────────────────

    [Fact]
    public async Task CreateAssignment_AssignedToUserNotFound_ReturnsNotFoundError()
    {
        // Arrange
        UserRepoMock.Setup(r => r.GetUserByIdAsync(AdminUserId))
                    .ReturnsAsync(ExistingAdminUser());
        AssetRepoMock.Setup(r => r.GetAssetByIdAsync(SampleAssetId))
                     .ReturnsAsync(ExistingAsset());
        UserRepoMock.Setup(r => r.GetUserByIdAsync(SampleUserId))
                    .ReturnsAsync((User?)null);

        // Act
        var result = await Sut.CreateAssignmentAsync(ValidRequest());

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorCode.Should().Be(ErrorCodes.NOT_FOUND);
        result.Error.Should().Contain("User");
    }

    [Fact]
    public async Task CreateAssignment_AssignedToUserNotFound_DoesNotCallInsertOrSave()
    {
        // Arrange
        UserRepoMock.Setup(r => r.GetUserByIdAsync(AdminUserId))
                    .ReturnsAsync(ExistingAdminUser());
        AssetRepoMock.Setup(r => r.GetAssetByIdAsync(SampleAssetId))
                     .ReturnsAsync(ExistingAsset());
        UserRepoMock.Setup(r => r.GetUserByIdAsync(SampleUserId))
                    .ReturnsAsync((User?)null);

        // Act
        await Sut.CreateAssignmentAsync(ValidRequest());

        // Assert
        AssignmentRepoMock.Verify(r => r.InsertAsync(It.IsAny<Assignment>()), Times.Never);
        AssignmentRepoMock.Verify(r => r.SaveChangesAsync(), Times.Never);
    }

    // ── Check ordering ────────────────────────────────────────────────────

    [Fact]
    public async Task CreateAssignment_AssetAndAssignedUserBothMissing_ReturnsAssetNotFoundFirst()
    {
        // Arrange — assigning user exists, but asset and assigned-to user both missing
        UserRepoMock.Setup(r => r.GetUserByIdAsync(AdminUserId))
                    .ReturnsAsync(ExistingAdminUser());
        AssetRepoMock.Setup(r => r.GetAssetByIdAsync(SampleAssetId))
                     .ReturnsAsync((Asset?)null);

        // Act
        var result = await Sut.CreateAssignmentAsync(ValidRequest());

        // Assert — asset checked before assigned-to user
        result.Error.Should().Contain("Asset");
        UserRepoMock.Verify(r => r.GetUserByIdAsync(SampleUserId), Times.Never);
    }

    // ── Validation failures ───────────────────────────────────────────────

    [Fact]
    public async Task CreateAssignment_EmptyAssetId_ReturnsFailureWithoutHittingAnyRepo()
    {
        // Act
        var result = await Sut.CreateAssignmentAsync(ValidRequestWith(assetId: Guid.Empty));

        // Assert
        result.IsSuccess.Should().BeFalse();
        UserRepoMock.Verify(r => r.GetUserByIdAsync(It.IsAny<Guid>()), Times.Never);
        AssetRepoMock.Verify(r => r.GetAssetByIdAsync(It.IsAny<Guid>()), Times.Never);
    }

    [Fact]
    public async Task CreateAssignment_EmptyAssignedToUserId_ReturnsFailure()
    {
        // Act
        var result = await Sut.CreateAssignmentAsync(ValidRequestWith(assignedToUserId: Guid.Empty));

        // Assert
        result.IsSuccess.Should().BeFalse();
        UserRepoMock.Verify(r => r.GetUserByIdAsync(It.IsAny<Guid>()), Times.Never);
    }

    [Fact]
    public async Task CreateAssignment_DefaultAssignedDate_ReturnsFailure()
    {
        // Act
        var result = await Sut.CreateAssignmentAsync(ValidRequestWith(useDefaultDate: true));

        // Assert
        result.IsSuccess.Should().BeFalse();
        UserRepoMock.Verify(r => r.GetUserByIdAsync(It.IsAny<Guid>()), Times.Never);
    }

    [Fact]
    public async Task CreateAssignment_PastAssignedDate_ReturnsFailure()
    {
        // Act
        var result = await Sut.CreateAssignmentAsync(
            ValidRequestWith(assignedDate: DateTime.UtcNow.Date.AddDays(-1)));

        // Assert
        result.IsSuccess.Should().BeFalse();
        UserRepoMock.Verify(r => r.GetUserByIdAsync(It.IsAny<Guid>()), Times.Never);
    }

    [Fact]
    public async Task CreateAssignment_EmptyNote_ReturnsFailure()
    {
        // Act
        var result = await Sut.CreateAssignmentAsync(ValidRequestWith(note: ""));

        // Assert
        result.IsSuccess.Should().BeFalse();
        UserRepoMock.Verify(r => r.GetUserByIdAsync(It.IsAny<Guid>()), Times.Never);
    }

    // ── ValidatorService call ─────────────────────────────────────────────

    [Fact]
    public async Task CreateAssignment_ValidRequest_CallsValidatorService()
    {
        // Arrange
        SetupHappyPath();

        // Act
        await Sut.CreateAssignmentAsync(ValidRequest());

        // Assert
        ValidatorMock.Verify(
            v => v.ValidateAsync(It.Is<CreateAssignmentRequest>(r => r.AssetId == SampleAssetId)),
            Times.Once);
    }

    [Fact]
    public async Task CreateAssignment_FluentValidationFails_ValidatorServiceNeverCalled()
    {
        // Act
        await Sut.CreateAssignmentAsync(ValidRequestWith(assetId: Guid.Empty));

        // Assert
        ValidatorMock.Verify(
            v => v.ValidateAsync(It.IsAny<CreateAssignmentRequest>()),
            Times.Never);
    }

    [Fact]
    public async Task CreateAssignment_ValidatorServiceThrows_ExceptionPropagates()
    {
        // Arrange
        ValidatorMock.Setup(v => v.ValidateAsync(It.IsAny<CreateAssignmentRequest>()))
                     .ThrowsAsync(new InvalidOperationException("Validation error"));
        // Only need assigning-user setup; exception fires before asset/user lookups
        UserRepoMock.Setup(r => r.GetUserByIdAsync(AdminUserId))
                    .ReturnsAsync(ExistingAdminUser());

        // Act
        var act = async () => await Sut.CreateAssignmentAsync(ValidRequest());

        // Assert
        await act.Should().ThrowAsync<InvalidOperationException>()
                 .WithMessage("Validation error");
        AssetRepoMock.Verify(r => r.GetAssetByIdAsync(It.IsAny<Guid>()), Times.Never);
        AssignmentRepoMock.Verify(r => r.InsertAsync(It.IsAny<Assignment>()), Times.Never);
    }
}
