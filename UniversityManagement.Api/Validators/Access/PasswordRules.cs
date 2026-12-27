using FluentValidation;

namespace UniversityManagement.Api.Validators.Access;

/// <summary>What a new password has to look like, wherever it is set.</summary>
public static class PasswordRules
{
    public const int MinLength = 8;
    public const int MaxLength = 100;

    public static IRuleBuilderOptions<T, string> NewPassword<T>(this IRuleBuilder<T, string> rule) => rule
        .NotEmpty()
        .Length(MinLength, MaxLength)
        .Must(password => password is not null && password.Any(char.IsLetter) && password.Any(char.IsDigit))
        .WithMessage("Пароль должен содержать буквы и цифры")
        .WithName("Пароль");
}
