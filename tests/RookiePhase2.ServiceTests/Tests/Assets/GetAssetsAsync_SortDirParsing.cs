using RookiePhase2.Contracts.Requests.Assets;

namespace RookiePhase2.ServiceTests.Tests.Assets;

public class GetAssetsAsync_SortDirParsing : AssetServiceTestBase
{
    public GetAssetsAsync_SortDirParsing()
    {
        RepoMock.Setup(r => r.GetAssetsAsync(
            It.IsAny<Location>(), It.IsAny<string?>(), It.IsAny<List<AssetState>?>(), It.IsAny<List<Guid>?>(),
            It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<int>(), It.IsAny<int>()))
            .ReturnsAsync(EmptyAssetPage());
    }

    [Fact]
    public async Task GetAssetsAsync_SortDirDesc_PassesSortDescTrueToRepo()
    {
        // Arrange
        var request = new GetAssetListRequest { SortDir = "desc" };

        // Act
        await Sut.GetAssetsAsync(request);

        // Assert
        RepoMock.Verify(r => r.GetAssetsAsync(
            It.IsAny<Location>(), It.IsAny<string?>(), It.IsAny<List<AssetState>?>(), It.IsAny<List<Guid>?>(),
            It.IsAny<string>(), true, It.IsAny<int>(), It.IsAny<int>()),
            Times.Once);
    }

    [Fact]
    public async Task GetAssetsAsync_SortDirAsc_PassesSortDescFalseToRepo()
    {
        // Arrange
        var request = new GetAssetListRequest { SortDir = "asc" };

        // Act
        await Sut.GetAssetsAsync(request);

        // Assert
        RepoMock.Verify(r => r.GetAssetsAsync(
            It.IsAny<Location>(), It.IsAny<string?>(), It.IsAny<List<AssetState>?>(), It.IsAny<List<Guid>?>(),
            It.IsAny<string>(), false, It.IsAny<int>(), It.IsAny<int>()),
            Times.Once);
    }

    [Fact]
    public async Task GetAssetsAsync_SortDirDESCUppercase_PassesSortDescTrueToRepo()
    {
        // Arrange
        var request = new GetAssetListRequest { SortDir = "DESC" };

        // Act
        await Sut.GetAssetsAsync(request);

        // Assert
        RepoMock.Verify(r => r.GetAssetsAsync(
            It.IsAny<Location>(), It.IsAny<string?>(), It.IsAny<List<AssetState>?>(), It.IsAny<List<Guid>?>(),
            It.IsAny<string>(), true, It.IsAny<int>(), It.IsAny<int>()),
            Times.Once);
    }
}
