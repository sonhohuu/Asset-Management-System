namespace RookiePhase2.RepositoryTests.Tests.Assets;

public class AnyAsync : AssetRepositoryTestBase
{
    [Fact]
    public async Task AnyAsync_WhenAssetsExist_ReturnsTrue()
    {
        // Arrange
        await SeedAsync(MakeAsset(assetCode: "LA000001"));

        // Act
        var result = await Sut.AnyAsync();

        // Assert
        result.Should().BeTrue();
    }

    [Fact]
    public async Task AnyAsync_WhenNoAssetsExist_ReturnsFalse()
    {
        // Act
        var result = await Sut.AnyAsync();

        // Assert
        result.Should().BeFalse();
    }
}
