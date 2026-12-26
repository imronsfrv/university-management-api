using university_schedule_api.DTOs.Common;

namespace university_schedule_api.DTOs.Teachers;

public class TeacherDocumentForm : DocumentForm
{
    public int TeacherId { get; set; }
}
