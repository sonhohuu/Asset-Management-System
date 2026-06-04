namespace RookiePhase2.RepositoryTests.Tests.Assets;

public class GetAssetByIdAsync : AssetRepositoryTestBase
{
    [Fact]
    public async Task GetAssetByIdAsync_ExistingAsset_ReturnsAsset()
    {
        // Arrange
        var asset = MakeAsset(assetCode: "LA000001");
        await SeedAsync(asset);

        // Act
        var result = await Sut.GetAssetByIdAsync(asset.Id);

        // Assert
        result.Should().NotBeNull();
        result!.AssetCode.Should().Be("LA000001");
    }

    [Fact]
    public async Task GetAssetByIdAsync_ExistingAsset_IncludesCategory()
    {
        // Arrange
        var asset = MakeAsset(assetCode: "LA000001");
        await SeedAsync(asset);
        Db.ChangeTracker.Clear();

        // Act
        var result = await Sut.GetAssetByIdAsync(asset.Id);

        // Assert
        result.Should().NotBeNull();
        result!.Category.Should().NotBeNull();
        result.Category.Name.Should().Be("Laptop");
    }

    [Fact]
    public async Task GetAssetByIdAsync_UnknownId_ReturnsNull()
    {
        // Arrange
        await SeedAsync(MakeAsset(assetCode: "LA000001"));

        // Act
        var result = await Sut.GetAssetByIdAsync(Guid.NewGuid());

        // Assert
        result.Should().BeNull();
    }

}
