using UniversityManagement.Api.Entities.Common;
using UniversityManagement.Api.Entities.Dictionaries;

namespace UniversityManagement.Api.Entities.Teachers;

public class TeacherDocument : ScannedDocument
{
    public int TeacherId { get; set; }

    public EducationType? EducationType { get; set; }
    public Teacher Teacher { get; set; } = null!;
}
