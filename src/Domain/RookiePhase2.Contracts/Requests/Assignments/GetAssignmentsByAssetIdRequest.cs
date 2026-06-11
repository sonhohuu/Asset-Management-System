using System.ComponentModel.DataAnnotations;

namespace RookiePhase2.Contracts.Requests.Assignments;

public class GetAssignmentsByAssetIdRequest
{
    [Range(1, int.MaxValue)]
    public int Page { get; set; } = 1;

    [Range(1, 100)]
    public int PageSize { get; set; } = 5;

    [Required]
    public Guid AssetId { get; set; }
}
