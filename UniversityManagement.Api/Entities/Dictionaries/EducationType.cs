using UniversityManagement.Api.Entities.Common;
using UniversityManagement.Api.Entities.Structure;
using UniversityManagement.Api.Entities.Students;
using UniversityManagement.Api.Entities.Teachers;

namespace UniversityManagement.Api.Entities.Dictionaries;

public class EducationType : NamedEntity
{
    public ICollection<Group> Groups { get; } = [];
    public ICollection<TeacherDocument> TeacherDocuments { get; } = [];
    public ICollection<StudentDocument> StudentDocuments { get; } = [];
}
