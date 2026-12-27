using UniversityManagement.Api.Entities.Common;
using UniversityManagement.Api.Entities.Dictionaries;

namespace UniversityManagement.Api.Entities.Students;

public class StudentDocument : ScannedDocument
{
    public int StudentId { get; set; }

    public EducationType? EducationType { get; set; }
    public Student Student { get; set; } = null!;
}
