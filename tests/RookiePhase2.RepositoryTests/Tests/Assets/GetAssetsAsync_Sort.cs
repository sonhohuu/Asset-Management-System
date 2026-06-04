namespace RookiePhase2.RepositoryTests.Tests.Assets;

public class GetAssetsAsync_Sort : AssetRepositoryTestBase
{
    [Fact]
    public async Task GetAssetsAsync_SortByAssetCodeDesc_ReturnsHighestCodeFirst()
    {
        // Arrange
        await SeedAsync(
            MakeAsset(assetCode: "LA000001"),
            MakeAsset(assetCode: "LA000002"),
            MakeAsset(assetCode: "LA000003"));

        // Act
        var result = await Sut.GetAssetsAsync(Location.HCM, null, null, null, "assetCode", sortDesc: true, 1, 10);

        // Assert
        result.Items[0].AssetCode.Should().Be("LA000003");
    }

    [Fact]
    public async Task GetAssetsAsync_SortByAssetCodeAsc_ReturnsLowestCodeFirst()
    {
        // Arrange
        await SeedAsync(
            MakeAsset(assetCode: "LA000003"),
            MakeAsset(assetCode: "LA000001"),
            MakeAsset(assetCode: "LA000002"));

        // Act
        var result = await Sut.GetAssetsAsync(Location.HCM, null, null, null, "assetCode", sortDesc: false, 1, 10);

        // Assert
        result.Items[0].AssetCode.Should().Be("LA000001");
    }

    [Fact]
    public async Task GetAssetsAsync_SortByAssetNameAsc_ReturnsAlphabeticalOrder()
    {
        // Arrange
        await SeedAsync(
            MakeAsset(assetName: "Printer", assetCode: "LA000001"),
            MakeAsset(assetName: "Laptop", assetCode: "LA000002"),
            MakeAsset(assetName: "Monitor", assetCode: "LA000003"));

        // Act
        var result = await Sut.GetAssetsAsync(Location.HCM, null, null, null, "assetName", sortDesc: false, 1, 10);

        // Assert
        result.Items[0].AssetName.Should().Be("Laptop");
        result.Items[1].AssetName.Should().Be("Monitor");
        result.Items[2].AssetName.Should().Be("Printer");
    }

    [Fact]
    public async Task GetAssetsAsync_SortByCategoryAsc_ReturnsCategoryNameOrder()
    {
        // Arrange
        await SeedAsync(
            MakeAsset(categoryId: MonitorCategoryId, assetCode: "MO000001", assetName: "Monitor"),
            MakeAsset(categoryId: LaptopCategoryId, assetCode: "LA000001", assetName: "Laptop"));

        // Act
        var result = await Sut.GetAssetsAsync(Location.HCM, null, null, null, "category", sortDesc: false, 1, 10);

        // Assert
        result.Items[0].Category.Name.Should().Be("Laptop");
    }

    [Fact]
    public async Task GetAssetsAsync_SortByStateDesc_ReturnsHighestStateFirst()
    {
        // Arrange
        await SeedAsync(
            MakeAsset(state: AssetState.Available, assetCode: "LA000001"),
            MakeAsset(state: AssetState.Recycled, assetCode: "LA000002"));

        // Act
        var result = await Sut.GetAssetsAsync(Location.HCM, null, null, null, "state", sortDesc: true, 1, 10);

        // Assert
        result.Items[0].State.Should().Be(AssetState.Recycled);
    }

    [Fact]
    public async Task GetAssetsAsync_UnknownSortBy_FallsBackToAssetNameAsc()
    {
        // Arrange
        await SeedAsync(
            MakeAsset(assetCode: "LA000002", assetName: "Zebra Monitor"),
            MakeAsset(assetCode: "LA000001", assetName: "Alpha Laptop"));

        // Act
        var result = await Sut.GetAssetsAsync(Location.HCM, null, null, null, "garbage", sortDesc: false, 1, 10);

        // Assert
        result.Items[0].AssetName.Should().Be("Alpha Laptop");
    }
}
