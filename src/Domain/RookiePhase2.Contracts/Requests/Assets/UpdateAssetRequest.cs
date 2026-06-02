using RookiePhase2.Domain.Enums;
using System.Text.Json.Serialization;

namespace RookiePhase2.Contracts.Requests.Assets;

public class UpdateAssetRequest
{
    [JsonIgnore]
    public Guid Id { get; set; }
    public string Name { get; set; } = null!;
    public string Specification { get; set; } = null!;
    public DateTime InstalledDate { get; set; }
    public AssetState State { get; set; }
}
