using RookiePhase2.Domain.Enums;

namespace RookiePhase2.Contracts.Responses.Assets;

public class AssetListItemResponse
{
    public Guid Id { get; set; }
    public string AssetCode { get; set; } = string.Empty;
    public string AssetName { get; set; } = string.Empty;
    public string CategoryName { get; set; } = string.Empty;
    public AssetState State { get; set; }
}
