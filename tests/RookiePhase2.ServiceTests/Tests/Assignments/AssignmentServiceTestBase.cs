using RookiePhase2.Contracts.Requests.Assignments;

namespace RookiePhase2.ServiceTests.Tests.Assignments;

public abstract class AssignmentServiceTestBase
{
    protected Mock<IAssetRepository> AssetRepoMock { get; } = new();
    protected Mock<IUserRepository> UserRepoMock { get; } = new();
    protected Mock<IAssignmentRepository> AssignmentRepoMock { get; } = new();
    protected Mock<IValidatorService> ValidatorMock { get; } = new();
    protected Mock<ICurrentUserService> CurrentUserMock { get; } = new();
    protected AssignmentService Sut { get; }

    protected AssignmentServiceTestBase()
    {
        CurrentUserMock.Setup(x => x.UserId).Returns(AdminUserId);
        Sut = new AssignmentService(
            AssetRepoMock.Object,
            UserRepoMock.Object,
            AssignmentRepoMock.Object,
            ValidatorMock.Object,
            CurrentUserMock.Object);
    }

    protected static readonly Guid SampleAssetId =
        Guid.Parse("00000000-0000-0000-0000-000000000001");

    protected static readonly Guid SampleUserId =
        Guid.Parse("00000000-0000-0000-0000-000000000002");

    protected static readonly Guid AdminUserId =
        Guid.Parse("00000000-0000-0000-0000-000000000099");

    protected static Asset ExistingAsset(Guid? id = null) => new()
    {
        Id = id ?? SampleAssetId,
        AssetCode = "LA000001",
        AssetName = "Laptop Dell XPS",
        Specification = "Core i7, 16GB RAM",
        InstalledDate = new DateTime(2023, 1, 10),
        State = AssetState.Available,
        Location = Location.HCM,
    };

    /// <summary>Admin user — the one currently logged in (AssignedBy).</summary>
    protected static User ExistingAdminUser(Guid? id = null) => new()
    {
        Id = id ?? AdminUserId,
        Username = "admin",
        FirstName = "Admin",
        LastName = "User",
    };

    /// <summary>Regular user — the one being assigned to (AssignedTo).</summary>
    protected static User ExistingUser(Guid? id = null) => new()
    {
        Id = id ?? SampleUserId,
        Username = "johndoe",
        FirstName = "John",
        LastName = "Doe",
    };

    protected static CreateAssignmentRequest ValidRequest() => new()
    {
        AssetId = SampleAssetId,
        AssignedToUserId = SampleUserId,
        AssignedDate = DateTime.UtcNow.Date.AddDays(1),
        Note = "Please handle with care",
    };

    protected static CreateAssignmentRequest ValidRequestWith(
        Guid? assetId = null,
        Guid? assignedToUserId = null,
        DateTime? assignedDate = null,
        bool useDefaultDate = false,
        string? note = null)
    {
        var r = ValidRequest();
        if (assetId.HasValue) r.AssetId = assetId.Value;
        if (assignedToUserId.HasValue) r.AssignedToUserId = assignedToUserId.Value;
        if (assignedDate.HasValue) r.AssignedDate = assignedDate.Value;
        if (useDefaultDate) r.AssignedDate = default;
        if (note != null) r.Note = note;
        return r;
    }

    /// <summary>
    /// Sets up the three repo lookups needed for a fully successful flow.
    /// </summary>
    protected void SetupHappyPath()
    {
        UserRepoMock.Setup(r => r.GetUserByIdAsync(AdminUserId))
                    .ReturnsAsync(ExistingAdminUser());
        AssetRepoMock.Setup(r => r.GetAssetByIdAsync(SampleAssetId))
                     .ReturnsAsync(ExistingAsset());
        UserRepoMock.Setup(r => r.GetUserByIdAsync(SampleUserId))
                    .ReturnsAsync(ExistingUser());
    }
}
