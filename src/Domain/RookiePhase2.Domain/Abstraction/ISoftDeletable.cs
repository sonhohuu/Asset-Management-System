namespace RookiePhase2.Domain.Abstraction;

public interface ISoftDeletable
{
    public bool IsDeleted { get; set; }
}