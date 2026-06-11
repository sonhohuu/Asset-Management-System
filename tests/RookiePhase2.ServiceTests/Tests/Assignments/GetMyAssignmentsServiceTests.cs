using RookiePhase2.Contracts.Requests.Assignments;
using RookiePhase2.Contracts.Responses.Assignments;

namespace RookiePhase2.ServiceTests.Tests.Assignments;

public class GetMyAssignmentsServiceTests : AssignmentServiceTestBase
{
    private static Paginate<Assignment> SingleItemPage(Assignment assignment) => new()
    {
        Page = 1,
        Size = 5,
        Total = 1,
        TotalPages = 1,
        Items = [assignment],
    };

    private static Paginate<Assignment> EmptyPage() => new()
    {
        Page = 1,
        Size = 5,
        Total = 0,
        TotalPages = 0,
        Items = [],
    };

    private static Assignment AssignmentWithNavProps() => new()
    {
        Id = SampleAssignmentId,
        Asset = new Asset
        {
            AssetCode = "LA000001",
            AssetName = "Laptop Dell XPS",
            Category = new Category { Name = "Laptop", Prefix = "LA" },
        },
        AssignedDate = new DateTime(2026, 1, 10),
        State = AssignmentState.WaitingForAcceptance,
    };

    [Fact]
    public async Task GetMyAssignmentsAsync_MapsAllFieldsCorrectly()
    {
        // Arrange
        var assignment = AssignmentWithNavProps();
        AssignmentRepoMock
            .Setup(r => r.GetMyAssignmentsAsync(AdminUserId, It.IsAny<string?>(), It.IsAny<bool>(), It.IsAny<int>(), It.IsAny<int>()))
            .ReturnsAsync(SingleItemPage(assignment));

        // Act
        var result = await Sut.GetMyAssignmentsAsync(new GetMyAssignmentListRequest());

        // Assert
        result.Items.Should().HaveCount(1);
        var item = result.Items[0];
        item.Id.Should().Be(assignment.Id);
        item.AssetCode.Should().Be(assignment.Asset.AssetCode);
        item.AssetName.Should().Be(assignment.Asset.AssetName);
        item.Category.Should().Be(assignment.Asset.Category.Name);
        item.AssignedDate.Should().Be(DateOnly.FromDateTime(assignment.AssignedDate));
        item.State.Should().Be((int)assignment.State);
    }

    [Fact]
    public async Task GetMyAssignmentsAsync_ReturnsEmptyWhenNoAssignments()
    {
        // Arrange
        AssignmentRepoMock
            .Setup(r => r.GetMyAssignmentsAsync(AdminUserId, It.IsAny<string?>(), It.IsAny<bool>(), It.IsAny<int>(), It.IsAny<int>()))
            .ReturnsAsync(EmptyPage());

        // Act
        var result = await Sut.GetMyAssignmentsAsync(new GetMyAssignmentListRequest());

        // Assert
        result.Items.Should().BeEmpty();
    }

    [Fact]
    public async Task GetMyAssignmentsAsync_ForwardsPaginationFields()
    {
        // Arrange
        var repoPage = new Paginate<Assignment>
        {
            Page = 2,
            Size = 5,
            Total = 12,
            TotalPages = 3,
            Items = [],
        };
        AssignmentRepoMock
            .Setup(r => r.GetMyAssignmentsAsync(AdminUserId, It.IsAny<string?>(), It.IsAny<bool>(), It.IsAny<int>(), It.IsAny<int>()))
            .ReturnsAsync(repoPage);

        // Act
        var result = await Sut.GetMyAssignmentsAsync(new GetMyAssignmentListRequest { Page = 2, PageSize = 5 });

        // Assert
        result.Page.Should().Be(2);
        result.Size.Should().Be(5);
        result.Total.Should().Be(12);
        result.TotalPages.Should().Be(3);
    }
}
