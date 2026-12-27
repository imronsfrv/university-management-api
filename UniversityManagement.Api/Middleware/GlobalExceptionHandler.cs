using FluentValidation;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using UniversityManagement.Api.Errors;
using UniversityManagement.Api.Exceptions;

namespace UniversityManagement.Api.Middleware;

public class GlobalExceptionHandler(
    IProblemDetailsService problemDetails, ProblemFactory problems, ILogger<GlobalExceptionHandler> logger)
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

    private ProblemDetails Map(Exception exception) => exception switch
    {
        ValidationException validation => problems.Validation(validation),
        AppException { Fields: { } fields } app => problems.Create(app.StatusCode, app.Key, fields),
        AppException app => problems.Create(app.StatusCode, app.Key),
        DbUpdateConcurrencyException => problems.Create(StatusCodes.Status409Conflict, ErrorKeys.Concurrency),
        // 2601 and 2627 are unique constraint violations, 547 is a foreign key or check constraint.
        DbUpdateException { InnerException: SqlException { Number: 2601 or 2627 } } =>
            problems.Create(StatusCodes.Status409Conflict, ErrorKeys.AlreadyExists),
        DbUpdateException { InnerException: SqlException { Number: 547 } } =>
            problems.Create(StatusCodes.Status409Conflict, ErrorKeys.RelationViolation),
        BadHttpRequestException bad => problems.Create(bad.StatusCode),
        _ => problems.Create(StatusCodes.Status500InternalServerError)
    };
}
