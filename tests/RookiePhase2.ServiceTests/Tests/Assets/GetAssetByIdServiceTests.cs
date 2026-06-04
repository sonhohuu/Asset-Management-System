using RookiePhase2.Services.Common.Constants;

namespace RookiePhase2.ServiceTests.Tests.Assets;

public class GetAssetByIdServiceTests : AssetServiceTestBase
{
    [Fact]
    public async Task GetAssetById_WhenAssetExists_ReturnsSuccess()
    {
        // Arrange
        RepoMock.Setup(r => r.GetAssetByIdAsync(SampleId))
            .ReturnsAsync(ExistingAsset());

        // Act
        var result = await Sut.GetAssetByIdAsync(SampleId);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Data.Should().NotBeNull();
    }

    [Fact]
    public async Task GetAssetById_WhenAssetExists_MapsFieldsCorrectly()
    {
        // Arrange
        var asset = ExistingAsset();
        RepoMock.Setup(r => r.GetAssetByIdAsync(SampleId))
            .ReturnsAsync(asset);

        // Act
        var result = await Sut.GetAssetByIdAsync(SampleId);

        // Assert
        result.Data.Id.Should().Be(asset.Id);
        result.Data.AssetCode.Should().Be(asset.AssetCode);
        result.Data.AssetName.Should().Be(asset.AssetName);
        result.Data.CategoryId.Should().Be(asset.CategoryId);
        result.Data.CategoryName.Should().Be(asset.Category.Name);
        result.Data.Specification.Should().Be(asset.Specification);
        result.Data.InstalledDate.Should().Be(DateTime.SpecifyKind(asset.InstalledDate, DateTimeKind.Utc));
        result.Data.State.Should().Be(asset.State);
        result.Data.Location.Should().Be(Location.HCM.ToString());
    }

    [Fact]
    public async Task GetAssetById_WhenAssetNotFound_ReturnsNotFoundError()
    {
        // Arrange
        RepoMock.Setup(r => r.GetAssetByIdAsync(SampleId))
            .ReturnsAsync((Asset?)null);

        // Act
        var result = await Sut.GetAssetByIdAsync(SampleId);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorCode.Should().Be(ErrorCodes.NOT_FOUND);
        result.Error.Should().Contain("Asset");
    }

    [Fact]
    public async Task GetAssetById_CallsRepositoryOnce()
    {
        // Arrange
        RepoMock.Setup(r => r.GetAssetByIdAsync(SampleId))
            .ReturnsAsync(ExistingAsset());

        // Act
        await Sut.GetAssetByIdAsync(SampleId);

        // Assert
        RepoMock.Verify(r => r.GetAssetByIdAsync(SampleId), Times.Once);
    }
}
