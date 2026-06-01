namespace RookiePhase2.Services.Common.Constants;

public enum ErrorCodes
{
    BAD_REQUEST = 400,
    UNAUTHORIZED = 401,
    FORBIDDEN = 403,
    NOT_FOUND = 404,
    NOT_ACTIVE = 405,
    CHANGE_PASSWORD = 406,
    TIME_OUT = 408,
    ALREADY_EXISTS = 409,
    CHOOSE_ACCOUNT = 410,
    UNPROCESSABLE_ENTITY = 422,
    SERVER_ERROR = 500
}

public static class MessageKey
{
    #region Common Validation

    public const string Required = "{0} is required.";
    public const string Length = "{0} must be between {1} and {2} characters.";
    public const string MaxLength = "{0} must not exceed {1} characters.";
    public const string InvalidFormat = "{0} contains invalid characters.";
    public const string InvalidValue = "Invalid {0}.";
    public const string NotFound = "{0} not found.";

    #endregion
}
