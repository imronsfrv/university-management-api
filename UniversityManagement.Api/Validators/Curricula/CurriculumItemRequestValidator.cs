using FluentValidation;
using UniversityManagement.Api.DTOs.Curricula;
using UniversityManagement.Api.Validators.Common;

namespace UniversityManagement.Api.Validators.Curricula;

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
