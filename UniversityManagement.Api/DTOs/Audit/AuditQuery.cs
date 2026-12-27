using UniversityManagement.Api.DTOs.Common;
using UniversityManagement.Api.Enums;

namespace UniversityManagement.Api.DTOs.Audit;

/// <summary>
/// All filters are optional and add up. The newest come first. The filters about objects also limit
/// <c>logEntries</c> to the matching ones.
/// </summary>
public class AuditQuery : PageRequest
{
    public AuditQuery() => Descending = true;

    /// <summary>Who made the change.</summary>
    public int? UserId { get; set; }

    /// <summary>Whose account was changed.</summary>
    public int? TargetUserId { get; set; }

    public int? OperationId { get; set; }
    public string? EntityName { get; set; }
    public int? EntityId { get; set; }
    public AuditPeriod? PeriodType { get; set; }

    /// <summary>Inclusive; ignored when <see cref="PeriodType"/> is set.</summary>
    public DateOnly? StartDate { get; set; }

    /// <summary>Inclusive; ignored when <see cref="PeriodType"/> is set.</summary>
    public DateOnly? EndDate { get; set; }
}
