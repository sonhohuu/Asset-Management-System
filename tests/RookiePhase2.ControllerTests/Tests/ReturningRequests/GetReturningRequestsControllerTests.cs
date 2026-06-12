using Microsoft.AspNetCore.Http;
using RookiePhase2.Contracts.Requests.ReturningRequests;
using RookiePhase2.Contracts.Responses.ReturningRequests;

namespace RookiePhase2.ControllerTests.Tests.ReturningRequests;

public class GetReturningRequestsControllerTests
{
    private readonly Mock<IReturningRequestService> _service = new();

    [Fact]
    public async Task ReturnsSuccessfulPaginatedResponse()
    {
        var page = new Paginate<ReturningRequestListItemResponse>
        {
            Page = 1,
            Size = 5,
            Total = 1,
            TotalPages = 1,
            Items =
            [
                new ReturningRequestListItemResponse
                {
                    Id = Guid.NewGuid(),
                    AssignmentId = Guid.NewGuid(),
                    AssetCode = "LA000001",
                    AssetName = "Laptop",
                    RequestedBy = "staff",
                    AssignedDate = new DateTime(2026, 1, 1),
                    State = ReturningRequestState.WaitingForReturning,
                },
            ],
        };
        _service
            .Setup(item => item.GetReturningRequestsAsync(
                It.IsAny<GetReturningRequestListRequest>()))
            .ReturnsAsync(page);
        var controller = new ReturningRequestsController(_service.Object);
        var request = new GetReturningRequestListRequest();

        var result = await controller.GetReturningRequests(request);

        var ok = result.Should().BeOfType<OkObjectResult>().Subject;
        var response = ok.Value.Should().BeOfType<ApiResponse<object>>().Subject;
        response.Success.Should().BeTrue();
        response.Data.Should().BeSameAs(page);
        _service.Verify(
            item => item.GetReturningRequestsAsync(request),
            Times.Once);
    }

    [Fact]
    public async Task ForwardsAllQueryValues()
    {
        var request = new GetReturningRequestListRequest
        {
            Page = 2,
            PageSize = 10,
            Search = "laptop",
            States =
            [
                ReturningRequestState.WaitingForReturning,
                ReturningRequestState.Completed,
            ],
            ReturnedDate = new DateTime(2026, 6, 9),
            SortBy = "returnedDate",
            SortDir = "asc",
        };
        _service
            .Setup(item => item.GetReturningRequestsAsync(request))
            .ReturnsAsync(new Paginate<ReturningRequestListItemResponse>());
        var controller = new ReturningRequestsController(_service.Object);

        await controller.GetReturningRequests(request);

        _service.Verify(item => item.GetReturningRequestsAsync(
            It.Is<GetReturningRequestListRequest>(value =>
                value.Page == 2 &&
                value.PageSize == 10 &&
                value.Search == "laptop" &&
                value.States!.SequenceEqual(request.States) &&
                value.ReturnedDate == new DateTime(2026, 6, 9) &&
                value.SortBy == "returnedDate" &&
                value.SortDir == "asc")),
            Times.Once);
    }

    [Fact]
    public async Task CancelReturningRequest_WhenSuccess_ReturnsNoContent()
    {
        var returningRequestId = Guid.NewGuid();
        _service
            .Setup(item => item.CancelReturningRequest(returningRequestId))
            .ReturnsAsync(TResult.Success());
        var controller = new ReturningRequestsController(_service.Object);

        var result = await controller.CancelReturningRequest(returningRequestId);

        result.Should().BeOfType<NoContentResult>();
        _service.Verify(item => item.CancelReturningRequest(returningRequestId), Times.Once);
    }

    [Fact]
    public async Task CreateReturningRequest_WhenSuccess_ReturnsCreated()
    {
        var assignmentId = Guid.NewGuid();
        _service
            .Setup(item => item.CreateReturningRequest(assignmentId))
            .ReturnsAsync(TResult.Success());
        var controller = new ReturningRequestsController(_service.Object);

        var result = await controller.CreateReturningRequest(assignmentId);

        result.Should().BeOfType<StatusCodeResult>()
            .Which.StatusCode.Should().Be(StatusCodes.Status201Created);
        _service.Verify(item => item.CreateReturningRequest(assignmentId), Times.Once);
    }

    [Fact]
    public async Task CancelReturningRequest_WhenNotFound_ReturnsNotFound()
    {
        var returningRequestId = Guid.NewGuid();
        _service
            .Setup(item => item.CancelReturningRequest(returningRequestId))
            .ReturnsAsync(TResult.Failure("Returning request not found.", ErrorCodes.NOT_FOUND));
        var controller = new ReturningRequestsController(_service.Object);

        var result = await controller.CancelReturningRequest(returningRequestId);

        var notFound = result.Should().BeOfType<NotFoundObjectResult>().Subject;
        var response = notFound.Value.Should().BeOfType<ApiResponse<object>>().Subject;
        response.Success.Should().BeFalse();
        response.ErrorCode.Should().Be(ErrorCodes.NOT_FOUND.ToString());
    }
}
