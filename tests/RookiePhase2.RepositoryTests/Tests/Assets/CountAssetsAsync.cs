namespace RookiePhase2.RepositoryTests.Tests.Assets;

public class CountAssetsAsync : AssetRepositoryTestBase
{
    [Fact]
    public async Task CountAssetsAsync_WhenAssetsExist_ReturnsTotalCount()
    {
        // Arrange
        await SeedAsync(
            MakeAsset(assetCode: "LA000001"),
            MakeAsset(assetCode: "LA000002"),
            MakeAsset(assetCode: "LA000003"));

        // Act
        var result = await Sut.CountAssetsAsync();

        // Assert
        result.Should().Be(3);
    }
}
