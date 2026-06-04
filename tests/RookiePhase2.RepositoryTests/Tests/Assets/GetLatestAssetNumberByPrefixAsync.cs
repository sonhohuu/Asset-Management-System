namespace RookiePhase2.RepositoryTests.Tests.Assets;

public class GetLatestAssetNumberByPrefixAsync : AssetRepositoryTestBase
{
    [Fact]
    public async Task GetLatestAssetNumberByPrefixAsync_WhenPrefixExists_ReturnsHighestNumber()
    {
        // Arrange
        await SeedAsync(
            MakeAsset(assetCode: "LA000001"),
            MakeAsset(assetCode: "LA000007"),
            MakeAsset(assetCode: "MO000003", categoryId: MonitorCategoryId));

        // Act
        var result = await Sut.GetLatestAssetNumberByPrefixAsync("LA");

        // Assert
        result.Should().Be(7);
    }

    [Fact]
    public async Task GetLatestAssetNumberByPrefixAsync_WhenPrefixDoesNotExist_ReturnsZero()
    {
        // Arrange
        await SeedAsync(MakeAsset(assetCode: "LA000001"));

        // Act
        var result = await Sut.GetLatestAssetNumberByPrefixAsync("MO");

        // Assert
        result.Should().Be(0);
    }

    [Fact]
    public async Task GetLatestAssetNumberByPrefixAsync_WhenLatestCodeHasInvalidNumber_ReturnsZero()
    {
        // Arrange
        await SeedAsync(MakeAsset(assetCode: "LABADCODE"));

        // Act
        var result = await Sut.GetLatestAssetNumberByPrefixAsync("LA");

        // Assert
        result.Should().Be(0);
    }
}
