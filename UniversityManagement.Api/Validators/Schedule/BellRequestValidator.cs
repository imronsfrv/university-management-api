using FluentValidation;
using UniversityManagement.Api.DTOs.Schedule;

namespace UniversityManagement.Api.Validators.Schedule;

public class BellRequestValidator : AbstractValidator<BellRequest>
{
    public BellRequestValidator()
    {
        RuleFor(r => r.PairNumber).PairNumber("Номер пары");
        RuleFor(r => r.EndTime).GreaterThan(r => r.StartTime)
            .WithMessage("Время окончания должно быть позже времени начала");
    }
}
