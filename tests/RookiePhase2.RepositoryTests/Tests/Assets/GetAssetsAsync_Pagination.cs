namespace RookiePhase2.RepositoryTests.Tests.Assets;

public class GetAssetsAsync_Pagination : AssetRepositoryTestBase
{
    [Fact]
    public async Task GetAssetsAsync_Page1PageSize5_Returns5Items()
    {
        // Arrange
        await SeedAsync(
            MakeAsset(assetCode: "LA000001"), MakeAsset(assetCode: "LA000002"),
            MakeAsset(assetCode: "LA000003"), MakeAsset(assetCode: "LA000004"),
            MakeAsset(assetCode: "LA000005"), MakeAsset(assetCode: "LA000006"),
            MakeAsset(assetCode: "LA000007"), MakeAsset(assetCode: "LA000008"));

        // Act
        var result = await Sut.GetAssetsAsync(Location.HCM, null, null, null, "assetCode", false, page: 1, pageSize: 5);

        // Assert
        result.Items.Count.Should().Be(5);
        result.Total.Should().Be(8);
        result.TotalPages.Should().Be(2);
    }

    [Fact]
    public async Task GetAssetsAsync_Page2PageSize5_ReturnsRemainingItems()
    {
        // Arrange
        await SeedAsync(
            MakeAsset(assetCode: "LA000001"), MakeAsset(assetCode: "LA000002"),
            MakeAsset(assetCode: "LA000003"), MakeAsset(assetCode: "LA000004"),
            MakeAsset(assetCode: "LA000005"), MakeAsset(assetCode: "LA000006"),
            MakeAsset(assetCode: "LA000007"), MakeAsset(assetCode: "LA000008"));

        // Act
        var result = await Sut.GetAssetsAsync(Location.HCM, null, null, null, "assetCode", false, page: 2, pageSize: 5);

        // Assert
        result.Items.Count.Should().Be(3);
    }

    [Fact]
    public async Task GetAssetsAsync_PageSizeExceedsTotal_ReturnsAllItems()
    {
        // Arrange
        await SeedAsync(
            MakeAsset(assetCode: "LA000001"),
            MakeAsset(assetCode: "LA000002"),
            MakeAsset(assetCode: "LA000003"));

        // Act
        var result = await Sut.GetAssetsAsync(Location.HCM, null, null, null, "assetCode", false, page: 1, pageSize: 10);

        // Assert
        result.Items.Count.Should().Be(3);
        result.TotalPages.Should().Be(1);
    }
}
