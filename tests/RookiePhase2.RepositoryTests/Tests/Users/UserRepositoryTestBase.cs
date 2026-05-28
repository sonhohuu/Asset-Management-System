namespace RookiePhase2.RepositoryTests.Tests.Users;

public abstract class UserRepositoryTestBase : IDisposable
{
    protected AppDbContext Db { get; }
    protected UserRepository Sut { get; }

    protected UserRepositoryTestBase()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        Db  = new AppDbContext(options, NullLogger<AppDbContext>.Instance);
        Sut = new UserRepository(Db);
    }

    public void Dispose() => Db.Dispose();

    protected User MakeUser(
        Location location  = Location.HCM,
        Role     role      = Role.Staff,
        string   firstName = "John",
        string   lastName  = "Doe",
        string?  staffCode = null,
        string   username  = "johndoe",
        DateTime? joinedDate = null) => new()
    {
        Id             = Guid.NewGuid(),
        StaffCode      = staffCode ?? $"SD{Guid.NewGuid().ToString("N")[..4].ToUpper()}",
        FirstName      = firstName,
        LastName       = lastName,
        Username       = username,
        PasswordHashed = "hash",
        DateOfBirth    = new DateTime(1990, 1, 1),
        JoinedDate     = joinedDate ?? DateTime.UtcNow,
        Role           = role,
        Location       = location,
        HasChangedPasswordFirstTime = false,
    };

    protected async Task SeedAsync(params User[] users)
    {
        Db.Users.AddRange(users);
        await Db.SaveChangesAsync();
    }
}
