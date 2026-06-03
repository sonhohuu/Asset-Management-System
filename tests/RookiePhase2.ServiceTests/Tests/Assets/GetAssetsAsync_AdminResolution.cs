using RookiePhase2.Contracts.Requests.Assets;

namespace RookiePhase2.ServiceTests.Tests.Assets;

public class GetAssetsAsync_AdminResolution : AssetServiceTestBase
{
    [Fact]
    public async Task GetAssetsAsync_CurrentUserLocationIsValid_PassesLocationToRepo()
    {
        // Arrange
        RepoMock.Setup(r => r.GetAssetsAsync(
            It.IsAny<Location>(), It.IsAny<string?>(), It.IsAny<List<AssetState>?>(), It.IsAny<List<Guid>?>(),
            It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<int>(), It.IsAny<int>()))
            .ReturnsAsync(EmptyAssetPage());
        var request = new GetAssetListRequest();

        // Act
        await Sut.GetAssetsAsync(request);

        // Assert
        RepoMock.Verify(r => r.GetAssetsAsync(
            Location.HCM, It.IsAny<string?>(), It.IsAny<List<AssetState>?>(), It.IsAny<List<Guid>?>(),
            It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<int>(), It.IsAny<int>()),
            Times.Once);
    }

    [Fact]
    public async Task GetAssetsAsync_CurrentUserLocationInvalid_ThrowsNotFoundException()
    {
        // Arrange
        CurrentUserMock.Setup(x => x.Location).Returns("Unknown");
        var request = new GetAssetListRequest();

        // Act
        var act = async () => await Sut.GetAssetsAsync(request);

        // Assert
        await act.Should().ThrowAsync<NotFoundException>();
    }

    [Fact]
    public async Task GetAssetsAsync_AllParamsProvided_ForwardsAllParamsToRepo()
    {
        // Arrange
        var categoryId = Guid.NewGuid();
        var states = new List<AssetState> { AssetState.Available };
        var categories = new List<Guid> { categoryId };
        RepoMock.Setup(r => r.GetAssetsAsync(
            It.IsAny<Location>(), It.IsAny<string?>(), It.IsAny<List<AssetState>?>(), It.IsAny<List<Guid>?>(),
            It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<int>(), It.IsAny<int>()))
            .ReturnsAsync(EmptyAssetPage());
        var request = new GetAssetListRequest
        {
            Search = " laptop ",
            States = states,
            CategoryIds = categories,
            SortBy = "assetName",
            SortDir = "asc",
            Page = 2,
            PageSize = 10,
        };

        // Act
        await Sut.GetAssetsAsync(request);

        // Assert
        RepoMock.Verify(r => r.GetAssetsAsync(
            Location.HCM, "laptop", states, categories, "assetName", false, 2, 10),
            Times.Once);
    }
}
