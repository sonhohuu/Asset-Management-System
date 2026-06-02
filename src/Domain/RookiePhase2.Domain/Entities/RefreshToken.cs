namespace RookiePhase2.Domain.Entities;

public class RefreshToken : DeletionAudited
{
    public string TokenHashed { get; set; }
    public Guid UserId { get; set; }
    public virtual User User { get; set; }
    public DateTime ExpiresAt { get; set; }
    public DateTime? RevokedAt { get; set; }
    public Guid ReplaceByTokenId { get; set; }

}
