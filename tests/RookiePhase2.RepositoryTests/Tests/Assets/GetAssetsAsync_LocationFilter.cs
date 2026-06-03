namespace RookiePhase2.RepositoryTests.Tests.Assets;

public class GetAssetsAsync_LocationFilter : AssetRepositoryTestBase
{
    [Fact]
    public async Task GetAssetsAsync_HcmLocation_ReturnsOnlyHcmAssets()
    {
        // Arrange
        await SeedAsync(
            MakeAsset(location: Location.HCM, assetCode: "LA000001"),
            MakeAsset(location: Location.HN, assetCode: "LA000002"));

        // Act
        var result = await Sut.GetAssetsAsync(Location.HCM, null, null, null, "assetCode", false, 1, 10);

        // Assert
        result.Total.Should().Be(1);
        result.Items[0].Location.Should().Be(Location.HCM);
    }

    [Fact]
    public async Task GetAssetsAsync_HnLocation_ReturnsOnlyHnAssets()
    {
        // Arrange
        await SeedAsync(
            MakeAsset(location: Location.HCM, assetCode: "LA000001"),
            MakeAsset(location: Location.HN, assetCode: "LA000002"));

        // Act
        var result = await Sut.GetAssetsAsync(Location.HN, null, null, null, "assetCode", false, 1, 10);

        // Assert
        result.Total.Should().Be(1);
        result.Items[0].Location.Should().Be(Location.HN);
    }
}
