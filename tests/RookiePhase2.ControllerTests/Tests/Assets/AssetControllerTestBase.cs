using RookiePhase2.Contracts.Requests.Assets;
using RookiePhase2.Contracts.Responses.Assets;

namespace RookiePhase2.ControllerTests.Tests.Assets;

public abstract class AssetControllerTestBase
{
    protected Mock<IAssetService> ServiceMock { get; } = new();
    protected Mock<IAssignmentService> AssignmentMock { get; } = new();
    protected AssetController Sut { get; }

    protected AssetControllerTestBase()
    {
        Sut = new AssetController(ServiceMock.Object, AssignmentMock.Object);
    }

    protected static readonly Guid SampleId =
        Guid.Parse("00000000-0000-0000-0000-000000000099");

    protected static UpdateAssetRequest BuildUpdateAssetRequest(Guid? id = null) => new()
    {
        Id = id ?? SampleId,
        Name = "Laptop HP Elitebook",
        Specification = "Core i5, 8GB RAM, 256 SSD",
        InstalledDate = new DateTime(2024, 3, 15),
        State = AssetState.Available,
    };

    protected static CreateAssetRequest BuildCreateAssetRequest(Guid? categoryId = null) => new()
    {
        AssetName = "Laptop HP Elitebook",
        CategoryId = categoryId ?? Guid.Parse("00000000-0000-0000-0000-000000000011"),
        Specification = "Core i5, 8GB RAM, 256 SSD",
        InstalledDate = new DateTime(2024, 3, 15),
        State = AssetState.Available,
    };

    protected static AssetDetailResponse BuildAssetDetailResponse(Guid? id = null) => new()
    {
        Id = id ?? SampleId,
        AssetCode = "LA000001",
        AssetName = "Laptop HP Elitebook",
        CategoryId = Guid.Parse("00000000-0000-0000-0000-000000000011"),
        CategoryName = "Laptop",
        Specification = "Core i5, 8GB RAM, 256 SSD",
        InstalledDate = new DateTime(2024, 3, 15),
        State = AssetState.Available,
        Location = "HCM",
    };

    protected static IPaginate<AssetListItemResponse> EmptyPage() =>
        new Paginate<AssetListItemResponse>(Array.Empty<AssetListItemResponse>(), 1, 5, 1);

    protected static IPaginate<AssetListItemResponse> PageOf(params AssetListItemResponse[] items) =>
        new Paginate<AssetListItemResponse>(items, 1, items.Length, 1);
}
