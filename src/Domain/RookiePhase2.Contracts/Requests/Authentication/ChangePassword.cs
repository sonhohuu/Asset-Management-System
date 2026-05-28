namespace RookiePhase2.Contracts.Requests.Authentication;

public class ChangePassword
{
    public string OldPassword { get; set; }
    public string NewPassword { get; set; }
}