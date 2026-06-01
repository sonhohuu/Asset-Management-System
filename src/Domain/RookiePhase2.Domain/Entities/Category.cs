namespace RookiePhase2.Domain.Entities;

public class Category : DeletionAudited
{
    public string Name { get; set; }
    public string Prefix { get; set; }

    public virtual ICollection<Asset> Assets { get; set; }
}
