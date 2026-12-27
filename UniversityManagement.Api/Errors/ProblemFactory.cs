using System.Text.Json;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;

namespace UniversityManagement.Api.Errors;

/// <summary>Builds every error response, so they all look the same.</summary>
public class ProblemFactory(ErrorMessages errors)
{
    /// <summary>
    /// Adds the title for the status, a <c>code</c> the frontend can rely on and, unless the error has
    /// words of its own, a <c>detail</c> to show to a person.
    /// </summary>
    public void Complete(ProblemDetails problem)
    {
        var statusKey = ErrorKeys.ForStatus(problem.Status);
        problem.Title = errors[statusKey];
        problem.Detail ??= problem.Title;
        problem.Extensions.TryAdd("code", statusKey);
    }

    public ProblemDetails Create(int status, string? key = null)
    {
        var problem = new ProblemDetails { Status = status, Detail = key is null ? null : errors[key] };
        if (key is not null)
        {
            problem.Extensions["code"] = key;
        }

        Complete(problem);
        return problem;
    }

    /// <summary>An error of its own kind that also names the fields at fault.</summary>
    public ValidationProblemDetails Create(int status, string key, IDictionary<string, string[]> fields)
    {
        var problem = new ValidationProblemDetails(fields) { Status = status, Detail = errors[key] };
        problem.Extensions["code"] = key;
        Complete(problem);
        return problem;
    }

    public ValidationProblemDetails Validation(ValidationException exception) => Validation(exception.Errors
        .GroupBy(e => JsonNamingPolicy.CamelCase.ConvertName(e.PropertyName))
        .ToDictionary(g => g.Key, g => g.Select(e => e.ErrorMessage).ToArray()));

    public ValidationProblemDetails Validation(IDictionary<string, string[]> fields)
    {
        var problem = new ValidationProblemDetails(fields)
        {
            Status = StatusCodes.Status400BadRequest,
            Detail = errors[ErrorKeys.ValidationFailed]
        };
        problem.Extensions["code"] = ErrorKeys.ValidationFailed;
        Complete(problem);
        return problem;
    }
}
