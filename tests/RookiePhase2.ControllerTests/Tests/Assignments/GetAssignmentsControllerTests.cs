using RookiePhase2.Contracts.Requests.Assignments;
using RookiePhase2.Contracts.Responses.Assignments;

namespace RookiePhase2.ControllerTests.Tests.Assignments;

public class GetAssignmentsControllerTests
{
    private readonly Mock<IAssignmentService> _serviceMock = new();

    [Fact]
    public async Task GetAssignments_ReturnsSuccessfulPaginatedResponse()
    {
        var page = new Paginate<AssignmentListItemResponse>
        {
            Page = 1,
            Size = 5,
            Total = 1,
            TotalPages = 1,
            Items =
            [
                new AssignmentListItemResponse
                {
                    Id = Guid.NewGuid(),
                    AssetCode = "LA000001",
                    AssetName = "Laptop",
                    AssignedTo = "staff",
                    AssignedBy = "admin",
                    AssignedDate = new DateTime(2024, 1, 1),
                    State = AssignmentState.Accepted,
                },
            ],
        };
        _serviceMock
            .Setup(s => s.GetAssignmentsAsync(It.IsAny<GetAssignmentListRequest>()))
            .ReturnsAsync(page);
        var controller = new AssignmentsController(_serviceMock.Object);
        var request = new GetAssignmentListRequest();

        var result = await controller.GetAssignments(request);

        var ok = result.Should().BeOfType<OkObjectResult>().Subject;
        var response = ok.Value.Should().BeOfType<ApiResponse<object>>().Subject;
        response.Success.Should().BeTrue();
        response.Data.Should().BeSameAs(page);
        _serviceMock.Verify(s => s.GetAssignmentsAsync(request), Times.Once);
    }

    [Fact]
    public async Task GetAssignments_ForwardsAllQueryValues()
    {
        var request = new GetAssignmentListRequest
        {
            Page = 2,
            PageSize = 10,
            Search = "laptop",
            States =
            [
                AssignmentState.Accepted,
                AssignmentState.WaitingForAcceptance,
            ],
            AssignedDate = new DateTime(2024, 3, 15),
            SortBy = "assetName",
            SortDir = "asc",
        };
        _serviceMock
            .Setup(s => s.GetAssignmentsAsync(request))
            .ReturnsAsync(new Paginate<AssignmentListItemResponse>());
        var controller = new AssignmentsController(_serviceMock.Object);

        await controller.GetAssignments(request);

        _serviceMock.Verify(s => s.GetAssignmentsAsync(
            It.Is<GetAssignmentListRequest>(r =>
                r.Page == 2 &&
                r.PageSize == 10 &&
                r.Search == "laptop" &&
                r.States!.SequenceEqual(request.States) &&
                r.AssignedDate == new DateTime(2024, 3, 15) &&
                r.SortBy == "assetName" &&
                r.SortDir == "asc")),
            Times.Once);
    }

    [Fact]
    public async Task GetAssignments_EmptyPage_ReturnsOk()
    {
        _serviceMock
            .Setup(s => s.GetAssignmentsAsync(It.IsAny<GetAssignmentListRequest>()))
            .ReturnsAsync(new Paginate<AssignmentListItemResponse>
            {
                Page = 1,
                Size = 5,
                Total = 0,
                TotalPages = 0,
                Items = [],
            });
        var controller = new AssignmentsController(_serviceMock.Object);

        var result = await controller.GetAssignments(new GetAssignmentListRequest());

        result.Should().BeOfType<OkObjectResult>();
    }
}
