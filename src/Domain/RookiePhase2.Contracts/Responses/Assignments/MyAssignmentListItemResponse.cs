namespace RookiePhase2.Contracts.Responses.Assignments;

public class MyAssignmentListItemResponse
{
    public Guid Id { get; set; }
    public string AssetCode { get; set; } = null!;
    public string AssetName { get; set; } = null!;
    public string Category { get; set; } = null!;
    public DateOnly AssignedDate { get; set; }
    public int State { get; set; }
}
