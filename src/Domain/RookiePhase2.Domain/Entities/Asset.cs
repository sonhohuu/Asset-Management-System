namespace RookiePhase2.Domain.Entities;

public class Asset : ModificationAudited
{
    public string AssetCode { get; set; }
    public string AssetName { get; set; }
    public Guid CategoryId { get; set; }
    public DateTime InstalledDate { get; set; }
    public AssetState State { get; set; }
    public Location Location { get; set; }
    public string Specification { get; set; }

    public virtual Category Category { get; set; }

    public virtual ICollection<Assignment> HistoricalAssignments { get; set; }
}
