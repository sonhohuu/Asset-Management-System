using RookiePhase2.Contracts.Responses.Users;

namespace RookiePhase2.ControllerTests.Tests.Users;

public abstract class UsersControllerTestBase
{
    protected Mock<IUserService> ServiceMock { get; } = new();
    protected UserController    Sut         { get; }

    protected UsersControllerTestBase()
    {
        Sut = new UserController(ServiceMock.Object);
    }

    protected static IPaginate<UserListItemResponse> EmptyPage() =>
        new Paginate<UserListItemResponse>(Array.Empty<UserListItemResponse>(), 1, 5, 1);

    protected static IPaginate<UserListItemResponse> PageOf(params UserListItemResponse[] items) =>
        new Paginate<UserListItemResponse>(items, 1, items.Length, 1);
}
