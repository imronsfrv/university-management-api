using UniversityManagement.Api.Attributes;

namespace UniversityManagement.Api.Entities.Access;

public class RefreshToken
{
    public int Id { get; set; }
    public int UserId { get; set; }
    [AuditMasked]
    public byte[] TokenHash { get; set; } = null!;
    public DateTime CreatedAt { get; set; }
    public DateTime ExpiresAt { get; set; }
    public DateTime? RevokedAt { get; set; }
    public int? ReplacedById { get; set; }

    public RefreshToken? ReplacedBy { get; set; }
    public User User { get; set; } = null!;
    public ICollection<RefreshToken> Replaces { get; } = [];
}
