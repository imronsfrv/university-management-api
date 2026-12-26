using university_schedule_api.Entities.Common;
using university_schedule_api.Entities.Dictionaries;

namespace university_schedule_api.Entities.Students;

public class StudentDocument : ScannedDocument
{
    public int StudentId { get; set; }

    public EducationType? EducationType { get; set; }
    public Student Student { get; set; } = null!;
}
