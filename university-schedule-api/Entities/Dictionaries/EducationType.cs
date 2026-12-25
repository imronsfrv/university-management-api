using university_schedule_api.Entities.Common;
using university_schedule_api.Entities.Students;
using university_schedule_api.Entities.Teachers;

namespace university_schedule_api.Entities.Dictionaries;

public class EducationType : BaseEntity
{
    public string Name { get; set; } = null!;

    public ICollection<TeacherDocument> TeacherDocuments { get; } = [];
    public ICollection<StudentDocument> StudentDocuments { get; } = [];
}
