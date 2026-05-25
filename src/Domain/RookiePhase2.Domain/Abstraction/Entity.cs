namespace RookiePhase2.Domain.Abstraction;

public class Entity : IEntity
{
    [Key] public Guid Id { get; set; }

}

public interface IEntity
{
    [Key] public Guid Id { get; set; }
}