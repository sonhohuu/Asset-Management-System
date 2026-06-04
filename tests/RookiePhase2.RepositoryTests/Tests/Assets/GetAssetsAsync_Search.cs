namespace RookiePhase2.RepositoryTests.Tests.Assets;

public class GetAssetsAsync_Search : AssetRepositoryTestBase
{
    [Fact]
    public async Task GetAssetsAsync_PartialAssetNameSearch_ReturnsMatchingAssets()
    {
        // Arrange
        await SeedAsync(
            MakeAsset(assetName: "Laptop Dell", assetCode: "LA000001"),
            MakeAsset(assetName: "Monitor Dell", assetCode: "MO000001", categoryId: MonitorCategoryId));

        // Act
        var result = await Sut.GetAssetsAsync(Location.HCM, "lap", null, null, "assetCode", false, 1, 10);

        // Assert
        result.Total.Should().Be(1);
        result.Items[0].AssetName.Should().Be("Laptop Dell");
    }

    [Fact]
    public async Task GetAssetsAsync_UppercaseAssetNameSearch_ReturnsCaseInsensitiveMatch()
    {
        // Arrange
        await SeedAsync(MakeAsset(assetName: "Laptop Dell"));

        // Act
        var result = await Sut.GetAssetsAsync(Location.HCM, "LAPTOP", null, null, "assetCode", false, 1, 10);

        // Assert
        result.Total.Should().Be(1);
    }

    [Fact]
    public async Task GetAssetsAsync_PartialAssetCodeSearch_ReturnsMatchingAssets()
    {
        // Arrange
        await SeedAsync(
            MakeAsset(assetCode: "LA000001"),
            MakeAsset(assetCode: "LA000002"));

        // Act
        var result = await Sut.GetAssetsAsync(Location.HCM, "LA000", null, null, "assetCode", false, 1, 10);

        // Assert
        result.Total.Should().Be(2);
    }

    [Fact]
    public async Task GetAssetsAsync_NullSearch_ReturnsAllAssetsInLocation()
    {
        // Arrange
        await SeedAsync(MakeAsset(assetCode: "LA000001"), MakeAsset(assetCode: "LA000002"));

        // Act
        var result = await Sut.GetAssetsAsync(Location.HCM, null, null, null, "assetCode", false, 1, 10);

        // Assert
        result.Total.Should().Be(2);
    }

    [Fact]
    public async Task GetAssetsAsync_SearchWithNoMatch_ReturnsEmpty()
    {
        // Arrange
        await SeedAsync(MakeAsset(assetName: "Laptop Dell"));

        // Act
        var result = await Sut.GetAssetsAsync(Location.HCM, "xyz", null, null, "assetCode", false, 1, 10);

        // Assert
        result.Total.Should().Be(0);
        result.Items.Should().BeEmpty();
    }
}
