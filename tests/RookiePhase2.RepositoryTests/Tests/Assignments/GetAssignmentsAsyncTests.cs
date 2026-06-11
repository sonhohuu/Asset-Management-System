namespace RookiePhase2.RepositoryTests.Tests.Assignments;

public class GetAssignmentsAsyncTests : AssignmentRepositoryTestBase
{
    [Fact]
    public async Task GetAssignmentsAsync_FiltersByLocation()
    {
        var assignedBy = MakeUser("admin", role: Role.Admin);
        var assignedTo = MakeUser("staff");
        await SeedAsync(
            MakeAssignment(
                MakeAsset("LA000001", "HCM Laptop", Location.HCM),
                assignedTo,
                assignedBy,
                new DateTime(2024, 1, 1)),
            MakeAssignment(
                MakeAsset("LA000002", "HN Laptop", Location.HN),
                MakeUser("hnstaff", Location.HN),
                MakeUser("hnadmin", Location.HN, Role.Admin),
                new DateTime(2024, 1, 2)));

        var result = await Sut.GetAssignmentsAsync(
            Location.HCM, null, null, null, "assignedDate", true, 1, 10);

        result.Total.Should().Be(1);
        result.Items.Single().Asset.Location.Should().Be(Location.HCM);
    }

    [Theory]
    [InlineData("LA000001")]
    [InlineData("laptop dell")]
    [InlineData("LAPTOP DELL")]
    [InlineData("assigneduser")]
    public async Task GetAssignmentsAsync_SearchesAssetAndAssignee(string search)
    {
        await SeedAsync(
            MakeAssignment(
                MakeAsset("LA000001", "Laptop Dell"),
                MakeUser("assigneduser"),
                MakeUser("admin", role: Role.Admin),
                new DateTime(2024, 1, 1)),
            MakeAssignment(
                MakeAsset("MO000001", "Monitor HP"),
                MakeUser("otheruser"),
                MakeUser("otheradmin", role: Role.Admin),
                new DateTime(2024, 1, 2)));

        var result = await Sut.GetAssignmentsAsync(
            Location.HCM, search, null, null, "assignedDate", true, 1, 10);

        result.Total.Should().Be(1);
        result.Items.Single().Asset.AssetCode.Should().Be("LA000001");
    }

    [Fact]
    public async Task GetAssignmentsAsync_EmptySearchAndStates_ReturnsSupportedAssignments()
    {
        await SeedAsync(
            MakeAssignment(
                MakeAsset("LA000001", "Laptop"),
                MakeUser("staff1"),
                MakeUser("admin1", role: Role.Admin),
                new DateTime(2024, 1, 1),
                AssignmentState.Accepted),
            MakeAssignment(
                MakeAsset("LA000002", "Laptop 2"),
                MakeUser("staff2"),
                MakeUser("admin2", role: Role.Admin),
                new DateTime(2024, 1, 2),
                AssignmentState.Declined),
            MakeAssignment(
                MakeAsset("LA000003", "Laptop 3"),
                MakeUser("staff3"),
                MakeUser("admin3", role: Role.Admin),
                new DateTime(2024, 1, 3),
                AssignmentState.WaitingForAcceptance));

        var result = await Sut.GetAssignmentsAsync(
            Location.HCM, "  ", [], null, "assignedDate", true, 1, 10);

        result.Total.Should().Be(2);
        result.Items.Select(a => a.State).Should().BeEquivalentTo(
            [AssignmentState.Accepted, AssignmentState.WaitingForAcceptance]);
    }

    [Fact]
    public async Task GetAssignmentsAsync_MultipleStates_ReturnsSupportedMatchingStates()
    {
        await SeedAsync(
            MakeAssignment(
                MakeAsset("LA000001", "Laptop"),
                MakeUser("staff1"),
                MakeUser("admin1", role: Role.Admin),
                new DateTime(2024, 1, 1),
                AssignmentState.Accepted),
            MakeAssignment(
                MakeAsset("LA000002", "Laptop 2"),
                MakeUser("staff2"),
                MakeUser("admin2", role: Role.Admin),
                new DateTime(2024, 1, 2),
                AssignmentState.WaitingForAcceptance),
            MakeAssignment(
                MakeAsset("LA000003", "Laptop 3"),
                MakeUser("staff3"),
                MakeUser("admin3", role: Role.Admin),
                new DateTime(2024, 1, 3),
                AssignmentState.Returned));

        var result = await Sut.GetAssignmentsAsync(
            Location.HCM,
            null,
            [AssignmentState.Accepted, AssignmentState.WaitingForAcceptance],
            null,
            "assignedDate",
            true,
            1,
            10);

        result.Items.Select(a => a.State).Should().BeEquivalentTo(
            [AssignmentState.Accepted, AssignmentState.WaitingForAcceptance]);
    }

    [Fact]
    public async Task GetAssignmentsAsync_UnsupportedStateFilter_ReturnsNoAssignments()
    {
        await SeedAsync(
            MakeAssignment(
                MakeAsset("LA000001", "Declined Laptop"),
                MakeUser("staff1"),
                MakeUser("admin1", role: Role.Admin),
                new DateTime(2024, 1, 1),
                AssignmentState.Declined),
            MakeAssignment(
                MakeAsset("LA000002", "Returned Laptop"),
                MakeUser("staff2"),
                MakeUser("admin2", role: Role.Admin),
                new DateTime(2024, 1, 2),
                AssignmentState.Returned));

        var result = await Sut.GetAssignmentsAsync(
            Location.HCM,
            null,
            [AssignmentState.Declined, AssignmentState.Returned],
            null,
            "assignedDate",
            true,
            1,
            10);

        result.Total.Should().Be(0);
        result.Items.Should().BeEmpty();
    }

    [Fact]
    public async Task GetAssignmentsAsync_AppliesStateAndAssignedDateFilters()
    {
        var date = new DateTime(2024, 3, 15);
        await SeedAsync(
            MakeAssignment(
                MakeAsset("LA000001", "Laptop"),
                MakeUser("staff1"),
                MakeUser("admin1", role: Role.Admin),
                date.AddHours(10),
                AssignmentState.Accepted),
            MakeAssignment(
                MakeAsset("LA000002", "Laptop 2"),
                MakeUser("staff2"),
                MakeUser("admin2", role: Role.Admin),
                date.AddHours(11),
                AssignmentState.WaitingForAcceptance),
            MakeAssignment(
                MakeAsset("LA000003", "Laptop 3"),
                MakeUser("staff3"),
                MakeUser("admin3", role: Role.Admin),
                date.AddDays(1),
                AssignmentState.Accepted));

        var result = await Sut.GetAssignmentsAsync(
            Location.HCM,
            null,
            [AssignmentState.Accepted],
            date,
            "assignedDate",
            true,
            1,
            10);

        result.Total.Should().Be(1);
        result.Items.Single().Asset.AssetCode.Should().Be("LA000001");
    }

    [Theory]
    [InlineData("unknown")]
    [InlineData("no")]
    public async Task GetAssignmentsAsync_UnrecognisedSortBy_FallsBackToNewestAssignedDateFirst(string sortBy)
    {
        await SeedAsync(
            MakeAssignment(
                MakeAsset("LA000001", "Older"),
                MakeUser("staff1"),
                MakeUser("admin1", role: Role.Admin),
                new DateTime(2024, 1, 1)),
            MakeAssignment(
                MakeAsset("LA000002", "Newest"),
                MakeUser("staff2"),
                MakeUser("admin2", role: Role.Admin),
                new DateTime(2024, 5, 1)));

        var result = await Sut.GetAssignmentsAsync(
            Location.HCM, null, null, null, sortBy, false, 1, 10);

        result.Items.First().Asset.AssetCode.Should().Be("LA000002");
    }

    [Fact]
    public async Task GetAssignmentsAsync_SortsAndPaginates()
    {
        await SeedAsync(
            MakeAssignment(
                MakeAsset("LA000003", "C"),
                MakeUser("staff3"),
                MakeUser("admin3", role: Role.Admin),
                new DateTime(2024, 1, 3)),
            MakeAssignment(
                MakeAsset("LA000001", "A"),
                MakeUser("staff1"),
                MakeUser("admin1", role: Role.Admin),
                new DateTime(2024, 1, 1)),
            MakeAssignment(
                MakeAsset("LA000002", "B"),
                MakeUser("staff2"),
                MakeUser("admin2", role: Role.Admin),
                new DateTime(2024, 1, 2)));

        var result = await Sut.GetAssignmentsAsync(
            Location.HCM, null, null, null, "assetCode", false, 2, 2);

        result.Total.Should().Be(3);
        result.TotalPages.Should().Be(2);
        result.Items.Single().Asset.AssetCode.Should().Be("LA000003");
    }

    [Theory]
    [InlineData("assetCode", false, "LA000001")]
    [InlineData("assetCode", true, "LA000003")]
    [InlineData("assetName", false, "LA000002")]
    [InlineData("assetName", true, "LA000003")]
    [InlineData("assignedTo", false, "LA000002")]
    [InlineData("assignedTo", true, "LA000003")]
    [InlineData("assignedBy", false, "LA000002")]
    [InlineData("assignedBy", true, "LA000003")]
    [InlineData("assignedDate", false, "LA000001")]
    [InlineData("assignedDate", true, "LA000003")]
    [InlineData("state", false, "LA000002")]
    [InlineData("state", true, "LA000003")]
    public async Task GetAssignmentsAsync_SortsSupportedColumns(
        string sortBy,
        bool sortDesc,
        string expectedFirstAssetCode)
    {
        await SeedAsync(
            MakeAssignment(
                MakeAsset("LA000001", "Monitor"),
                MakeUser("charlie"),
                MakeUser("charlieadmin", role: Role.Admin),
                new DateTime(2024, 1, 1),
                AssignmentState.Accepted),
            MakeAssignment(
                MakeAsset("LA000002", "Laptop"),
                MakeUser("alice"),
                MakeUser("aliceadmin", role: Role.Admin),
                new DateTime(2024, 1, 2),
                AssignmentState.WaitingForAcceptance),
            MakeAssignment(
                MakeAsset("LA000003", "Printer"),
                MakeUser("zach"),
                MakeUser("zachadmin", role: Role.Admin),
                new DateTime(2024, 1, 3),
                AssignmentState.Accepted));

        var result = await Sut.GetAssignmentsAsync(
            Location.HCM, null, null, null, sortBy, sortDesc, 1, 10);

        result.Items.First().Asset.AssetCode.Should().Be(expectedFirstAssetCode);
    }

    [Fact]
    public async Task GetAssignmentsAsync_ExcludesSoftDeletedAssignments()
    {
        var active = MakeAssignment(
            MakeAsset("LA000001", "Active"),
            MakeUser("staff1"),
            MakeUser("admin1", role: Role.Admin),
            new DateTime(2024, 1, 1));
        var deleted = MakeAssignment(
            MakeAsset("LA000002", "Deleted"),
            MakeUser("staff2"),
            MakeUser("admin2", role: Role.Admin),
            new DateTime(2024, 1, 2));
        deleted.DeletedAtUtc = DateTime.UtcNow;
        await SeedAsync(active, deleted);

        var result = await Sut.GetAssignmentsAsync(
            Location.HCM, null, null, null, "assignedDate", true, 1, 10);

        result.Items.Should().ContainSingle();
        result.Items.Single().Id.Should().Be(active.Id);
    }
}
