using UniversityManagement.Api.DTOs.Students;
using UniversityManagement.Api.Validators.Common;

namespace UniversityManagement.Api.Validators.Students;

public class StudentDocumentFormValidator : DocumentFormValidator<StudentDocumentForm>
{
    public StudentDocumentFormValidator() : base(seriesLength: 30) =>
        RuleFor(r => r.StudentId).Reference("Студент");
}
