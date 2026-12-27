using UniversityManagement.Api.DTOs.Common;
using UniversityManagement.Api.Enums;

namespace UniversityManagement.Api.DTOs.Students;

/// <summary>Search looks at the order number.</summary>
public class StudentMovementQuery : PageRequest
{
    public int? StudentId { get; set; }
    public StudentMovementType? Type { get; set; }
}
