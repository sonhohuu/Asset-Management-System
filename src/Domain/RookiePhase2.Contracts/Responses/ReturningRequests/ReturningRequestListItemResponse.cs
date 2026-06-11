using RookiePhase2.Domain.Enums;

namespace RookiePhase2.Contracts.Responses.ReturningRequests;

public class ReturningRequestListItemResponse
{
    public Guid Id { get; set; }
    public Guid AssignmentId { get; set; }
    public string AssetCode { get; set; } = string.Empty;
    public string AssetName { get; set; } = string.Empty;
    public string RequestedBy { get; set; } = string.Empty;
    public DateTime AssignedDate { get; set; }
    public string? AcceptedBy { get; set; }
    public DateTime? ReturnedDate { get; set; }
    public ReturningRequestState State { get; set; }
}
