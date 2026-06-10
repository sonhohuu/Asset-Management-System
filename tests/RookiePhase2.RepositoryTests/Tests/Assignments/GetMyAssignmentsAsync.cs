namespace RookiePhase2.RepositoryTests.Tests.Assignments;

public class GetMyAssignmentsAsync : AssignmentRepositoryTestBase
{
    [Fact]
    public async Task GetMyAssignmentsAsync_WhenCalled_ReturnsOnlyCurrentUserAssignments()
    {
        // Arrange
        var admin = MakeUser("admin");
        var userA = MakeUser("userA");
        var userB = MakeUser("userB");
        var today = DateTime.UtcNow.Date;

        var a1 = MakeAssignment(MakeAsset("LA000001"), userA, admin, today.AddDays(-1));
        var a2 = MakeAssignment(MakeAsset("LA000002"), userA, admin, today.AddDays(-2));
        var a3 = MakeAssignment(MakeAsset("LA000003"), userB, admin, today.AddDays(-1));
        await SeedAsync(a1, a2, a3);

        // Act
        var result = await Sut.GetMyAssignmentsAsync(userA.Id, null, false, 1, 10);

        // Assert
        result.Items.Should().HaveCount(2);
        result.Items.Should().AllSatisfy(a => a.AssignedToUserId.Should().Be(userA.Id));
    }

    [Fact]
    public async Task GetMyAssignmentsAsync_WhenCalled_ExcludesDeclinedAndReturnedStates()
    {
        // Arrange
        var admin = MakeUser("admin");
        var user = MakeUser("user");
        var today = DateTime.UtcNow.Date;

        var wfa      = MakeAssignment(MakeAsset("LA000001"), user, admin, today, AssignmentState.WaitingForAcceptance);
        var accepted = MakeAssignment(MakeAsset("LA000002"), user, admin, today, AssignmentState.Accepted);
        var declined = MakeAssignment(MakeAsset("LA000003"), user, admin, today, AssignmentState.Declined);
        var wfr      = MakeAssignment(MakeAsset("LA000004"), user, admin, today, AssignmentState.WaitingForReturning);
        var returned = MakeAssignment(MakeAsset("LA000005"), user, admin, today, AssignmentState.Returned);
        await SeedAsync(wfa, accepted, declined, wfr, returned);

        // Act
        var result = await Sut.GetMyAssignmentsAsync(user.Id, null, false, 1, 10);

        // Assert
        result.Items.Should().HaveCount(3);
        result.Items.Select(a => a.State).Should().NotContain(AssignmentState.Declined);
        result.Items.Select(a => a.State).Should().NotContain(AssignmentState.Returned);
    }

    [Fact]
    public async Task GetMyAssignmentsAsync_WhenCalled_ExcludesFutureDatedAssignments()
    {
        // Arrange
        var admin = MakeUser("admin");
        var user = MakeUser("user");
        var today = DateTime.UtcNow.Date;

        var past   = MakeAssignment(MakeAsset("LA000001"), user, admin, today.AddDays(-1));
        var future = MakeAssignment(MakeAsset("LA000002"), user, admin, today.AddDays(1));
        await SeedAsync(past, future);

        // Act
        var result = await Sut.GetMyAssignmentsAsync(user.Id, null, false, 1, 10);

        // Assert
        result.Items.Should().HaveCount(1);
        result.Items[0].AssignedDate.Date.Should().BeOnOrBefore(today);
    }

    [Fact]
    public async Task GetMyAssignmentsAsync_WhenNoSortBy_DefaultSortIsStateAscThenDateAsc()
    {
        // Arrange
        var admin = MakeUser("admin");
        var user = MakeUser("user");

        var acceptedOld = MakeAssignment(MakeAsset("LA000001"), user, admin, new DateTime(2026, 1, 10), AssignmentState.Accepted);
        var wfaNew      = MakeAssignment(MakeAsset("LA000002"), user, admin, new DateTime(2026, 1, 15), AssignmentState.WaitingForAcceptance);
        var acceptedNew = MakeAssignment(MakeAsset("LA000003"), user, admin, new DateTime(2026, 1, 5),  AssignmentState.Accepted);
        await SeedAsync(acceptedOld, wfaNew, acceptedNew);

        // Act
        var result = await Sut.GetMyAssignmentsAsync(user.Id, null, false, 1, 10);

        // Assert — WFA(0) first, then Accepted(1) ordered by date asc
        var items = result.Items.ToList();
        items.Should().HaveCount(3);
        items[0].State.Should().Be(AssignmentState.WaitingForAcceptance);
        items[1].State.Should().Be(AssignmentState.Accepted);
        items[1].AssignedDate.Should().Be(new DateTime(2026, 1, 5));
        items[2].State.Should().Be(AssignmentState.Accepted);
        items[2].AssignedDate.Should().Be(new DateTime(2026, 1, 10));
    }
}
