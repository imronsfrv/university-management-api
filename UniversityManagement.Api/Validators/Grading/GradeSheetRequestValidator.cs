using FluentValidation;
using UniversityManagement.Api.DTOs.Grading;

namespace UniversityManagement.Api.Validators.Grading;

public class GradeSheetRequestValidator : AbstractValidator<GradeSheetRequest>
{
    public GradeSheetRequestValidator()
    {
        RuleFor(r => r.Grades).NotEmpty().WithName("Оценки");
        RuleFor(r => r.Grades)
            .Must(grades => grades.Select(g => g.StudentId).Distinct().Count() == grades.Count)
            .When(r => r.Grades is not null && r.Grades.All(g => g is not null))
            .WithMessage("Студент указан несколько раз");
        RuleForEach(r => r.Grades).NotNull().SetValidator(new GradeMarkRequestValidator());
    }
}
