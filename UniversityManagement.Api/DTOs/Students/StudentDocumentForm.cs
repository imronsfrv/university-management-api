using UniversityManagement.Api.DTOs.Common;

namespace UniversityManagement.Api.DTOs.Students;

public class StudentDocumentForm : DocumentForm
{
    public int StudentId { get; set; }
}
