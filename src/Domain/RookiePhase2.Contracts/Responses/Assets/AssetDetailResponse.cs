using RookiePhase2.Domain.Enums;

namespace RookiePhase2.Contracts.Responses.Assets;

public class AssetDetailResponse
{
    public Guid Id { get; set; }
    public string AssetCode { get; set; } = null!;
    public string AssetName { get; set; } = null!;
    public Guid CategoryId { get; set; }
    public string CategoryName { get; set; } = null!;
    public string Specification { get; set; } = null!;
    public DateTime InstalledDate { get; set; }
    public AssetState State { get; set; }
    public string Location { get; set; } = null!;
    public List<AssetHistoryAssignmentResponse> HistoricalAssignments { get; set; } = new();
}

public class AssetHistoryAssignmentResponse
{
    public Guid Id { get; set; }
    public DateTime AssignedDate { get; set; }
    public string AssignedTo { get; set; } = null!;
    public string AssignedBy { get; set; } = null!;
    public DateTime? ReturnedDate { get; set; }
}


