using university_schedule_api.Entities.Common;
using university_schedule_api.Entities.Dictionaries;

namespace university_schedule_api.Entities.Teachers;

public class TeacherDocument : ScannedDocument
{
    public int TeacherId { get; set; }

    public EducationType? EducationType { get; set; }
    public Teacher Teacher { get; set; } = null!;
}
