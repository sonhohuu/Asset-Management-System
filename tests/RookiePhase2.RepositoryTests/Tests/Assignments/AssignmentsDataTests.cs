using RookiePhase2.Repositories.Persistence.Data;

namespace RookiePhase2.RepositoryTests.Tests.Assignments;

public class AssignmentsDataTests
{
    [Fact]
    public void Assignments_HaveUniqueIdsAndValidReferences()
    {
        var assignments = AssignmentsData.Assignments;
        var assetIds = AssetsData.Assets.Select(a => a.Id).ToHashSet();
        var userIds = UsersData.Users.Select(u => u.Id).ToHashSet();

        assignments.Select(a => a.Id).Should().OnlyHaveUniqueItems();
        assignments.Should().OnlyContain(a =>
            assetIds.Contains(a.AssetId) &&
            userIds.Contains(a.AssignedToUserId) &&
            userIds.Contains(a.AssignedByUserId));
    }

    [Fact]
    public void Assignments_CoverEveryAssignmentState()
    {
        AssignmentsData.Assignments
            .Select(a => a.State)
            .Distinct()
            .Should()
            .BeEquivalentTo(Enum.GetValues<AssignmentState>());
    }

    [Fact]
    public void Assignments_ContainMoreThanOneHundredRecords()
    {
        AssignmentsData.Assignments.Should().HaveCountGreaterThan(100);
    }

    [Fact]
    public void Assignments_IncludeUsersWithOneAndMultipleAssets()
    {
        var assetCountsByUser = AssignmentsData.Assignments
            .GroupBy(a => a.AssignedToUserId)
            .Select(group => group.Select(a => a.AssetId).Distinct().Count())
            .ToList();

        assetCountsByUser.Should().Contain(1);
        assetCountsByUser.Should().Contain(count => count > 1);
    }

    [Fact]
    public void Assignments_IncludeStaffAndAdminAssignees()
    {
        var usersById = UsersData.Users.ToDictionary(u => u.Id);
        var assignedRoles = AssignmentsData.Assignments
            .Select(a => usersById[a.AssignedToUserId].Role)
            .Distinct();

        assignedRoles.Should().Contain(Role.Staff);
        assignedRoles.Should().Contain(Role.Admin);
    }

    [Fact]
    public void Assignments_AreAssignedByDifferentAdmins()
    {
        var usersById = UsersData.Users.ToDictionary(u => u.Id);
        var assigningUsers = AssignmentsData.Assignments
            .Select(a => usersById[a.AssignedByUserId])
            .DistinctBy(u => u.Id)
            .ToList();

        assigningUsers.Should().HaveCountGreaterThan(1);
        assigningUsers.Should().OnlyContain(u => u.Role == Role.Admin);
    }

    [Fact]
    public void Assignments_LatestStateMatchesCurrentAssetAssignmentState()
    {
        var activeStates = new[]
        {
            AssignmentState.WaitingForAcceptance,
            AssignmentState.Accepted,
            AssignmentState.WaitingForReturning,
        };

        foreach (var asset in AssetsData.Assets)
        {
            var latestAssignment = AssignmentsData.Assignments
                .Where(a => a.AssetId == asset.Id)
                .OrderByDescending(a => a.AssignedDate)
                .First();

            var shouldBeAssigned = activeStates.Contains(latestAssignment.State);
            (asset.State == AssetState.Assigned).Should().Be(shouldBeAssigned);
        }
    }
}
