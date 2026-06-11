namespace RookiePhase2.Contracts.Requests.Assignments;

public class GetMyAssignmentListRequest
{
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 5;
    public string? SortBy { get; set; }
    public string? SortDir { get; set; }
}
