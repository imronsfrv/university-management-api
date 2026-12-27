using FluentValidation;

namespace UniversityManagement.Api.Validators.Common;

public static class FieldRules
{
    public static IRuleBuilderOptions<T, string> RequiredText<T>(
        this IRuleBuilder<T, string> rule, int maxLength, string label) =>
        rule.NotEmpty().MaximumLength(maxLength).WithName(label);

    public static IRuleBuilderOptions<T, string?> OptionalText<T>(
        this IRuleBuilder<T, string?> rule, int maxLength, string label) =>
        rule.MaximumLength(maxLength).WithName(label);

    /// <summary>The id of another record the request points to.</summary>
    public static IRuleBuilderOptions<T, int> Reference<T>(this IRuleBuilder<T, int> rule, string label) =>
        rule.GreaterThan(0).WithName(label);
}
