using FluentValidation;

namespace UniversityManagement.Api.Validators.Schedule;

public static class PairNumberRules
{
    /// <summary>The university has no more pairs a day than this.</summary>
    public const byte Last = 5;

    public static IRuleBuilderOptions<T, byte> PairNumber<T>(this IRuleBuilder<T, byte> rule, string label) =>
        rule.InclusiveBetween((byte)1, Last).WithName(label);
}
