namespace RookiePhase2.Contracts.Responses.Authentication;

public class SignInResponse
{
    public string Token { get; set; }
    public int Location { get; set; }
    public int Role { get; set; }
    public bool HasChangedPasswordFirstTime { get; set; }
}
