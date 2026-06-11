namespace RookiePhase2.RepositoryTests.Tests.Assets;

public class GetAssetsAsync_StateFilter : AssetRepositoryTestBase
{
    [Fact]
    public async Task GetAssetsAsync_StateFilter_ReturnsMatchingState()
    {
        // Arrange
        await SeedAsync(
            MakeAsset(state: AssetState.Available, assetCode: "LA000001"),
            MakeAsset(state: AssetState.NotAvailable, assetCode: "LA000002"));

        // Act
        var result = await Sut.GetAssetsAsync(
            Location.HCM, null, [AssetState.NotAvailable], null, "assetCode", false, 1, 10);

        // Assert
        result.Total.Should().Be(1);
        result.Items[0].State.Should().Be(AssetState.NotAvailable);
    }

    [Fact]
    public async Task GetAssetsAsync_MultipleStateFilter_ReturnsAnyMatchingState()
    {
        // Arrange
        await SeedAsync(
            MakeAsset(state: AssetState.Available, assetCode: "LA000001"),
            MakeAsset(state: AssetState.NotAvailable, assetCode: "LA000002"),
            MakeAsset(state: AssetState.Assigned, assetCode: "LA000003"));

        // Act
        var result = await Sut.GetAssetsAsync(
            Location.HCM, null, [AssetState.Available, AssetState.Assigned], null, "assetCode", false, 1, 10);

        // Assert
        result.Total.Should().Be(2);
        result.Items.Select(x => x.State).Should().OnlyContain(x =>
            x == AssetState.Available || x == AssetState.Assigned);
    }
}
