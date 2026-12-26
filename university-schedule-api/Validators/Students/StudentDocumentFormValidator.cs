using university_schedule_api.DTOs.Students;
using university_schedule_api.Validators.Common;

namespace university_schedule_api.Validators.Students;

public class StudentDocumentFormValidator : DocumentFormValidator<StudentDocumentForm>
{
    public StudentDocumentFormValidator() : base(seriesLength: 30) =>
        RuleFor(r => r.StudentId).Reference("Студент");
}
