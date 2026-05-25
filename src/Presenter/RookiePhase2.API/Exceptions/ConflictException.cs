namespace RookiePhase2.API.Exceptions;

public sealed class ConflictException : Exception
{
    public ConflictException(string resourceName, object key)
        : base($"{resourceName} with key '{key}' already exists.")
    {
    }

    public ConflictException(string message)
        : base(message)
    {
    }
}
