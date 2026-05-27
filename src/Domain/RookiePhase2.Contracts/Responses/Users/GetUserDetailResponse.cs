using RookiePhase2.Domain.Enums;

namespace RookiePhase2.Contracts.Responses.Users;

public class GetUserDetailResponse
{
    public Guid Id { get; init; }
    public string StaffCode { get; init; } = string.Empty;
    public Location Location { get; init; }
    public string Username { get; init; } = string.Empty;
    public string FirstName { get; init; } = string.Empty;
    public string LastName { get; init; } = string.Empty;
    public string DateOfBirth { get; init; } = string.Empty;
    public Gender Gender { get; init; }
    public string JoinedDate { get; init; } = string.Empty;
    public Role Type { get; init; }
}