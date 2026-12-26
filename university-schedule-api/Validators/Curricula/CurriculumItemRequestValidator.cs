using FluentValidation;
using university_schedule_api.DTOs.Curricula;
using university_schedule_api.Validators.Common;

namespace university_schedule_api.Validators.Curricula;

public class CurriculumItemRequestValidator : AbstractValidator<CurriculumItemRequest>
{
    public CurriculumItemRequestValidator()
    {
        RuleFor(r => r.CurriculumId).Reference("Учебный план");
        RuleFor(r => r.SubjectId).Reference("Предмет");
        RuleFor(r => r.ControlFormId).Reference("Форма контроля");
        RuleFor(r => r.Semester).InclusiveBetween((byte)1, (byte)12).WithName("Семестр");
        RuleFor(r => r.Hours).Cascade(CascadeMode.Stop)
            .NotNull().WithName("Часы")
            .Must(h => new[]
            {
                h.Lecture, h.Practice, h.Seminar, h.Lab, h.Consultation,
                h.Credit, h.Exam, h.Rating, h.Other, h.SelfStudy
            }.All(hours => hours >= 0))
            .WithMessage("Часы не могут быть отрицательными")
            .Must(h => h.Total() > 0)
            .WithMessage("Укажите часы хотя бы по одному виду работы");
    }
}
