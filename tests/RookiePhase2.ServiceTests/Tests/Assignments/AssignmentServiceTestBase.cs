using RookiePhase2.Contracts.Requests.Assignments;
using System.Diagnostics.CodeAnalysis;

namespace RookiePhase2.ServiceTests.Tests.Assignments;

[ExcludeFromCodeCoverage]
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

    protected static readonly Guid SampleAssignmentId =
        Guid.Parse("00000000-0000-0000-0000-000000000010");

    protected static readonly Guid SampleAssetId =
        Guid.Parse("00000000-0000-0000-0000-000000000001");

    protected static readonly Guid SampleUserId =
        Guid.Parse("00000000-0000-0000-0000-000000000002");

    protected static readonly Guid AdminUserId =
        Guid.Parse("00000000-0000-0000-0000-000000000099");

    protected static Asset ExistingAsset(
        AssetState state = AssetState.Available) => new()
        {
            Id = SampleAssetId,
            AssetCode = "LA000001",
            AssetName = "Laptop Dell XPS",
            Specification = "Core i7, 16GB RAM",
            InstalledDate = new DateTime(2023, 1, 10),
            State = state,
            Location = Location.HCM,
        };

    // Overload dùng khi test cần asset với Id khác (e.g. PersistsChanges)
    protected static Asset ExistingAsset(Guid id, AssetState state = AssetState.Available) => new()
    {
        Id = id,
        AssetCode = "LA000002",
        AssetName = "Laptop HP Elitebook",
        Specification = "Core i5, 8GB RAM",
        InstalledDate = new DateTime(2023, 6, 1),
        State = state,
        Location = Location.HCM,
    };

    protected static User ExistingUser() => new()
    {
        Id = SampleUserId,
        Username = "johndoe",
        FirstName = "John",
        LastName = "Doe",
    };

    // Overload dùng khi test cần user với Id khác
    protected static User ExistingUser(Guid id) => new()
    {
        Id = id,
        Username = "janedoe",
        FirstName = "Jane",
        LastName = "Doe",
    };

    // ── Create helpers ────────────────────────────────────────────────────

    protected static CreateAssignmentRequest ValidCreateRequest() => new()
    {
        AssetId = SampleAssetId,
        AssignedToUserId = SampleUserId,
        AssignedDate = DateTime.UtcNow.Date.AddDays(1),
        Note = "Please handle with care",
    };

    protected static CreateAssignmentRequest ValidCreateRequestWith(
        Guid? assetId = null,
        Guid? assignedToUserId = null,
        DateTime? assignedDate = null,
        bool useDefaultDate = false,
        string? note = null)
    {
        var r = ValidCreateRequest();
        if (assetId.HasValue) r.AssetId = assetId.Value;
        if (assignedToUserId.HasValue) r.AssignedToUserId = assignedToUserId.Value;
        if (assignedDate.HasValue) r.AssignedDate = assignedDate.Value;
        if (useDefaultDate) r.AssignedDate = default;
        if (note != null) r.Note = note;
        return r;
    }

    // ── Create happy path ─────────────────────────────────────────────────

    protected void SetupCreateHappyPath()
    {
        AssetRepoMock.Setup(r => r.GetAssetByIdAsync(SampleAssetId))
                     .ReturnsAsync(ExistingAsset(AssetState.Available));
        UserRepoMock.Setup(r => r.GetUserByIdAsync(SampleUserId))
                    .ReturnsAsync(ExistingUser());
    }
}
