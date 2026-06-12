using RookiePhase2.Contracts.Responses.Users;
using RookiePhase2.Contracts.Requests.Users;
using RookiePhase2.Domain.Entities;

namespace RookiePhase2.ControllerTests.Tests.Users;

public abstract class UsersControllerTestBase
{
    protected Mock<IUserService> ServiceMock { get; } = new();
    protected UserController    Sut         { get; }

    protected UsersControllerTestBase()
    {
        Sut = new UserController(ServiceMock.Object);
    }

    protected static readonly Guid SampleId =
        Guid.Parse("00000000-0000-0000-0000-000000000099");

    protected static IPaginate<UserListItemResponse> EmptyPage() =>
        new Paginate<UserListItemResponse>(Array.Empty<UserListItemResponse>(), 1, 5, 1);

    protected static IPaginate<UserListItemResponse> PageOf(params UserListItemResponse[] items) =>
        new Paginate<UserListItemResponse>(items, 1, items.Length, 1);

    protected static GetUserDetailResponse BuildUserDetailResponse(Guid? id = null) => new()
    {
        Id = id ?? SampleId,
        StaffCode = "SD0001",
        Location = Location.HCM,
        Username = "duynv",
        FirstName = "Duy",
        LastName = "Nguyen",
        DateOfBirth = "19/05/2002",
        Gender = Gender.Male,
        JoinedDate = "25/05/2026",
        Type = Role.Staff,
    };

    protected static UserPageLookupResponse BuildUserPageLookupResponse(Guid? userId = null) => new()
    {
        UserId = userId ?? SampleId,
        Page = 3,
        PageSize = 5,
        TotalCount = 13,
        TotalPages = 3,
    };

    protected static UpdateUserRequest BuildUpdateUserRequest() => new()
    {
        DateOfBirth = "19/05/2002",
        Gender = Gender.Male,
        JoinedDate = "25/05/2026",
        Type = Role.Staff,
    };

    protected static GetUserPageLookupRequest BuildGetUserPageLookupRequest() => new()
    {
        PageSize = 5,
        Search = "duy",
        Type = Role.Staff,
        SortBy = "staffCode",
        SortDir = "desc",
    };

    protected static User BuildUserEntity() => new()
    {
        Id = SampleId,
        StaffCode = "SD0001",
        FirstName = "Duy",
        LastName = "Nguyen",
        Username = "duynv",
        PasswordHashed = "hashed-password",
        DateOfBirth = new DateTime(2002, 5, 19),
        JoinedDate = new DateTime(2026, 5, 25),
        Gender = Gender.Male,
        Role = Role.Staff,
        Location = Location.HCM,
        HasChangedPasswordFirstTime = false,
    };
}
