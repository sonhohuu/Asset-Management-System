using RookiePhase2.Domain.Enums;

namespace RookiePhase2.Contracts.Responses.Assignments;

public class AssignmentListItemResponse
{
    public Guid Id { get; set; }
    public string AssetCode { get; set; } = string.Empty;
    public string AssetName { get; set; } = string.Empty;
    public string AssignedTo { get; set; } = string.Empty;
    public string AssignedBy { get; set; } = string.Empty;
    public DateTime AssignedDate { get; set; }
    public AssignmentState State { get; set; }
}
