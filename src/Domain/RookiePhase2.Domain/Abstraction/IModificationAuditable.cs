namespace RookiePhase2.Domain.Abstraction;

public interface IModificationAuditable
{
    public string? LastModifiedBy { get; set; }
    public DateTime? LastModifiedAtUtc { get; set; }
}