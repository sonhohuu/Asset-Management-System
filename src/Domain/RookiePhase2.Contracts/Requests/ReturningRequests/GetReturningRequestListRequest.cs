using RookiePhase2.Domain.Enums;
using System.ComponentModel.DataAnnotations;

namespace RookiePhase2.Contracts.Requests.ReturningRequests;

public class GetReturningRequestListRequest
{
    [Range(1, int.MaxValue)]
    public int Page { get; set; } = 1;

    [Range(1, 100)]
    public int PageSize { get; set; } = 5;

    public string? Search { get; set; }

    public List<ReturningRequestState>? States { get; set; }

    public DateTime? ReturnedDate { get; set; }

    public string SortBy { get; set; } = "createdDate";

    public string SortDir { get; set; } = "desc";
}
