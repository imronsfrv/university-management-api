using university_schedule_api.DTOs.Common;
using university_schedule_api.Enums;

namespace university_schedule_api.DTOs.Students;

/// <summary>Search looks at the order number.</summary>
public class StudentMovementQuery : PageRequest
{
    public int? StudentId { get; set; }
    public StudentMovementType? Type { get; set; }
}
