using RookiePhase2.Services.Common.Constants;

namespace RookiePhase2.ServiceTests.Tests.Assets;

public class DeleteAssetTests : AssetServiceTestBase
{
    [Fact]
    public async Task DeleteAsset_WhenAssetExists_ShouldDeleteAndReturnSuccess()
    {
        // Arrange
        var asset = ExistingAsset();

        RepoMock
            .Setup(x => x.GetAssetByIdAsyncWithFullHistoriesAsync(SampleId))
            .ReturnsAsync(asset);

        RepoMock
            .Setup(x => x.DeleteAsync(asset))
            .Returns(Task.CompletedTask);

        RepoMock
            .Setup(x => x.SaveChangesAsync())
            .Returns(Task.CompletedTask);

        // Act
        var result = await Sut.DeleteAsset(SampleId);

        // Assert
        Assert.True(result.IsSuccess);

        RepoMock.Verify(x => x.GetAssetByIdAsyncWithFullHistoriesAsync(SampleId), Times.Once);
        RepoMock.Verify(x => x.DeleteAsync(asset), Times.Once);
        RepoMock.Verify(x => x.SaveChangesAsync(), Times.Once);
    }

    [Fact]
    public async Task DeleteAsset_WhenAssetNotFound_ShouldReturnFailure()
    {
        // Arrange
        RepoMock
            .Setup(x => x.GetAssetByIdAsyncWithFullHistoriesAsync(SampleId))
            .ReturnsAsync((Asset?)null);

        // Act
        var result = await Sut.DeleteAsset(SampleId);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Equal("Asset Not Found.", result.Error);
        Assert.Equal(ErrorCodes.NOT_FOUND, result.ErrorCode);

        RepoMock.Verify(x => x.GetAssetByIdAsyncWithFullHistoriesAsync(SampleId), Times.Once);
        RepoMock.Verify(x => x.DeleteAsync(It.IsAny<Asset>()), Times.Never);
        RepoMock.Verify(x => x.SaveChangesAsync(), Times.Never);
    }

    [Fact]
    public async Task DeleteAsset_WhenAssetIsAssigned_ShouldReturnFailure()
    {
        // Arrange
        var asset = ExistingAsset();
        asset.State = AssetState.Assigned;

        RepoMock
            .Setup(x => x.GetAssetByIdAsyncWithFullHistoriesAsync(SampleId))
            .ReturnsAsync(asset);

        // Act
        var result = await Sut.DeleteAsset(SampleId);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Equal("Cannot delete an assigned asset.", result.Error);
        Assert.Equal(ErrorCodes.BAD_REQUEST, result.ErrorCode);

        RepoMock.Verify(x => x.GetAssetByIdAsyncWithFullHistoriesAsync(SampleId), Times.Once);
        RepoMock.Verify(x => x.DeleteAsync(It.IsAny<Asset>()), Times.Never);
        RepoMock.Verify(x => x.SaveChangesAsync(), Times.Never);
    }

    [Fact]
    public async Task DeleteAsset_WhenAssetHasHistoricalAssignments_ShouldReturnFailure()
    {
        // Arrange
        var asset = ExistingAsset();
        asset.HistoricalAssignments = new List<Assignment>
        {
            new() { State = AssignmentState.Accepted }
        };

        RepoMock
            .Setup(x => x.GetAssetByIdAsyncWithFullHistoriesAsync(SampleId))
            .ReturnsAsync(asset);

        // Act
        var result = await Sut.DeleteAsset(SampleId);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Equal("Cannot delete an asset with historical assignments.", result.Error);
        Assert.Equal(ErrorCodes.BAD_REQUEST, result.ErrorCode);

        RepoMock.Verify(x => x.GetAssetByIdAsyncWithFullHistoriesAsync(SampleId), Times.Once);
        RepoMock.Verify(x => x.DeleteAsync(It.IsAny<Asset>()), Times.Never);
        RepoMock.Verify(x => x.SaveChangesAsync(), Times.Never);
    }
}