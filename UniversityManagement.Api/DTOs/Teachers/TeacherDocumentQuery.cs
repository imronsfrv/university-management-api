using UniversityManagement.Api.DTOs.Common;

namespace UniversityManagement.Api.DTOs.Teachers;

public class TeacherDocumentQuery : PageRequest
{
    public int? TeacherId { get; set; }
}
