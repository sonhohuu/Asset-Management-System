using RookiePhase2.Contracts.Requests.ReturningRequests;

namespace RookiePhase2.ServiceTests.Tests.ReturningRequests;

public class ReturningRequestServiceTests
{
    private readonly Mock<IReturningRequestRepository> _repository = new();
    private readonly Mock<ICurrentUserService> _currentUser = new();

    [Fact]
    public async Task ResolvesLocationTrimsSearchAndParsesSortDirection()
    {
        _currentUser.Setup(item => item.Location).Returns("HCM");
        _repository
            .Setup(item => item.GetReturningRequestsAsync(
                Location.HCM,
                "laptop",
                It.IsAny<List<ReturningRequestState>?>(),
                It.IsAny<DateTime?>(),
                "assetCode",
                true,
                2,
                10))
            .ReturnsAsync(new Paginate<ReturningRequest>());
        var sut = new ReturningRequestService(
            _repository.Object,
            _currentUser.Object);
        var request = new GetReturningRequestListRequest
        {
            Search = "  laptop  ",
            SortBy = "assetCode",
            SortDir = "DeSc",
            Page = 2,
            PageSize = 10,
        };

        await sut.GetReturningRequestsAsync(request);

        _repository.VerifyAll();
    }

    [Fact]
    public async Task MapsItemsAndNullableCompletedFields()
    {
        _currentUser.Setup(item => item.Location).Returns("HCM");
        var waiting = BuildEntity("LA000001", null, null);
        var completed = BuildEntity(
            "LA000002",
            "admin",
            new DateTime(2026, 6, 9, 14, 30, 0));
        var page = new Paginate<ReturningRequest>
        {
            Page = 1,
            Size = 5,
            Total = 2,
            TotalPages = 1,
            Items = [waiting, completed],
        };
        _repository
            .Setup(item => item.GetReturningRequestsAsync(
                Location.HCM, null, null, null, "createdDate", true, 1, 5))
            .ReturnsAsync(page);
        var sut = new ReturningRequestService(
            _repository.Object,
            _currentUser.Object);

        var result = await sut.GetReturningRequestsAsync(
            new GetReturningRequestListRequest());

        result.Should().BeEquivalentTo(new
        {
            Page = 1,
            Size = 5,
            Total = 2,
            TotalPages = 1,
        });
        result.Items[0].Should().BeEquivalentTo(new
        {
            waiting.Id,
            waiting.AssignmentId,
            AssetCode = "LA000001",
            AssetName = "Laptop LA000001",
            RequestedBy = "requester",
            waiting.Assignment.AssignedDate,
            AcceptedBy = (string?)null,
            ReturnedDate = (DateTime?)null,
            waiting.State,
        });
        result.Items[1].AcceptedBy.Should().Be("admin");
        result.Items[1].ReturnedDate.Should().Be(
            new DateTime(2026, 6, 9, 14, 30, 0));
    }

    [Fact]
    public async Task InvalidCurrentLocationThrows()
    {
        _currentUser.Setup(item => item.Location).Returns("invalid");
        var sut = new ReturningRequestService(
            _repository.Object,
            _currentUser.Object);

        var action = () => sut.GetReturningRequestsAsync(
            new GetReturningRequestListRequest());

        await action.Should().ThrowAsync<NotFoundException>()
            .WithMessage("Admin location not found.");
    }

    private static ReturningRequest BuildEntity(
        string assetCode,
        string? acceptedBy,
        DateTime? returnedDate)
    {
        var requester = new User { Username = "requester" };
        var assignment = new Assignment
        {
            Asset = new Asset
            {
                AssetCode = assetCode,
                AssetName = $"Laptop {assetCode}",
            },
            AssignedDate = new DateTime(2026, 1, 1),
            ReturnedDate = returnedDate,
        };

        return new ReturningRequest
        {
            Id = Guid.NewGuid(),
            AssignmentId = Guid.NewGuid(),
            Assignment = assignment,
            RequestedByUser = requester,
            AcceptedByUser = acceptedBy == null
                ? null
                : new User { Username = acceptedBy },
            State = acceptedBy == null
                ? ReturningRequestState.WaitingForReturning
                : ReturningRequestState.Completed,
        };
    }
}
