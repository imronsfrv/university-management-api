using FluentValidation;
using FluentValidation.Results;

namespace university_schedule_api.Validators.Common;

/// <summary>For rules that need other records, so a service checks them.</summary>
public static class FieldError
{
    public static ValidationException For(string property, string message) =>
        new([new ValidationFailure(property, message)]);
}
