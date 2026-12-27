using UniversityManagement.Api.DTOs.Common;

namespace UniversityManagement.Api.DTOs.Students;

public class StudentDocumentQuery : PageRequest
{
    public int? StudentId { get; set; }
}
