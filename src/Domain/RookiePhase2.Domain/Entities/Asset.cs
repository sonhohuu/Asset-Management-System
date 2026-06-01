namespace RookiePhase2.Domain.Entities;

public class Asset : DeletionAudited
{
    public string AssetCode { get; set; }
    public string Name { get; set; }
    public string Specification { get; set; }
    public DateTime InstalledDate { get; set; }
    public AssetStatus Status { get; set; }

    public Guid CategoryId { get; set; }
    public virtual Category Category { get; set; }
}