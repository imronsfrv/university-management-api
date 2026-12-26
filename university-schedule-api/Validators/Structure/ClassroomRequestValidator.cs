using FluentValidation;
using university_schedule_api.DTOs.Structure;
using university_schedule_api.Validators.Common;

namespace university_schedule_api.Validators.Structure;

public class ClassroomRequestValidator : AbstractValidator<ClassroomRequest>
{
    public ClassroomRequestValidator()
    {
        RuleFor(r => r.Number).GreaterThan(0).WithName("Номер");
        RuleFor(r => r.BuildingId).Reference("Корпус");
        RuleFor(r => r.ClassroomTypeId).Reference("Тип аудитории");
        RuleFor(r => r.Name).OptionalText(50, "Название");
        RuleFor(r => r.Floor).InclusiveBetween((short)-5, (short)100).WithName("Этаж");
        RuleFor(r => r.Capacity).GreaterThan((short)0).WithName("Вместимость");
        RuleFor(r => r.Equipment).OptionalText(500, "Оснащение");
    }
}
