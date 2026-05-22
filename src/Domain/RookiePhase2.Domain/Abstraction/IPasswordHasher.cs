namespace RookiePhase2.Domain.Abstraction;

public interface IPasswordHasher
{
    string Hash(string password);
    bool Verify(string password, string passwordHashed);
}