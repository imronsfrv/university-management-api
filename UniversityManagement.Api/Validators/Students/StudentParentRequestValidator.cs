using FluentValidation;
using UniversityManagement.Api.DTOs.Students;
using UniversityManagement.Api.Validators.Common;

namespace UniversityManagement.Api.Validators.Students;

public class StudentParentRequestValidator : AbstractValidator<StudentParentRequest>
{
    public StudentParentRequestValidator()
    {
        RuleFor(r => r.StudentId).Reference("Студент");
        RuleFor(r => r.LastName).RequiredText(100, "Фамилия");
        RuleFor(r => r.FirstName).RequiredText(100, "Имя");
        RuleFor(r => r.MiddleName).OptionalText(100, "Отчество");
        RuleFor(r => r.Relationship).RequiredText(20, "Степень родства");
        RuleFor(r => r.Address).OptionalText(300, "Адрес");
        RuleFor(r => r.Phone).OptionalText(30, "Телефон");
        RuleFor(r => r.Email).OptionalText(50, "Электронная почта");
        RuleFor(r => r.Email).EmailAddress().When(r => !string.IsNullOrWhiteSpace(r.Email))
            .WithName("Электронная почта");
    }
}
