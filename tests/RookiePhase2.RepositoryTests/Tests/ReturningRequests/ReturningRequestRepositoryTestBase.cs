namespace RookiePhase2.RepositoryTests.Tests.ReturningRequests;

public abstract class ReturningRequestRepositoryTestBase : IDisposable
{
    protected AppDbContext Db { get; }
    protected ReturningRequestRepository Sut { get; }

    private static readonly Guid CategoryId =
        Guid.Parse("00000000-0000-0000-0000-000000000011");

    protected ReturningRequestRepositoryTestBase()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        Db = new AppDbContext(options, NullLogger<AppDbContext>.Instance);
        Sut = new ReturningRequestRepository(Db);
    }

    public void Dispose() => Db.Dispose();

    protected static User MakeUser(
        string username,
        Location location = Location.HCM,
        Role role = Role.Staff) => new()
        {
            Id = Guid.NewGuid(),
            StaffCode = $"SD{Guid.NewGuid().ToString("N")[..4].ToUpper()}",
            FirstName = username,
            LastName = "User",
            Username = username,
            PasswordHashed = "hash",
            DateOfBirth = new DateTime(1990, 1, 1),
            JoinedDate = new DateTime(2020, 1, 1),
            Role = role,
            Location = location,
        };

    protected static ReturningRequest MakeRequest(
        string assetCode,
        string assetName,
        string requestedBy,
        DateTime assignedDate,
        ReturningRequestState state = ReturningRequestState.WaitingForReturning,
        Location location = Location.HCM,
        string? acceptedBy = null,
        DateTime? returnedDate = null,
        DateTime? createdAt = null)
    {
        var requester = MakeUser(requestedBy, location);
        var assigner = MakeUser($"admin-{assetCode}", location, Role.Admin);
        var accepter = acceptedBy == null
            ? null
            : MakeUser(acceptedBy, location, Role.Admin);
        var asset = new Asset
        {
            Id = Guid.NewGuid(),
            AssetCode = assetCode,
            AssetName = assetName,
            CategoryId = CategoryId,
            Specification = "Specification",
            InstalledDate = new DateTime(2020, 1, 1),
            State = AssetState.Assigned,
            Location = location,
        };
        var assignment = new Assignment
        {
            Id = Guid.NewGuid(),
            AssetId = asset.Id,
            Asset = asset,
            AssignedToUserId = requester.Id,
            AssignedToUser = requester,
            AssignedByUserId = assigner.Id,
            AssignedByUser = assigner,
            AssignedDate = assignedDate,
            ReturnedDate = returnedDate,
            State = AssignmentState.WaitingForReturning,
            Note = "Return requested",
            CreatedAtUtc = assignedDate,
        };

        return new ReturningRequest
        {
            Id = Guid.NewGuid(),
            AssignmentId = assignment.Id,
            Assignment = assignment,
            RequestedByUserId = requester.Id,
            RequestedByUser = requester,
            AcceptedByUserId = accepter?.Id,
            AcceptedByUser = accepter,
            State = state,
            CreatedAtUtc = createdAt ?? assignedDate,
        };
    }

    protected async Task SeedAsync(params ReturningRequest[] requests)
    {
        Db.Categories.Add(new Category
        {
            Id = CategoryId,
            Name = "Laptop",
            Prefix = "LA",
            Assets = [],
        });

        Db.ReturningRequests.AddRange(requests);
        await Db.SaveChangesAsync();
        Db.ChangeTracker.Clear();
    }
}
