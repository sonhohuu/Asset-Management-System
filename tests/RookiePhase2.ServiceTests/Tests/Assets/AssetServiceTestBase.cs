using RookiePhase2.Contracts.Requests.Assets;

namespace RookiePhase2.ServiceTests.Tests.Assets;

public abstract class AssetServiceTestBase
{
    protected Mock<IAssetRepository> RepoMock { get; } = new();
    protected Mock<ICategoryRepository> CategoryRepoMock { get; } = new();
    protected Mock<IValidatorService> ValidatorMock { get; } = new();
    protected Mock<ICurrentUserService> CurrentUserMock { get; } = new();
    protected AssetService Sut { get; }

    protected AssetServiceTestBase()
    {
        CurrentUserMock.Setup(x => x.Location).Returns(Location.HCM.ToString());
        Sut = new AssetService(RepoMock.Object, CategoryRepoMock.Object, ValidatorMock.Object, CurrentUserMock.Object);
    }

    protected static readonly Guid SampleId =
        Guid.Parse("00000000-0000-0000-0000-000000000099");

    protected static readonly Guid CategoryId =
        Guid.Parse("00000000-0000-0000-0000-000000000011");

    protected static Category ExistingCategory(Guid? id = null) => new()
    {
        Id = id ?? CategoryId,
        Name = "Laptop",
        Prefix = "LA",
    };

    protected static Asset ExistingAsset(Guid? id = null) => new()
    {
        Id = id ?? SampleId,
        AssetCode = "LA000001",
        AssetName = "Laptop Dell XPS",
        CategoryId = CategoryId,
        Category = ExistingCategory(),
        Specification = "Core i7, 16GB RAM",
        InstalledDate = new DateTime(2023, 1, 10),
        State = AssetState.Available,
        Location = Location.HCM,
        HistoricalAssignments = new List<Assignment>()
    };

    protected static IPaginate<Asset> EmptyAssetPage() =>
        new Paginate<Asset>(Array.Empty<Asset>(), 1, 5, 1);

    protected static IPaginate<Asset> AssetPageOf(params Asset[] assets) =>
        new Paginate<Asset>(assets, 1, assets.Length, 1);

    protected static CreateAssetRequest ValidCreateRequest(Guid? categoryId = null) => new()
    {
        AssetName = "Laptop HP Elitebook",
        CategoryId = categoryId ?? CategoryId,
        Specification = "Core i5, 8GB RAM, 256 SSD",
        InstalledDate = new DateTime(2024, 3, 15),
        State = AssetState.Available,
    };

    protected static UpdateAssetRequest ValidRequest(Guid? id = null) => new()
    {
        Id = id ?? SampleId,
        Name = "Laptop HP Elitebook",
        Specification = "Core i5, 8GB RAM, 256 SSD",
        InstalledDate = new DateTime(2024, 3, 15),
        State = AssetState.Available,
    };

    protected static UpdateAssetRequest ValidRequestWith(
        Guid? id = null,
        string? name = null,
        string? specification = null,
        DateTime? installedDate = null,
        bool useDefaultDate = false,
        AssetState? state = null)
    {
        var r = ValidRequest(id);
        if (id.HasValue) r.Id = id.Value;
        if (name != null) r.Name = name;
        if (specification != null) r.Specification = specification;
        if (installedDate.HasValue) r.InstalledDate = installedDate.Value;
        if (useDefaultDate) r.InstalledDate = default;
        if (state.HasValue) r.State = state.Value;
        return r;
    }
}
