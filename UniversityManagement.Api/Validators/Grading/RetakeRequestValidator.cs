using FluentValidation;
using UniversityManagement.Api.DTOs.Grading;

namespace UniversityManagement.Api.Validators.Grading;

public class RetakeRequestValidator : AbstractValidator<RetakeRequest>
{
    public RetakeRequestValidator() => RuleFor(r => r.Date).NotEmpty().WithName("Дата");
}
