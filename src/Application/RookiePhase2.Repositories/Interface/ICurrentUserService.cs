namespace RookiePhase2.Repositories.Interface;

public interface ICurrentUserService
{
    public Guid? UserId { get; set; }
    public string UserName { get; set; }
    public bool IsAuthenticated { get; set; }
    public bool IsFirstLogin { get; set; }
    public string Role { get; set; }
    public string Location { get; set; }
}
