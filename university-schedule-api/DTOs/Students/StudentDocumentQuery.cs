using university_schedule_api.DTOs.Common;

namespace university_schedule_api.DTOs.Students;

public class StudentDocumentQuery : PageRequest
{
    public int? StudentId { get; set; }
}
