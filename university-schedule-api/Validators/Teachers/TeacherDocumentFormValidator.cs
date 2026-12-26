using university_schedule_api.DTOs.Teachers;
using university_schedule_api.Validators.Common;

namespace university_schedule_api.Validators.Teachers;

public class TeacherDocumentFormValidator : DocumentFormValidator<TeacherDocumentForm>
{
    public TeacherDocumentFormValidator() : base(seriesLength: 50) =>
        RuleFor(r => r.TeacherId).Reference("Преподаватель");
}
