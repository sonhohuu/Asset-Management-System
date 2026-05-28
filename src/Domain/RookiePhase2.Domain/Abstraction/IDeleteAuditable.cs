namespace RookiePhase2.Domain.Abstraction;

public interface IDeleteAuditable : IModificationAuditable
{

    public string? DeleterId { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
}

public class DeletionAudited : ModificationAudited, IDeleteAuditable
{
    public string? DeleterId { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
}
