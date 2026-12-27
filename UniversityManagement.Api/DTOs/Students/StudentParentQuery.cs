using UniversityManagement.Api.DTOs.Common;

namespace UniversityManagement.Api.DTOs.Students;

public class StudentParentQuery : PageRequest
{
    public int? StudentId { get; set; }
}
