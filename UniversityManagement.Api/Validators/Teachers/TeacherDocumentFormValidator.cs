using UniversityManagement.Api.DTOs.Teachers;
using UniversityManagement.Api.Validators.Common;

namespace UniversityManagement.Api.Validators.Teachers;

public class TeacherDocumentFormValidator : DocumentFormValidator<TeacherDocumentForm>
{
    public TeacherDocumentFormValidator() : base(seriesLength: 50) =>
        RuleFor(r => r.TeacherId).Reference("Преподаватель");
}
