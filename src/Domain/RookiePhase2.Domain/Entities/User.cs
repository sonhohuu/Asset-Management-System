using RookiePhase2.Domain.Abstraction;
using RookiePhase2.Domain.Enums;

namespace RookiePhase2.Domain.Entities;

public class User : IIdentifiable, IAuditable, ISoftDeletable
{
    public Guid Id { get; set; }
    public string StaffCode { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string Username { get; set; }
    public string PasswordHashed { get; set; }
    public DateTime DateOfBirth { get; set; }
    public DateTime JoinedDate { get; set; }
    public Role Role { get; set; }
    public Location Location { get; set; }
    public bool HasChangedPasswordFirstName { get; set; }
    public string? CreatedBy { get; set; }
    public DateTime CreatedAtUtc { get; set; }
    public string? LastModifiedBy { get; set; }
    public DateTime? LastModifiedAtUtc { get; set; }
    public bool IsDeleted { get; set; }
}