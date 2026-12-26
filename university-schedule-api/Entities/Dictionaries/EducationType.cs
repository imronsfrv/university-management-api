using university_schedule_api.Entities.Common;
using university_schedule_api.Entities.Structure;
using university_schedule_api.Entities.Students;
using university_schedule_api.Entities.Teachers;

namespace university_schedule_api.Entities.Dictionaries;

public class EducationType : NamedEntity
{
    public ICollection<Group> Groups { get; } = [];
    public ICollection<TeacherDocument> TeacherDocuments { get; } = [];
    public ICollection<StudentDocument> StudentDocuments { get; } = [];
}
