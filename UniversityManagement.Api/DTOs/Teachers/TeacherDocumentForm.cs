using UniversityManagement.Api.DTOs.Common;

namespace UniversityManagement.Api.DTOs.Teachers;

public class TeacherDocumentForm : DocumentForm
{
    public int TeacherId { get; set; }
}
