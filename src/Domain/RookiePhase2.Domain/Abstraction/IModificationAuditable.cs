namespace RookiePhase2.Domain.Abstraction;

public interface IModificationAuditable : ICreationAuditable
{
    public string? LastModifiedBy { get; set; }
    public DateTime? LastModifiedAtUtc { get; set; }
}

public class ModificationAudited : CreationAudited, IModificationAuditable
{
    public string? LastModifiedBy { get; set; }
    public DateTime? LastModifiedAtUtc { get; set; }
}