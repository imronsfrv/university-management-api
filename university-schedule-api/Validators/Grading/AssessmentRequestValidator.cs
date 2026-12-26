using FluentValidation;
using university_schedule_api.DTOs.Grading;
using university_schedule_api.Enums;
using university_schedule_api.Services.Grading;
using university_schedule_api.Validators.Common;

namespace university_schedule_api.Validators.Grading;

public class AssessmentRequestValidator : AbstractValidator<AssessmentRequest>
{
    public AssessmentRequestValidator()
    {
        RuleFor(r => r.TeachingAssignmentId).Reference("Дисциплина");
        RuleFor(r => r.Kind).IsInEnum().WithName("Вид мероприятия");
        RuleFor(r => r.Date).NotEmpty().WithName("Дата");
        RuleFor(r => r.Name).OptionalText(200, "Название");
        RuleFor(r => r.Name).NotEmpty().WithName("Название")
            .When(r => !AssessmentKinds.WithStatement.Contains(r.Kind));
        RuleFor(r => r.ControlFormId).GreaterThan(0).WithName("Форма контроля");
        RuleFor(r => r.ControlFormId).NotNull().WithName("Форма контроля")
            .When(r => r.Kind != AssessmentKind.Final);
    }
}
