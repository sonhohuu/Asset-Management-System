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

    protected static User MakeUser(string username = "johndoe") => new()
    {
        Id = Guid.NewGuid(),
        StaffCode = $"SD{Guid.NewGuid().ToString("N")[..4].ToUpper()}",
        FirstName = "John",
        LastName = "Doe",
        Username = username,
        PasswordHashed = "hash",
        DateOfBirth = new DateTime(1990, 1, 1),
        JoinedDate = DateTime.UtcNow,
        Role = Role.Staff,
        Location = Location.HCM,
    };

    protected Asset MakeAsset(string assetCode = "LA000001") => new()
    {
        Id = Guid.NewGuid(),
        AssetCode = assetCode,
        AssetName = "Laptop Dell XPS",
        CategoryId = LaptopCategoryId,
        Specification = "Core i7, 16GB RAM",
        InstalledDate = new DateTime(2024, 1, 1),
        State = AssetState.Assigned,
        Location = Location.HCM,
    };

    protected Assignment MakeAssignment(Asset asset, User assignedTo, User assignedBy, string? note = "Handle with care") => new()
    {
        Id = Guid.NewGuid(),
        AssetId = asset.Id,
        AssignedToUserId = assignedTo.Id,
        AssignedByUserId = assignedBy.Id,
        AssignedDate = new DateTime(2026, 1, 10),
        State = AssignmentState.WaitingForAcceptance,
        Note = note,
    };

    protected async Task SeedAsync(User assignedTo, User assignedBy, Asset asset, Assignment assignment)
    {
        Db.Categories.Add(LaptopCategory());
        Db.Users.AddRange(assignedTo, assignedBy);
        Db.Assets.Add(asset);
        Db.Assignments.Add(assignment);
        await Db.SaveChangesAsync();
    }
}
