namespace RookiePhase2.Domain.Entities;

public class ReturningRequest : CreationAudited
{
    public Guid AssignmentId { get; set; }
    public Guid RequestedByUserId { get; set; }
    public Guid? AcceptedByUserId { get; set; }
    public ReturningRequestState State { get; set; }

    public virtual Assignment Assignment { get; set; }
    public User RequestedByUser { get; set; }
    public User? AcceptedByUser { get; set; }
}
