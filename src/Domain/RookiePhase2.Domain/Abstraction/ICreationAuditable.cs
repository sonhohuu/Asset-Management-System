namespace RookiePhase2.Domain.Abstraction;

public interface ICreationAuditable
{
    public string? CreatedBy { get; set; }
    public DateTime CreatedAtUtc { get; set; }
}