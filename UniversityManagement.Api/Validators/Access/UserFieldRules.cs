using FluentValidation;

namespace UniversityManagement.Api.Validators.Access;

public static class UserFieldRules
{
    public static IRuleBuilderOptions<T, string> Login<T>(this IRuleBuilder<T, string> rule) => rule
        .NotEmpty()
        .Length(3, 100)
        .Must(login => login is not null && !login.Any(char.IsWhiteSpace))
        .WithMessage("Логин не должен содержать пробелов")
        .WithName("Логин");

    public static IRuleBuilderOptions<T, string> DisplayName<T>(this IRuleBuilder<T, string> rule) =>
        rule.NotEmpty().MaximumLength(250).WithName("Имя");
}
