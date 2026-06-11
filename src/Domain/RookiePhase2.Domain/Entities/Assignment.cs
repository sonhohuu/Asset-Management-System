namespace RookiePhase2.Domain.Entities;

public class Assignment : DeletionAudited
{
    public Guid AssignedByUserId { get; set; }
    public User AssignedByUser { get; set; }
    public Guid AssignedToUserId { get; set; }
    public User AssignedToUser { get; set; }
    public Guid AssetId { get; set; }
    public Asset Asset { get; set; }
    public DateTime AssignedDate { get; set; }
    public DateTime? ReturnedDate { get; set; }
    public string Note { get; set; }
    public AssignmentState State { get; set; }
    public ICollection<ReturningRequest> ReturningRequests { get; set; } = [];
}
