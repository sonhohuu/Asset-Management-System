namespace RookiePhase2.ServiceTests.Tests.Users;

public abstract class UserServiceTestBase
{
    protected static readonly Guid AdminId = Guid.Parse("00000000-0000-0000-0000-000000000001");
    protected static readonly Guid SampleId = Guid.Parse("00000000-0000-0000-0000-000000000002");

    protected Mock<IUserRepository>     RepoMock        { get; } = new();
    protected Mock<ICurrentUserService> CurrentUserMock { get; } = new();
    protected Mock<IValidatorService>   ValidatorMock   { get; } = new();
    protected Mock<IPasswordHasher>     PasswordHasher  { get; } = new();
    protected UserService               Sut             { get; }

    protected UserServiceTestBase()
    {
        CurrentUserMock.Setup(x => x.UserId).Returns(AdminId);
        CurrentUserMock.Setup(x => x.Location).Returns(Location.HCM.ToString());
        Sut = new UserService(RepoMock.Object, ValidatorMock.Object, PasswordHasher.Object, CurrentUserMock.Object);
    }

    protected static User AdminUser(Location loc = Location.HCM) => new()
    {
        Id             = Guid.Parse("00000000-0000-0000-0000-000000000001"),
        StaffCode      = "SD0001",
        FirstName      = "Admin",
        LastName       = "User",
        Username       = "adminuser",
        PasswordHashed = "hash",
        DateOfBirth    = new DateTime(1985, 1, 1),
        JoinedDate     = new DateTime(2020, 1, 1),
        Role           = Role.Admin,
        Location       = loc,
        HasChangedPasswordFirstTime = true,
    };
    protected static User ExistingUser(Location loc = Location.HCM) => new()
    {
        Id = SampleId,
        StaffCode = "SD0002",
        FirstName = "John",
        LastName = "Doe",
        Username = "johndoe",
        PasswordHashed = "hash",
        DateOfBirth = new DateTime(1990, 5, 15),
        JoinedDate = new DateTime(2022, 3, 1),
        Role = Role.Staff,
        Location = loc,
        AssignmentsReceived = new List<Assignment>(),
        HasChangedPasswordFirstTime = false,
    };

    protected static IPaginate<User> EmptyUserPage() =>
        new Paginate<User>(Array.Empty<User>(), 1, 5, 1);

    protected static IPaginate<User> UserPageOf(params User[] users) =>
        new Paginate<User>(users, 1, users.Length, 1);
}
