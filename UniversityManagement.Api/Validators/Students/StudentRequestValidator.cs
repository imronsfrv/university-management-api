using FluentValidation;
using UniversityManagement.Api.DTOs.Students;
using UniversityManagement.Api.Validators.Common;

namespace UniversityManagement.Api.Validators.Students;

public class StudentRequestValidator : AbstractValidator<StudentRequest>
{
    private static readonly DateOnly OldestBirthDate = new(1900, 1, 1);

    public StudentRequestValidator(TimeProvider time)
    {
        RuleFor(r => r.LastName).RequiredText(100, "Фамилия");
        RuleFor(r => r.FirstName).RequiredText(100, "Имя");
        RuleFor(r => r.MiddleName).OptionalText(100, "Отчество");
        RuleFor(r => r.BirthDate).NotNull()
            .Must(date => date is null || date >= OldestBirthDate
                && date < DateOnly.FromDateTime(time.GetUtcNow().UtcDateTime))
            .WithMessage("Укажите настоящую дату рождения")
            .WithName("Дата рождения");
        RuleFor(r => r.Gender).NotNull().IsInEnum().WithName("Пол");
        RuleFor(r => r.Region).OptionalText(100, "Область");
        RuleFor(r => r.City).OptionalText(100, "Город");
        RuleFor(r => r.District).OptionalText(100, "Район");
        RuleFor(r => r.VillageCouncil).OptionalText(100, "Сельсовет");
        RuleFor(r => r.Village).OptionalText(100, "Село");
        RuleFor(r => r.Address).OptionalText(300, "Адрес");
        RuleFor(r => r.Phone).OptionalText(30, "Телефон");
        RuleFor(r => r.Email).OptionalText(150, "Электронная почта");
        RuleFor(r => r.Email).EmailAddress().When(r => !string.IsNullOrWhiteSpace(r.Email))
            .WithName("Электронная почта");
        RuleFor(r => r.Education).OptionalText(150, "Образование");
        RuleFor(r => r.MilitaryBranch).OptionalText(100, "Тип войск");
        RuleFor(r => r.MilitaryUnit).OptionalText(100, "Воинская часть");
        RuleFor(r => r.MilitaryRank).OptionalText(100, "Воинское звание");
        RuleFor(r => r.MaritalStatus).OptionalText(50, "Семейное положение");
        RuleFor(r => r.ChildrenCount).InclusiveBetween((short)0, (short)30).WithName("Количество детей");
    }
}
