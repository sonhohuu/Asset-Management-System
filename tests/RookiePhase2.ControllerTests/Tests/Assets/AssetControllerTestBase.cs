using RookiePhase2.Contracts.Requests.Assets;

namespace RookiePhase2.ControllerTests.Tests.Assets;

public abstract class AssetControllerTestBase
{
    protected Mock<IAssetService> ServiceMock { get; } = new();
    protected AssetController Sut { get; }

    protected AssetControllerTestBase()
    {
        Sut = new AssetController(ServiceMock.Object);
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
}
