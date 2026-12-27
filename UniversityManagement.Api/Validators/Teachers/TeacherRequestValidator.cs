using FluentValidation;
using UniversityManagement.Api.DTOs.Teachers;
using UniversityManagement.Api.Validators.Common;

namespace UniversityManagement.Api.Validators.Teachers;

public class TeacherRequestValidator : AbstractValidator<TeacherRequest>
{
    private const decimal MaxRate = 1.5m;
    private static readonly DateOnly OldestBirthDate = new(1900, 1, 1);

    public TeacherRequestValidator(TimeProvider time)
    {
        RuleFor(r => r.LastName).RequiredText(100, "Фамилия");
        RuleFor(r => r.FirstName).RequiredText(100, "Имя");
        RuleFor(r => r.MiddleName).OptionalText(100, "Отчество");
        RuleFor(r => r.BirthDate)
            .Must(date => date is null || date >= OldestBirthDate
                && date < DateOnly.FromDateTime(time.GetUtcNow().UtcDateTime))
            .WithMessage("Укажите настоящую дату рождения")
            .WithName("Дата рождения");
        RuleFor(r => r.Gender).IsInEnum().WithName("Пол");
        RuleFor(r => r.Address).OptionalText(300, "Адрес");
        RuleFor(r => r.Phone).OptionalText(30, "Телефон");
        RuleFor(r => r.Email).OptionalText(150, "Электронная почта");
        RuleFor(r => r.Email).EmailAddress().When(r => !string.IsNullOrWhiteSpace(r.Email))
            .WithName("Электронная почта");
        RuleFor(r => r.MaritalStatus).OptionalText(50, "Семейное положение");
        RuleFor(r => r.ChildrenCount).InclusiveBetween((short)0, (short)30).WithName("Количество детей");
        RuleFor(r => r.DepartmentId).Reference("Кафедра");
        RuleFor(r => r.PositionId).Reference("Должность");
        RuleFor(r => r.Rate)
            .Must(rate => rate is > 0 and <= MaxRate && decimal.Round(rate, 2) == rate)
            .WithMessage("Ставка должна быть больше 0 и не больше 1,5, не более двух знаков после запятой")
            .WithName("Ставка");
        RuleFor(r => r.Specialization).OptionalText(250, "Специализация");
        RuleFor(r => r.AcademicDegree).OptionalText(100, "Учёная степень");
        RuleFor(r => r.AcademicTitle).OptionalText(100, "Учёное звание");
    }
}
