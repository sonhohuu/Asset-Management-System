namespace RookiePhase2.Repositories.Persistence.Data;

public static class AssignmentsData
{
    private const int HistoricalAssignmentsPerAsset = 14;

    private static readonly Guid HcmAdminId =
        new("9f2a11e5-89a1-43ae-a139-1a128521d887");

    private static readonly Guid HnAdminId =
        new("6d5896bd-dd8e-4366-8985-285b504bdb6a");

    public static readonly List<Assignment> Assignments = BuildAssignments();

    private static List<Assignment> BuildAssignments()
    {
        var assignments = new List<Assignment>();
        var users = UsersData.Users;
        var assets = AssetsData.Assets;
        var assignmentNumber = 1;

        for (var assetIndex = 0; assetIndex < assets.Count; assetIndex++)
        {
            var asset = assets[assetIndex];

            for (var historyIndex = 0;
                 historyIndex < HistoricalAssignmentsPerAsset;
                 historyIndex++)
            {
                var userIndex =
                    (assetIndex * HistoricalAssignmentsPerAsset + historyIndex) %
                    users.Count;
                var assignedDate = new DateTime(2018, 1, 1)
                    .AddDays(assetIndex * 210 + historyIndex * 13);
                var state = historyIndex % 2 == 0
                    ? AssignmentState.Returned
                    : AssignmentState.Declined;

                assignments.Add(Create(
                    assignmentNumber++,
                    asset.Id,
                    users[userIndex].Id,
                    historyIndex % 2 == 0 ? HcmAdminId : HnAdminId,
                    assignedDate,
                    state,
                    $"Seeded assignment history {historyIndex + 1} for {asset.AssetCode}."));
            }
        }

        AddLatestAssignments(assignments, ref assignmentNumber);
        return assignments;
    }

    private static void AddLatestAssignments(
        List<Assignment> assignments,
        ref int assignmentNumber)
    {
        var latestAssignments = new[]
        {
            Latest(1, "97a2e321-a986-4c0e-193e-d9d5296ab1a9",
                new DateTime(2025, 1, 12), AssignmentState.Returned),
            Latest(2, HcmAdminId.ToString(),
                new DateTime(2025, 3, 15), AssignmentState.Accepted),
            Latest(3, "70ddf45d-8a51-4a12-1e70-575f1b0f54d3",
                new DateTime(2026, 6, 10), AssignmentState.WaitingForAcceptance),
            Latest(4, "0679859d-89d5-449b-9cd4-614b70852ab8",
                new DateTime(2025, 4, 8), AssignmentState.Declined),
            Latest(5, "9cc8bb30-a1e7-4917-ebaa-c47c816535c1",
                new DateTime(2025, 5, 20), AssignmentState.Returned),
            Latest(6, "70d00e10-22ef-4060-4fa8-d5f33328d249",
                new DateTime(2025, 7, 9), AssignmentState.WaitingForReturning),
            Latest(7, HnAdminId.ToString(),
                new DateTime(2025, 8, 11), AssignmentState.Returned),
            Latest(8, "18cd228d-bf0f-4801-c413-f510737b277d",
                new DateTime(2025, 9, 17), AssignmentState.Declined),
            Latest(9, "1d526321-e84b-427d-637d-5dc463c1d7bb",
                new DateTime(2025, 12, 1), AssignmentState.Accepted),
        };

        foreach (var latest in latestAssignments)
        {
            assignments.Add(Create(
                assignmentNumber++,
                latest.AssetId,
                latest.AssignedToUserId,
                assignmentNumber % 2 == 0 ? HcmAdminId : HnAdminId,
                latest.AssignedDate,
                latest.State,
                $"Latest seeded assignment for asset {latest.AssetId}."));
        }
    }

    private static LatestAssignment Latest(
        int assetNumber,
        string assignedToUserId,
        DateTime assignedDate,
        AssignmentState state)
    {
        return new LatestAssignment(
            AssetId: new Guid(
                $"8A8F5D1D-1F39-4A4E-9D8E-0F6F0F9A2{assetNumber:D3}"),
            AssignedToUserId: new Guid(assignedToUserId),
            AssignedDate: assignedDate,
            State: state);
    }

    private static Assignment Create(
        int assignmentNumber,
        Guid assetId,
        Guid assignedToUserId,
        Guid assignedByUserId,
        DateTime assignedDate,
        AssignmentState state,
        string note)
    {
        return new Assignment
        {
            Id = new Guid(
                $"8A8F5D1D-1F39-4A4E-9D8E-0F6F0F9A{assignmentNumber:D4}"),
            AssetId = assetId,
            AssignedToUserId = assignedToUserId,
            AssignedByUserId = assignedByUserId,
            AssignedDate = assignedDate,
            State = state,
            Note = note,
        };
    }

    private sealed record LatestAssignment(
        Guid AssetId,
        Guid AssignedToUserId,
        DateTime AssignedDate,
        AssignmentState State);
}
