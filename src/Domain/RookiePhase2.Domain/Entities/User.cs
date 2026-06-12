namespace RookiePhase2.Domain.Entities;

public class User : DeletionAudited
{
    public string StaffCode { get; set; } = null!;
    public string FirstName { get; set; } = null!;
    public string LastName { get; set; } = null!;
    public Gender Gender { get; set; }
    public string Username { get; set; } = null!;
    public string PasswordHashed { get; set; } = null!;
    public DateTime DateOfBirth { get; set; }
    public DateTime JoinedDate { get; set; }
    public Role Role { get; set; }
    public Location Location { get; set; }
    public bool HasChangedPasswordFirstTime { get; set; }

    public virtual ICollection<RefreshToken> RefreshTokens { get; set; }

    public virtual ICollection<Assignment> AssignmentsCreated { get; set; }
    public virtual ICollection<Assignment> AssignmentsReceived { get; set; }
    public virtual ICollection<ReturningRequest> ReturningRequestsCreated { get; set; }
    public virtual ICollection<ReturningRequest> ReturningRequestsAccepted { get; set; }
}
