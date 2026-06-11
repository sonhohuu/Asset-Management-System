using System.Text.Json.Serialization;

namespace RookiePhase2.Contracts.Requests.Assignments;

public class UpdateAssignmentRequest
{
    [JsonIgnore]
    public Guid Id { get; set; }
    public Guid AssetId { get; set; }
    public Guid AssignedToUserId { get; set; }
    public DateTime AssignedDate { get; set; }
    public string Note { get; set; } = null!;
}
