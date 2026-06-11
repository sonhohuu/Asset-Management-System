using RookiePhase2.Contracts.Requests.Assignments;
using RookiePhase2.Contracts.Responses.Assignments;

namespace RookiePhase2.ServiceTests.Tests.Assignments;

public class GetAssignmentsAsyncTests : AssignmentServiceTestBase
{
    [Fact]
    public async Task GetAssignmentsAsync_ForwardsTrimmedParametersAndMapsResponse()
    {
        CurrentUserMock.Setup(x => x.Location).Returns(Location.HCM.ToString());
        var assignedTo = ExistingUser();
        var assignedBy = ExistingUser(AdminUserId);
        var asset = ExistingAsset();
        var assignment = new Assignment
        {
            Id = SampleAssignmentId,
            Asset = asset,
            AssignedToUser = assignedTo,
            AssignedByUser = assignedBy,
            AssignedDate = new DateTime(2024, 3, 15),
            State = AssignmentState.Accepted,
            Note = "Note",
        };
        var page = new Paginate<Assignment>
        {
            Page = 2,
            Size = 10,
            Total = 1,
            TotalPages = 1,
            Items = [assignment],
        };
        AssignmentRepoMock
            .Setup(r => r.GetAssignmentsAsync(
                Location.HCM,
                "laptop",
                It.IsAny<List<AssignmentState>?>(),
                new DateTime(2024, 3, 15),
                "assetName",
                true,
                2,
                10))
            .ReturnsAsync(page);
        var request = new GetAssignmentListRequest
        {
            Search = " laptop ",
            States = [AssignmentState.Accepted],
            AssignedDate = new DateTime(2024, 3, 15),
            SortBy = "assetName",
            SortDir = "DESC",
            Page = 2,
            PageSize = 10,
        };

        var result = await Sut.GetAssignmentsAsync(request);

        result.Items.Should().ContainSingle();
        var item = result.Items.Single();
        item.Should().BeEquivalentTo(new AssignmentListItemResponse
        {
            Id = SampleAssignmentId,
            AssetCode = asset.AssetCode,
            AssetName = asset.AssetName,
            AssignedTo = assignedTo.Username,
            AssignedBy = assignedBy.Username,
            AssignedDate = assignment.AssignedDate,
            State = AssignmentState.Accepted,
        });
        AssignmentRepoMock.VerifyAll();
    }

    [Fact]
    public async Task GetAssignmentsAsync_InvalidCurrentUserLocation_ThrowsNotFoundException()
    {
        CurrentUserMock.Setup(x => x.Location).Returns("Unknown");

        var act = () => Sut.GetAssignmentsAsync(new GetAssignmentListRequest());

        await act.Should().ThrowAsync<NotFoundException>();
        AssignmentRepoMock.Verify(
            r => r.GetAssignmentsAsync(
                It.IsAny<Location>(),
                It.IsAny<string?>(),
                It.IsAny<List<AssignmentState>?>(),
                It.IsAny<DateTime?>(),
                It.IsAny<string>(),
                It.IsAny<bool>(),
                It.IsAny<int>(),
                It.IsAny<int>()),
            Times.Never);
    }

    [Fact]
    public async Task GetAssignmentsAsync_DefaultRequest_ForwardsDefaultsAndDescendingFlag()
    {
        CurrentUserMock.Setup(x => x.Location).Returns(Location.HCM.ToString());
        AssignmentRepoMock
            .Setup(r => r.GetAssignmentsAsync(
                Location.HCM,
                null,
                null,
                null,
                "assignedDate",
                true,
                1,
                5))
            .ReturnsAsync(new Paginate<Assignment>());

        await Sut.GetAssignmentsAsync(new GetAssignmentListRequest());

        AssignmentRepoMock.VerifyAll();
    }

    [Fact]
    public async Task GetAssignmentsAsync_AscendingSort_PassesSortDescFalse()
    {
        CurrentUserMock.Setup(x => x.Location).Returns(Location.HCM.ToString());
        AssignmentRepoMock
            .Setup(r => r.GetAssignmentsAsync(
                It.IsAny<Location>(),
                It.IsAny<string?>(),
                It.IsAny<List<AssignmentState>?>(),
                It.IsAny<DateTime?>(),
                It.IsAny<string>(),
                false,
                It.IsAny<int>(),
                It.IsAny<int>()))
            .ReturnsAsync(new Paginate<Assignment>());

        await Sut.GetAssignmentsAsync(
            new GetAssignmentListRequest { SortDir = "asc" });

        AssignmentRepoMock.VerifyAll();
    }

    [Fact]
    public async Task GetAssignmentsAsync_PreservesPaginationMetadata()
    {
        CurrentUserMock.Setup(x => x.Location).Returns(Location.HCM.ToString());
        AssignmentRepoMock
            .Setup(r => r.GetAssignmentsAsync(
                It.IsAny<Location>(),
                It.IsAny<string?>(),
                It.IsAny<List<AssignmentState>?>(),
                It.IsAny<DateTime?>(),
                It.IsAny<string>(),
                It.IsAny<bool>(),
                It.IsAny<int>(),
                It.IsAny<int>()))
            .ReturnsAsync(new Paginate<Assignment>
            {
                Page = 3,
                Size = 10,
                Total = 24,
                TotalPages = 3,
                Items = [],
            });

        var result = await Sut.GetAssignmentsAsync(new GetAssignmentListRequest());

        result.Page.Should().Be(3);
        result.Size.Should().Be(10);
        result.Total.Should().Be(24);
        result.TotalPages.Should().Be(3);
    }
}
