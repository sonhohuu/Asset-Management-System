using RookiePhase2.Contracts.Requests.Assets;

namespace RookiePhase2.ServiceTests.Tests.Assets;

public class GetAssetsAsync_DtoMapping : AssetServiceTestBase
{
    private readonly Asset _asset = ExistingAsset();

    public GetAssetsAsync_DtoMapping()
    {
        RepoMock.Setup(r => r.GetAssetsAsync(
            It.IsAny<Location>(), It.IsAny<string?>(), It.IsAny<List<AssetState>?>(), It.IsAny<List<Guid>?>(),
            It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<int>(), It.IsAny<int>()))
            .ReturnsAsync(AssetPageOf(_asset));
    }

    [Fact]
    public async Task GetAssetsAsync_AssetWithId_MapsIdToDto()
    {
        // Arrange
        var request = new GetAssetListRequest();

        // Act
        var result = await Sut.GetAssetsAsync(request);

        // Assert
        result.Items[0].Id.Should().Be(_asset.Id);
    }

    [Fact]
    public async Task GetAssetsAsync_AssetWithAssetCode_MapsAssetCodeToDto()
    {
        // Arrange
        var request = new GetAssetListRequest();

        // Act
        var result = await Sut.GetAssetsAsync(request);

        // Assert
        result.Items[0].AssetCode.Should().Be("LA000001");
    }

    [Fact]
    public async Task GetAssetsAsync_AssetWithAssetName_MapsAssetNameToDto()
    {
        // Arrange
        var request = new GetAssetListRequest();

        // Act
        var result = await Sut.GetAssetsAsync(request);

        // Assert
        result.Items[0].AssetName.Should().Be("Laptop Dell XPS");
    }

    [Fact]
    public async Task GetAssetsAsync_AssetWithCategory_MapsCategoryNameToDto()
    {
        // Arrange
        var request = new GetAssetListRequest();

        // Act
        var result = await Sut.GetAssetsAsync(request);

        // Assert
        result.Items[0].CategoryName.Should().Be("Laptop");
    }

    [Fact]
    public async Task GetAssetsAsync_AssetWithState_MapsStateToDto()
    {
        // Arrange
        var request = new GetAssetListRequest();

        // Act
        var result = await Sut.GetAssetsAsync(request);

        // Assert
        result.Items[0].State.Should().Be(AssetState.Available);
    }
}
