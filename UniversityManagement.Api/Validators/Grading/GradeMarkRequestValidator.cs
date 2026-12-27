using FluentValidation;
using UniversityManagement.Api.DTOs.Grading;
using UniversityManagement.Api.Validators.Common;

namespace UniversityManagement.Api.Validators.Grading;

public class GradeMarkRequestValidator : AbstractValidator<GradeMarkRequest>
{
    public GradeMarkRequestValidator()
    {
        RuleFor(m => m.StudentId).Reference("Студент");
        RuleFor(m => m.Score).InclusiveBetween((byte)2, (byte)5).WithName("Оценка");
        RuleFor(m => m)
            .Must(m => (m.Score is null ? 0 : 1) + (m.IsPassed is null ? 0 : 1) + (m.IsAbsent ? 1 : 0) <= 1)
            .OverridePropertyName("Score")
            .WithMessage("Укажите что-то одно: балл, зачёт или неявку");
    }
}
