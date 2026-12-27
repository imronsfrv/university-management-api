using UniversityManagement.Api.Entities.Access;

namespace UniversityManagement.Api.Entities.Audit;

/// <summary>One save: who changed data, when and from where.</summary>
public class AuditLog
{
    public int Id { get; set; }
    public DateTime CreatedAt { get; set; }
    public int? UserId { get; set; }
    public string? IpAddress { get; set; }

    public User? User { get; set; }
    public ICollection<AuditLogEntry> Entries { get; } = [];
}
