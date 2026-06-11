namespace RookiePhase2.Contracts.Responses.Users;

public class UserPageLookupResponse
{
    public Guid UserId { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }
    public int TotalCount { get; set; }
    public int TotalPages { get; set; }
}
