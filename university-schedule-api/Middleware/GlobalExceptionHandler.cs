using FluentValidation;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using university_schedule_api.Exceptions;

namespace university_schedule_api.Middleware;

public class GlobalExceptionHandler(IProblemDetailsService problemDetails, ILogger<GlobalExceptionHandler> logger)
    : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        var problem = Map(exception);
        if (problem.Status >= StatusCodes.Status500InternalServerError)
        {
            logger.LogError(exception, "Unhandled exception");
        }

        httpContext.Response.StatusCode = problem.Status!.Value;
        return await problemDetails.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = httpContext,
            ProblemDetails = problem
        });
    }

    private static ProblemDetails Map(Exception exception) => exception switch
    {
        ValidationException validation => new ValidationProblemDetails(validation.Errors
            .GroupBy(e => e.PropertyName)
            .ToDictionary(g => g.Key, g => g.Select(e => e.ErrorMessage).ToArray()))
        {
            Status = StatusCodes.Status400BadRequest,
            Title = ProblemTitles.For(StatusCodes.Status400BadRequest)
        },
        AppException app => Problem(app.StatusCode, app.Message),
        DbUpdateConcurrencyException => Problem(
            StatusCodes.Status409Conflict, "Запись уже изменена или удалена. Обновите страницу."),
        // 2601 and 2627 are unique constraint violations, 547 is a foreign key or check constraint.
        DbUpdateException { InnerException: SqlException { Number: 2601 or 2627 } } => Problem(
            StatusCodes.Status409Conflict, "Такая запись уже существует."),
        DbUpdateException { InnerException: SqlException { Number: 547 } } => Problem(
            StatusCodes.Status409Conflict, "Операция невозможна: нарушаются связи или ограничения данных."),
        BadHttpRequestException bad => Problem(bad.StatusCode, null),
        _ => Problem(StatusCodes.Status500InternalServerError, null)
    };

    private static ProblemDetails Problem(int status, string? detail) => new()
    {
        Status = status,
        Title = ProblemTitles.For(status),
        Detail = detail
    };
}
