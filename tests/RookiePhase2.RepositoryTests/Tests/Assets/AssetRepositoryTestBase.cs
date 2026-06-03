namespace RookiePhase2.RepositoryTests.Tests.Assets;

public abstract class AssetRepositoryTestBase : IDisposable
{
    protected AppDbContext Db { get; }
    protected AssetRepository Sut { get; }

    protected static readonly Guid LaptopCategoryId =
        Guid.Parse("00000000-0000-0000-0000-000000000011");

    protected static readonly Guid MonitorCategoryId =
        Guid.Parse("00000000-0000-0000-0000-000000000012");

    protected AssetRepositoryTestBase()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        Db = new AppDbContext(options, NullLogger<AppDbContext>.Instance);
        Sut = new AssetRepository(Db);
    }

    public void Dispose() => Db.Dispose();

    protected static Category LaptopCategory() => new()
    {
        Id = LaptopCategoryId,
        Name = "Laptop",
        Prefix = "LA",
        Assets = [],
    };

    protected static Category MonitorCategory() => new()
    {
        Id = MonitorCategoryId,
        Name = "Monitor",
        Prefix = "MO",
        Assets = [],
    };

    protected Asset MakeAsset(
        Location location = Location.HCM,
        AssetState state = AssetState.Available,
        Guid? categoryId = null,
        string assetCode = "LA000001",
        string assetName = "Laptop Dell",
        DateTime? installedDate = null) => new()
    {
        Id = Guid.NewGuid(),
        AssetCode = assetCode,
        AssetName = assetName,
        CategoryId = categoryId ?? LaptopCategoryId,
        Specification = "Core i5, 8GB RAM",
        InstalledDate = installedDate ?? new DateTime(2024, 1, 1),
        State = state,
        Location = location,
    };

    protected async Task SeedAsync(params Asset[] assets)
    {
        Db.Categories.AddRange(LaptopCategory(), MonitorCategory());
        Db.Assets.AddRange(assets);
        await Db.SaveChangesAsync();
    }
}
