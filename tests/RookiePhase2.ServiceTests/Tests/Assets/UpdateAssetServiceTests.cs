using RookiePhase2.Contracts.Requests.Assets;
using RookiePhase2.Services.Common.Constants;

namespace RookiePhase2.ServiceTests.Tests.Assets;

public class UpdateAssetServiceTests : AssetServiceTestBase
{
    // ── Success ───────────────────────────────────────────────────────────

    [Fact]
    public async Task UpdateAsset_ValidRequest_ReturnsSuccess()
    {
        // Arrange
        RepoMock.Setup(r => r.GetAssetByIdWithHistoricalAssignmentAsync(SampleId))
        .ReturnsAsync(ExistingAsset());

        // Act
        var result = await Sut.UpdateAssetAsync(ValidRequest());

        // Assert
        result.IsSuccess.Should().BeTrue();
        RepoMock.Verify(r => r.UpdateAsync(It.IsAny<Asset>()), Times.Once);
        RepoMock.Verify(r => r.SaveChangesAsync(), Times.Once);
    }

    [Fact]
    public async Task UpdateAsset_ValidRequest_UpdatesFieldsCorrectly()
    {
        // Arrange
        var request = ValidRequest();
        var existing = ExistingAsset();
        RepoMock.Setup(r => r.GetAssetByIdWithHistoricalAssignmentAsync(SampleId))
                .ReturnsAsync(existing);

        Asset? captured = null;
        RepoMock.Setup(r => r.UpdateAsync(It.IsAny<Asset>()))
                .Callback<Asset>(a => captured = a);

        // Act
        await Sut.UpdateAssetAsync(request);

        // Assert
        captured.Should().NotBeNull();
        captured!.AssetName.Should().Be(request.Name);
        captured.Specification.Should().Be(request.Specification);
        captured.InstalledDate.Should().Be(request.InstalledDate);
        captured.State.Should().Be(request.State);
    }

    // ── Asset not found ───────────────────────────────────────────────────

    [Fact]
    public async Task UpdateAsset_AssetNotFound_ReturnsNotFoundError()
    {
        // Arrange
        RepoMock.Setup(r => r.GetAssetByIdAsync(SampleId))
                .ReturnsAsync((Asset?)null);

        // Act
        var result = await Sut.UpdateAssetAsync(ValidRequest());

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorCode.Should().Be(ErrorCodes.NOT_FOUND);
        result.Error.Should().Contain("Asset");
    }

    [Fact]
    public async Task UpdateAsset_AssetNotFound_DoesNotCallUpdateOrSave()
    {
        // Arrange
        RepoMock.Setup(r => r.GetAssetByIdAsync(SampleId))
                .ReturnsAsync((Asset?)null);

        // Act
        await Sut.UpdateAssetAsync(ValidRequest());

        // Assert
        RepoMock.Verify(r => r.UpdateAsync(It.IsAny<Asset>()), Times.Never);
        RepoMock.Verify(r => r.SaveChangesAsync(), Times.Never);
    }

    // ── Validation failures ───────────────────────────────────────────────

    [Fact]
    public async Task UpdateAsset_EmptyName_ReturnsFailureWithoutHittingRepo()
    {
        // Act
        var result = await Sut.UpdateAssetAsync(ValidRequestWith(name: ""));

        // Assert
        result.IsSuccess.Should().BeFalse();
        RepoMock.Verify(r => r.GetAssetByIdAsync(It.IsAny<Guid>()), Times.Never);
    }

    [Fact]
    public async Task UpdateAsset_EmptySpecification_ReturnsFailure()
    {
        // Act
        var result = await Sut.UpdateAssetAsync(ValidRequestWith(specification: ""));

        // Assert
        result.IsSuccess.Should().BeFalse();
        RepoMock.Verify(r => r.GetAssetByIdAsync(It.IsAny<Guid>()), Times.Never);
    }

    [Fact]
    public async Task UpdateAsset_EmptyId_ReturnsFailure()
    {
        // Act
        var result = await Sut.UpdateAssetAsync(ValidRequestWith(id: Guid.Empty));

        // Assert
        result.IsSuccess.Should().BeFalse();
        RepoMock.Verify(r => r.GetAssetByIdAsync(It.IsAny<Guid>()), Times.Never);
    }

    [Fact]
    public async Task UpdateAsset_DefaultInstalledDate_ReturnsFailure()
    {
        // Arrange
        var request = ValidRequest();
        request.InstalledDate = default;

        // Act
        var result = await Sut.UpdateAssetAsync(request);

        // Assert
        result.IsSuccess.Should().BeFalse();
        RepoMock.Verify(r => r.GetAssetByIdAsync(It.IsAny<Guid>()), Times.Never);
    }

    [Fact]
    public async Task UpdateAsset_AssignedState_ReturnsFailure()
    {
        // Act
        var result = await Sut.UpdateAssetAsync(ValidRequestWith(state: AssetState.Assigned));

        // Assert
        result.IsSuccess.Should().BeFalse();
        RepoMock.Verify(r => r.GetAssetByIdAsync(It.IsAny<Guid>()), Times.Never);
    }

    // ── ValidatorService call ─────────────────────────────────────────────

    [Fact]
    public async Task UpdateAsset_ValidRequest_CallsValidatorService()
    {
        // Arrange
        RepoMock.Setup(r => r.GetAssetByIdAsync(SampleId))
                .ReturnsAsync(ExistingAsset());

        // Act
        await Sut.UpdateAssetAsync(ValidRequest());

        // Assert
        ValidatorMock.Verify(
            v => v.ValidateAsync(It.Is<UpdateAssetRequest>(r => r.Id == SampleId)),
            Times.Once);
    }

    [Fact]
    public async Task UpdateAsset_FluentValidationFails_ValidatorServiceNeverCalled()
    {
        // Act
        await Sut.UpdateAssetAsync(ValidRequestWith(name: ""));

        // Assert
        ValidatorMock.Verify(
            v => v.ValidateAsync(It.IsAny<UpdateAssetRequest>()),
            Times.Never);
    }
}
