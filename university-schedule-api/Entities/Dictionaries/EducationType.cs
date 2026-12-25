using university_schedule_api.Entities.Students;
using university_schedule_api.Entities.Teachers;

namespace university_schedule_api.Entities.Dictionaries;

public class EducationType
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;

    public ICollection<TeacherDocument> TeacherDocuments { get; } = [];
    public ICollection<StudentDocument> StudentDocuments { get; } = [];
}
