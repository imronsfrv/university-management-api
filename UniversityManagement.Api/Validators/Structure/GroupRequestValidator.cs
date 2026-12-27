using FluentValidation;
using UniversityManagement.Api.DTOs.Structure;
using UniversityManagement.Api.Validators.Common;

namespace UniversityManagement.Api.Validators.Structure;

public class GroupRequestValidator : AbstractValidator<GroupRequest>
{
    public GroupRequestValidator()
    {
        RuleFor(r => r.Name).RequiredText(50, "Название");
        RuleFor(r => r.SpecialtyId).Reference("Специальность");
        RuleFor(r => r.EducationTypeId).Reference("Вид образования");
        RuleFor(r => r.StudyForm).IsInEnum().WithName("Форма обучения");
        RuleFor(r => r.Course).InclusiveBetween((byte)1, (byte)6).WithName("Курс");
        RuleFor(r => r.AdmissionYear).InclusiveBetween((short)1990, (short)2100).WithName("Год поступления");
    }
}
