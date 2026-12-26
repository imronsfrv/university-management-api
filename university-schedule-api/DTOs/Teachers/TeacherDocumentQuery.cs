using university_schedule_api.DTOs.Common;

namespace university_schedule_api.DTOs.Teachers;

public class TeacherDocumentQuery : PageRequest
{
    public int? TeacherId { get; set; }
}
