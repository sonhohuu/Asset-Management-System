namespace RookiePhase2.RepositoryTests.Tests.Assignments;

public abstract class AssignmentRepositoryTestBase : IDisposable
{
    protected AppDbContext Db { get; }
    protected AssignmentRepository Sut { get; }

    protected static readonly Guid LaptopCategoryId =
        Guid.Parse("00000000-0000-0000-0000-000000000011");

    protected AssignmentRepositoryTestBase()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        Db = new AppDbContext(options, NullLogger<AppDbContext>.Instance);
        Sut = new AssignmentRepository(Db);
    }

    public void Dispose() => Db.Dispose();

    protected static Category LaptopCategory() => new()
    {
        Id = LaptopCategoryId,
        Name = "Laptop",
        Prefix = "LA",
        Assets = [],
    };

    protected static User MakeUser(
        string username = "johndoe",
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

    protected Asset MakeAsset(
        string assetCode = "LA000001",
        string assetName = "Laptop Dell XPS",
        Location location = Location.HCM) => new()
        {
            Id = Guid.NewGuid(),
            AssetCode = assetCode,
            AssetName = assetName,
            CategoryId = LaptopCategoryId,
            Specification = "Core i7, 16GB RAM",
            InstalledDate = new DateTime(2024, 1, 1),
            State = AssetState.Assigned,
            Location = location,
        };

    protected static Assignment MakeAssignment(
        Asset asset,
        User assignedTo,
        User assignedBy,
        DateTime? assignedDate = null,
        AssignmentState state = AssignmentState.WaitingForAcceptance,
        string? note = "Handle with care") => new()
        {
            Id = Guid.NewGuid(),
            AssetId = asset.Id,
            Asset = asset,
            AssignedToUserId = assignedTo.Id,
            AssignedToUser = assignedTo,
            AssignedByUserId = assignedBy.Id,
            AssignedByUser = assignedBy,
            AssignedDate = assignedDate ?? new DateTime(2026, 1, 10),
            State = state,
            Note = note,
            CreatedAtUtc = assignedDate ?? new DateTime(2026, 1, 10),
        };

    protected async Task SeedAsync(params Assignment[] assignments)
    {
        Db.Categories.Add(LaptopCategory());

        var assets = assignments
            .Select(a => a.Asset)
            .Where(a => a != null)
            .Distinct()
            .ToList();

        var users = assignments
            .SelectMany(a => new[]
            {
                a.AssignedToUser,
                a.AssignedByUser
            })
            .Where(u => u != null)
            .Distinct()
            .ToList();

        Db.Users.AddRange(users!);
        Db.Assets.AddRange(assets!);
        Db.Assignments.AddRange(assignments);

        await Db.SaveChangesAsync();
        Db.ChangeTracker.Clear();
    }
}