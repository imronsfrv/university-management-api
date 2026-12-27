using UniversityManagement.Api.Attributes;

namespace UniversityManagement.Api.Entities.Common;

public abstract class BaseEntity : IEntity
{
    public int Id { get; set; }

    // The dates are set automatically; the audit log has its own.
    [AuditIgnore]
    public DateTime CreatedAt { get; set; }

    [AuditIgnore]
    public DateTime? UpdatedAt { get; set; }

    public bool IsDeleted { get; set; }
}
