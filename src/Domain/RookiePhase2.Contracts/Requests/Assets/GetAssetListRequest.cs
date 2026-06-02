using RookiePhase2.Domain.Enums;
using System.ComponentModel.DataAnnotations;

namespace RookiePhase2.Contracts.Requests.Assets;

public class GetAssetListRequest
{
    [Range(1, int.MaxValue)] public int Page { get; set; } = 1;
    [Range(1, 100)] public int PageSize { get; set; } = 5;
    public string? Search { get; set; }
    public List<AssetState>? States { get; set; }
    public List<Guid>? CategoryIds { get; set; }
    public string SortBy { get; set; } = "AssetCode";
    public string SortDir { get; set; } = "asc";
}
