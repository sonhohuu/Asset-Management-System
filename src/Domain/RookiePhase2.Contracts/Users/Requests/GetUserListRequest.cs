using RookiePhase2.Domain.Enums;
using System.ComponentModel.DataAnnotations;

namespace RookiePhase2.Contracts.Requests.Users;

public class GetUserListRequest
{
    [Range(1, int.MaxValue)] public int Page { get; set; } = 1;
    [Range(1, 100)]          public int PageSize { get; set; } = 5;
    public string? Search  { get; set; }
    public Role?   Type    { get; set; }
    public string  SortBy  { get; set; } = "JoinedDate";
    public string  SortDir { get; set; } = "desc";
}
