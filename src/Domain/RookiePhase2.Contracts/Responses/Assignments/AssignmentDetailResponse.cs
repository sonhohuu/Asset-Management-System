namespace RookiePhase2.Contracts.Responses.Assignments;

public class AssignmentDetailResponse
{
    public Guid Id { get; set; }
    public string AssetCode { get; set; } = null!;
    public string AssetName { get; set; } = null!;
    public string Specification { get; set; } = null!;
    public string AssignedTo { get; set; } = null!;
    public string AssignedBy { get; set; } = null!;
    public DateTime AssignedDate { get; set; }
    public int State { get; set; }
    public string? Note { get; set; }
}

public class AssignmentDetailWithUserFullNameResponse
{
    public Guid Id { get; set; }
    public Guid AssetId { get; set; }
    public Guid AssignedToUserId { get; set; }
    public string AssetCode { get; set; } = null!;
    public string AssetName { get; set; } = null!;
    public string Specification { get; set; } = null!;
    public string AssignedToUsername { get; set; } = null!;
    public string AssignedToStaffCode { get; set; } = null!;
    public string AssignedToFullName { get; set; } = null!;
    public DateTime AssignedDate { get; set; }
    public string? Note { get; set; }
}
