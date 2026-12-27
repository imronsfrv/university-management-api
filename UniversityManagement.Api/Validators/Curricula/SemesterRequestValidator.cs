using FluentValidation;
using UniversityManagement.Api.DTOs.Curricula;
using UniversityManagement.Api.Validators.Common;

namespace UniversityManagement.Api.Validators.Curricula;

public class SemesterRequestValidator : AbstractValidator<SemesterRequest>
{
    public SemesterRequestValidator()
    {
        RuleFor(r => r.AcademicYearId).Reference("Учебный год");
        RuleFor(r => r.Number).InclusiveBetween((byte)1, (byte)2).WithName("Номер семестра");
        RuleFor(r => r.StartDate).NotEmpty().WithName("Дата начала");
        RuleFor(r => r.EndDate).GreaterThan(r => r.StartDate)
            .WithMessage("Дата окончания должна быть позже даты начала");
    }
}
