using RookiePhase2.Domain.Enums;

namespace RookiePhase2.Contracts.Requests.Assets;

public class CreateAssetRequest
{
    public string AssetName { get; init; } = string.Empty;
    public Guid CategoryId { get; init; }
    public string Specification { get; init; } = string.Empty;
    public DateTime InstalledDate { get; init; }
    public AssetState State { get; init; }
}
