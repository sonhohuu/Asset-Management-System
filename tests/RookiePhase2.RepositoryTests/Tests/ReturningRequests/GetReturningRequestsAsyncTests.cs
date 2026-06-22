namespace RookiePhase2.RepositoryTests.Tests.ReturningRequests;

public class GetReturningRequestsAsyncTests : ReturningRequestRepositoryTestBase
{
    [Fact]
    public async Task FiltersByCurrentAdminLocation()
    {
        await SeedAsync(
            MakeRequest("LA000001", "HCM Laptop", "hcmstaff",
                new DateTime(2026, 1, 1)),
            MakeRequest("LA000002", "HN Laptop", "hnstaff",
                new DateTime(2026, 1, 2), location: Location.HN));

        var result = await GetAsync();

        result.Items.Should().ContainSingle();
        result.Items.Single().Assignment.Asset.Location.Should().Be(Location.HCM);
    }

    [Theory]
    [InlineData("LA000001")]
    [InlineData("dell xps")]
    [InlineData("DELL XPS")]
    [InlineData("requester")]
    public async Task SearchesAssetAndRequesterCaseInsensitively(string search)
    {
        await SeedAsync(
            MakeRequest("LA000001", "Laptop Dell XPS", "requester",
                new DateTime(2026, 1, 1)),
            MakeRequest("MO000001", "Monitor HP", "other",
                new DateTime(2026, 1, 2)));

        var result = await GetAsync(search: search);

        result.Items.Should().ContainSingle();
        result.Items.Single().Assignment.Asset.AssetCode.Should().Be("LA000001");
    }

    [Fact]
    public async Task FiltersByOneOrMultipleVisibleStates()
    {
        await SeedAsync(
            MakeRequest("LA000001", "Waiting", "staff1",
                new DateTime(2026, 1, 1)),
            MakeRequest("LA000002", "Completed", "staff2",
                new DateTime(2026, 1, 2), ReturningRequestState.Completed,
                acceptedBy: "admin", returnedDate: new DateTime(2026, 2, 1)),
            MakeRequest("LA000003", "Cancelled", "staff3",
                new DateTime(2026, 1, 3), ReturningRequestState.Cancelled));

        var waiting = await GetAsync(
            states: [ReturningRequestState.WaitingForReturning]);
        var completedAndCancelled = await GetAsync(states:
        [
            ReturningRequestState.Completed,
            ReturningRequestState.Cancelled,
        ]);
        var cancelled = await GetAsync(
            states: [ReturningRequestState.Cancelled]);

        waiting.Items.Should().ContainSingle();
        waiting.Items.Single().State.Should().Be(
            ReturningRequestState.WaitingForReturning);
        completedAndCancelled.Total.Should().Be(1);
        completedAndCancelled.Items.Select(item => item.State)
            .Should().BeEquivalentTo(
            [
                ReturningRequestState.Completed,
            ]);
        cancelled.Items.Should().BeEmpty();
    }

    [Fact]
    public async Task EmptyStatesDoesNotApplyAdditionalStateFilter()
    {
        await SeedAsync(
            MakeRequest("LA000001", "Waiting", "staff1",
                new DateTime(2026, 1, 1)),
            MakeRequest("LA000002", "Completed", "staff2",
                new DateTime(2026, 1, 2), ReturningRequestState.Completed),
            MakeRequest("LA000003", "Cancelled", "staff3",
                new DateTime(2026, 1, 3), ReturningRequestState.Cancelled));

        var result = await GetAsync(states: []);

        result.Total.Should().Be(2);
        result.Items.Select(item => item.State).Should().BeEquivalentTo(
        [
            ReturningRequestState.WaitingForReturning,
            ReturningRequestState.Completed,
        ]);
    }

    [Fact]
    public async Task FiltersReturnedDateWithoutComparingTime()
    {
        var targetDate = new DateTime(2026, 6, 9);
        await SeedAsync(
            MakeRequest("LA000001", "Morning", "staff1",
                new DateTime(2026, 1, 1), ReturningRequestState.Completed,
                acceptedBy: "admin1", returnedDate: targetDate.AddHours(8)),
            MakeRequest("LA000002", "Next day", "staff2",
                new DateTime(2026, 1, 2), ReturningRequestState.Completed,
                acceptedBy: "admin2", returnedDate: targetDate.AddDays(1)));

        var result = await GetAsync(returnedDate: targetDate);

        result.Items.Should().ContainSingle();
        result.Items.Single().Assignment.Asset.AssetCode.Should().Be("LA000001");
        result.Items.Single().Assignment.ReturnedDate
            .Should().Be(targetDate.AddHours(8));
    }

    [Theory]
    [InlineData("no", false, "LA000003")]
    [InlineData("no", true, "LA000002")]
    [InlineData("createdDate", false, "LA000003")]
    [InlineData("createdDate", true, "LA000002")]
    [InlineData("assetCode", false, "LA000001")]
    [InlineData("assetCode", true, "LA000003")]
    [InlineData("assetName", false, "LA000001")]
    [InlineData("assetName", true, "LA000002")]
    [InlineData("requestedBy", false, "LA000001")]
    [InlineData("requestedBy", true, "LA000002")]
    [InlineData("assignedDate", false, "LA000003")]
    [InlineData("assignedDate", true, "LA000002")]
    [InlineData("acceptedBy", false, "LA000001")]
    [InlineData("acceptedBy", true, "LA000002")]
    [InlineData("returnedDate", false, "LA000001")]
    [InlineData("returnedDate", true, "LA000002")]
    [InlineData("state", false, "LA000002")]
    [InlineData("state", true, "LA000001")]
    public async Task SortsEverySupportedColumn(
        string sortBy,
        bool sortDesc,
        string expectedFirstAssetCode)
    {
        await SeedSortableRequests();

        var result = await GetAsync(sortBy: sortBy, sortDesc: sortDesc);

        result.Items.First().Assignment.Asset.AssetCode
            .Should().Be(expectedFirstAssetCode);
    }

    [Fact]
    public async Task UnknownSortFallsBackToCreatedDateDescending()
    {
        await SeedSortableRequests();

        var result = await GetAsync(sortBy: "unsupported", sortDesc: false);

        result.Items.First().Assignment.Asset.AssetCode.Should().Be("LA000002");
    }

    [Fact]
    public async Task ReturnsCorrectPaginationMetadata()
    {
        await SeedSortableRequests();

        var result = await GetAsync(page: 2, pageSize: 2);

        result.Page.Should().Be(2);
        result.Size.Should().Be(2);
        result.Total.Should().Be(3);
        result.TotalPages.Should().Be(2);
        result.Items.Should().ContainSingle();
    }

    private Task<IPaginate<ReturningRequest>> GetAsync(
        string? search = null,
        List<ReturningRequestState>? states = null,
        DateTime? returnedDate = null,
        string sortBy = "createdDate",
        bool sortDesc = true,
        int page = 1,
        int pageSize = 10) =>
        Sut.GetReturningRequestsAsync(
            Location.HCM,
            search,
            states,
            returnedDate,
            sortBy,
            sortDesc,
            page,
            pageSize);

    private Task SeedSortableRequests() => SeedAsync(
        MakeRequest(
            "LA000003", "Monitor", "charlie", new DateTime(2026, 1, 1),
            ReturningRequestState.Completed, acceptedBy: "charlieadmin",
            returnedDate: new DateTime(2026, 2, 1),
            createdAt: new DateTime(2026, 3, 1)),
        MakeRequest(
            "LA000001", "Laptop", "alice", new DateTime(2026, 1, 2),
            ReturningRequestState.WaitingForReturning,
            createdAt: new DateTime(2026, 3, 2)),
        MakeRequest(
            "LA000002", "Printer", "zach", new DateTime(2026, 1, 3),
            ReturningRequestState.Completed, acceptedBy: "zachadmin",
            returnedDate: new DateTime(2026, 2, 3),
            createdAt: new DateTime(2026, 3, 3)));
}
