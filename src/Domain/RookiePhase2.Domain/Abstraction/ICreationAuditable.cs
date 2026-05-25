namespace RookiePhase2.Domain.Abstraction;

public interface ICreationAuditable : IEntity
{
    public string? CreatedBy { get; set; }
    public DateTime CreatedAtUtc { get; set; }
}

public class CreationAudited : Entity, ICreationAuditable
{
    public string? CreatedBy { get; set; }
    public DateTime CreatedAtUtc { get; set; }
}