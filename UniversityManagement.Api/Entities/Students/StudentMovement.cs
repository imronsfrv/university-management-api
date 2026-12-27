using UniversityManagement.Api.Entities.Common;
using UniversityManagement.Api.Entities.Structure;
using UniversityManagement.Api.Enums;

namespace UniversityManagement.Api.Entities.Students;

/// <summary>One order about a student: the history that the periods in groups do not tell.</summary>
public class StudentMovement : BaseEntity
{
    public int StudentId { get; set; }
    public StudentMovementType Type { get; set; }
    public string OrderNumber { get; set; } = null!;
    public DateOnly Date { get; set; }
    public string? Reason { get; set; }

    /// <summary>The group after the order; for an expulsion and a graduation, the group left.</summary>
    public int GroupId { get; set; }

    /// <summary>Only for a transfer.</summary>
    public int? PreviousGroupId { get; set; }

    public Student Student { get; set; } = null!;
    public Group Group { get; set; } = null!;
    public Group? PreviousGroup { get; set; }
}
