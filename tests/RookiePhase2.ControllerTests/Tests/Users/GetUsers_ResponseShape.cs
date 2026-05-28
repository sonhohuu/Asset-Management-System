using RookiePhase2.Contracts.Requests.Users;
using RookiePhase2.Contracts.Responses.Users;

namespace RookiePhase2.ControllerTests.Tests.Users;

public class GetUsers_ResponseShape : UsersControllerTestBase
{
    [Fact]
    public async Task GetUsers_ServiceReturnsPaginatedData_Returns200WithSuccessTrue()
    {
        // Arrange
        var items = PageOf(
            new UserListItemResponse { StaffCode = "SD0001", FullName = "Alice Smith" },
            new UserListItemResponse { StaffCode = "SD0002", FullName = "Bob Jones" });
        ServiceMock.Setup(s => s.GetUsersAsync(It.IsAny<GetUserListRequest>()))
            .ReturnsAsync(items);
        var request = new GetUserListRequest();

        // Act
        var result = await Sut.GetUsers(request);

        // Assert
        var ok   = result.Should().BeOfType<OkObjectResult>().Subject;
        var body = ok.Value.Should().BeOfType<ApiResponse<object>>().Subject;
        body.Success.Should().BeTrue();
    }

    [Fact]
    public async Task GetUsers_ServiceReturnsEmptyPage_Returns200()
    {
        // Arrange
        ServiceMock.Setup(s => s.GetUsersAsync(It.IsAny<GetUserListRequest>()))
            .ReturnsAsync(EmptyPage());
        var request = new GetUserListRequest();

        // Act
        var result = await Sut.GetUsers(request);

        // Assert
        var ok = result.Should().BeOfType<OkObjectResult>().Subject;
        ok.StatusCode.Should().Be(200);
    }

    [Fact]
    public async Task GetUsers_AllQueryParamsProvided_ForwardsExactParamsToService()
    {
        // Arrange
        ServiceMock.Setup(s => s.GetUsersAsync(It.IsAny<GetUserListRequest>()))
            .ReturnsAsync(EmptyPage());
        var request = new GetUserListRequest
        {
            Search   = "alice",
            Type     = Role.Staff,
            SortBy   = "StaffCode",
            SortDir  = "asc",
            Page     = 3,
            PageSize = 5,
        };

        // Act
        await Sut.GetUsers(request);

        // Assert
        ServiceMock.Verify(s => s.GetUsersAsync(
            It.Is<GetUserListRequest>(r =>
                r.Search   == "alice"     &&
                r.Type     == Role.Staff  &&
                r.SortBy   == "StaffCode" &&
                r.SortDir  == "asc"       &&
                r.Page     == 3           &&
                r.PageSize == 5)),
            Times.Once);
    }
}
