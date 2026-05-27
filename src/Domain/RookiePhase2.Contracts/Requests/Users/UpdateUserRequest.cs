
using RookiePhase2.Domain.Enums;

namespace RookiePhase2.Contracts.Requests.Users;

public class UpdateUserRequest
{
    public string DateOfBirth { get; init; } = string.Empty;
    public Gender Gender { get; init; } = Gender.Male;
    public string JoinedDate { get; init; } = string.Empty;
    // Role
    public Role Type { get; init; } = Role.Staff;
}