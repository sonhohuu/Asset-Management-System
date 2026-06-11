using RookiePhase2.Domain.Enums;
using System.ComponentModel.DataAnnotations;

namespace RookiePhase2.Contracts.Requests.Assignments;

public class GetAssignmentListRequest
{
    [Range(1, int.MaxValue)]
    public int Page { get; set; } = 1;

    [Range(1, 100)]
    public int PageSize { get; set; } = 5;

    public string? Search { get; set; }

    public List<AssignmentState>? States { get; set; }

    public DateTime? AssignedDate { get; set; }

    public string SortBy { get; set; } = "assignedDate";

    public string SortDir { get; set; } = "desc";
}
