using UniversityManagement.Api.Entities.Access;
using UniversityManagement.Api.Enums;

namespace UniversityManagement.Api.Entities.Audit;

/// <summary>One object changed within an <see cref="AuditLog"/>.</summary>
public class AuditLogEntry
{
    public long Id { get; set; }
    public int AuditLogId { get; set; }
    public AuditOperation Operation { get; set; }
    public string EntityName { get; set; } = null!;
    public int? EntityId { get; set; }
    public int? TargetUserId { get; set; }

    /// <summary>JSON array of <c>{ name, oldValue, newValue }</c>.</summary>
    public string Changes { get; set; } = null!;

    public AuditLog AuditLog { get; set; } = null!;
    public User? TargetUser { get; set; }
}
