namespace RookiePhase2.RepositoryTests.Tests.Assets;

public class GetAssetsAsync_CategoryFilter : AssetRepositoryTestBase
{
    [Fact]
    public async Task GetAssetsAsync_CategoryFilter_ReturnsMatchingCategory()
    {
        // Arrange
        await SeedAsync(
            MakeAsset(categoryId: LaptopCategoryId, assetCode: "LA000001"),
            MakeAsset(categoryId: MonitorCategoryId, assetCode: "MO000001", assetName: "Monitor Dell"));

        // Act
        var result = await Sut.GetAssetsAsync(
            Location.HCM, null, null, [MonitorCategoryId], "assetCode", false, 1, 10);

        // Assert
        result.Total.Should().Be(1);
        result.Items[0].CategoryId.Should().Be(MonitorCategoryId);
    }
}
