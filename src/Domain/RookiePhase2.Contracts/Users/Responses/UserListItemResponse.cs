namespace RookiePhase2.Contracts.Responses.Users;

public class UserListItemResponse
{
    public Guid     Id         { get; set; }
    public string   StaffCode  { get; set; } = string.Empty;
    public string   FullName   { get; set; } = string.Empty;
    public string   Username   { get; set; } = string.Empty;
    public DateTime JoinedDate { get; set; }
    public string   Type       { get; set; } = string.Empty;
}
