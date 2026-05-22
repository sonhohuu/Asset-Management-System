namespace RookiePhase2.Domain.Abstraction;

public interface IDeleteAuditable : IModificationAuditable
{
    public bool IsDeleted => DeletedAtUtc != null;

    public string? DeleterId { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
}

public class DeletionAudited : ModificationAudited, IDeleteAuditable
{
    public bool IsDeleted => DeletedAtUtc != null;
    public string? DeleterId { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
}
