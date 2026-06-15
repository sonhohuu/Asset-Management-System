using RookiePhase2.Contracts.Requests.ReturningRequests;
using RookiePhase2.Services.Common.Constants;

namespace RookiePhase2.ServiceTests.Tests.ReturningRequests;

public class ReturningRequestServiceTests
{
    private readonly Mock<IReturningRequestRepository> _repository = new();
    private readonly Mock<ICurrentUserService> _currentUser = new();
    private readonly Mock<IAssignmentRepository> _assignmentRepository = new();
    private readonly ReturningRequestService _service;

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
        var sut = BuildSut();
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
        var sut = BuildSut();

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
        var sut = BuildSut();

        var action = () => sut.GetReturningRequestsAsync(
            new GetReturningRequestListRequest());

        await action.Should().ThrowAsync<NotFoundException>()
            .WithMessage("Admin location not found.");
    }

    [Fact]
    public async Task CreateReturningRequest_WhenAssignmentBelongsToAnotherUser_ReturnsNotFound()
    {
        var assignmentId = Guid.NewGuid();
        var currentUserId = Guid.NewGuid();
        _currentUser.Setup(item => item.UserId).Returns(currentUserId);
        _assignmentRepository
            .Setup(item => item.GetAssignmentByIdAsync(assignmentId))
            .ReturnsAsync(new Assignment
            {
                Id = assignmentId,
                AssignedToUserId = Guid.NewGuid(),
                State = AssignmentState.Accepted,
                Asset = new Asset { State = AssetState.Assigned },
            });

        var result = await BuildSut().CreateReturningRequest(assignmentId);

        result.IsSuccess.Should().BeFalse();
        result.ErrorCode.Should().Be(ErrorCodes.NOT_FOUND);
        _repository.Verify(item => item.InsertAsync(It.IsAny<ReturningRequest>()), Times.Never);
    }

    [Fact]
    public async Task CreateReturningRequest_WhenValid_CreatesRequestAndUpdatesAssignmentState()
    {
        var assignmentId = Guid.NewGuid();
        var currentUserId = Guid.NewGuid();
        var assignment = new Assignment
        {
            Id = assignmentId,
            AssignedToUserId = currentUserId,
            State = AssignmentState.Accepted,
            Asset = new Asset { State = AssetState.Assigned },
        };

        _currentUser.Setup(item => item.UserId).Returns(currentUserId);
        _assignmentRepository
            .Setup(item => item.GetAssignmentByIdAsync(assignmentId))
            .ReturnsAsync(assignment);
        _repository
            .Setup(item => item.InsertAsync(It.IsAny<ReturningRequest>()))
            .Returns(Task.CompletedTask);
        _repository
            .Setup(item => item.SaveChangesAsync())
            .Returns(Task.CompletedTask);

        var result = await BuildSut().CreateReturningRequest(assignmentId);

        result.IsSuccess.Should().BeTrue();
        assignment.State.Should().Be(AssignmentState.WaitingForReturning);
        _repository.Verify(item => item.InsertAsync(It.Is<ReturningRequest>(request =>
            request.AssignmentId == assignmentId &&
            request.RequestedByUserId == currentUserId &&
            request.State == ReturningRequestState.WaitingForReturning)), Times.Once);
        _repository.Verify(item => item.SaveChangesAsync(), Times.Once);
    }

    [Fact]
    public async Task CancelReturningRequest_WhenRequestNotFound_ReturnsNotFound()
    {
        var returningRequestId = Guid.NewGuid();
        _currentUser.Setup(item => item.UserId).Returns(Guid.NewGuid());
        _repository
            .Setup(item => item.GetReturningRequestByIdAsync(returningRequestId))
            .ReturnsAsync((ReturningRequest?)null);

        var result = await BuildSut().CancelReturningRequest(returningRequestId);

        result.IsSuccess.Should().BeFalse();
        result.ErrorCode.Should().Be(ErrorCodes.NOT_FOUND);
    }

    [Fact]
    public async Task CancelReturningRequest_WhenStateInvalid_ReturnsBadRequest()
    {
        var returningRequestId = Guid.NewGuid();
        _currentUser.Setup(item => item.UserId).Returns(Guid.NewGuid());
        _repository
            .Setup(item => item.GetReturningRequestByIdAsync(returningRequestId))
            .ReturnsAsync(new ReturningRequest
            {
                Id = returningRequestId,
                State = ReturningRequestState.Completed,
                Assignment = new Assignment { State = AssignmentState.WaitingForReturning, Asset = new Asset() },
            });

        var result = await BuildSut().CancelReturningRequest(returningRequestId);

        result.IsSuccess.Should().BeFalse();
        result.ErrorCode.Should().Be(ErrorCodes.BAD_REQUEST);
    }

    [Fact]
    public async Task CancelReturningRequest_WhenValid_CancelsRequestAndRestoresAssignmentState()
    {
        var returningRequestId = Guid.NewGuid();
        var adminId = Guid.NewGuid();
        var returningRequest = new ReturningRequest
        {
            Id = returningRequestId,
            State = ReturningRequestState.WaitingForReturning,
            Assignment = new Assignment
            {
                State = AssignmentState.WaitingForReturning,
                Asset = new Asset { State = AssetState.Assigned },
            },
        };

        _currentUser.Setup(item => item.UserId).Returns(adminId);
        _repository
            .Setup(item => item.GetReturningRequestByIdAsync(returningRequestId))
            .ReturnsAsync(returningRequest);
        _repository
            .Setup(item => item.SaveChangesAsync())
            .Returns(Task.CompletedTask);

        var result = await BuildSut().CancelReturningRequest(returningRequestId);

        result.IsSuccess.Should().BeTrue();
        returningRequest.State.Should().Be(ReturningRequestState.Cancelled);
        returningRequest.AcceptedByUserId.Should().Be(adminId);
        returningRequest.Assignment.State.Should().Be(AssignmentState.Accepted);
        _repository.Verify(item => item.SaveChangesAsync(), Times.Once);
    }

    private ReturningRequestService BuildSut() =>
        new(_repository.Object, _currentUser.Object, _assignmentRepository.Object);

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
    [Fact]
    public async Task CompleteRequestAsync_WhenRequestNotFound_ReturnsNotFound()
    {
        // Arrange
        var requestId = Guid.NewGuid();

        _repository
            .Setup(item => item.GetReturningRequestByIdAsync(requestId))
            .ReturnsAsync((ReturningRequest?)null);

        // Act
        var result = await BuildSut().CompleteRequestAsync(requestId);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorCode.Should().Be(ErrorCodes.NOT_FOUND);

        _repository.Verify(
            item => item.SaveChangesAsync(),
            Times.Never);
    }

    [Fact]
    public async Task CompleteRequestAsync_WhenRequestStateIsInvalid_ReturnsBadRequest()
    {
        // Arrange
        var requestId = Guid.NewGuid();

        _repository
            .Setup(item => item.GetReturningRequestByIdAsync(requestId))
            .ReturnsAsync(new ReturningRequest
            {
                Id = requestId,
                State = ReturningRequestState.Completed,
                Assignment = new Assignment
                {
                    Asset = new Asset()
                }
            });

        // Act
        var result = await BuildSut().CompleteRequestAsync(requestId);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorCode.Should().Be(ErrorCodes.BAD_REQUEST);

        _repository.Verify(
            item => item.SaveChangesAsync(),
            Times.Never);
    }

    [Fact]
    public async Task CompleteRequestAsync_WhenRequestIsValid_UpdatesRequestSuccessfully()
    {
        // Arrange
        var requestId = Guid.NewGuid();
        var currentUserId = Guid.NewGuid();

        _currentUser
            .Setup(item => item.UserId)
            .Returns(currentUserId);

        var request = new ReturningRequest
        {
            Id = requestId,
            State = ReturningRequestState.WaitingForReturning,
            Assignment = new Assignment
            {
                State = AssignmentState.Accepted,
                Asset = new Asset
                {
                    State = AssetState.Assigned
                }
            }
        };

        _repository
            .Setup(item => item.GetReturningRequestByIdAsync(requestId))
            .ReturnsAsync(request);

        // Act
        var result = await BuildSut().CompleteRequestAsync(requestId);

        // Assert
        result.IsSuccess.Should().BeTrue();

        request.State.Should().Be(ReturningRequestState.Completed);
        request.AcceptedByUserId.Should().Be(currentUserId);

        request.Assignment.State.Should().Be(AssignmentState.Returned);
        request.Assignment.Asset.State.Should().Be(AssetState.Available);
        request.Assignment.ReturnedDate.Should().NotBeNull();

        _repository.Verify(
            item => item.SaveChangesAsync(),
            Times.Once);
    }
}
