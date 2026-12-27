using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using UniversityManagement.Api.Errors;
using UniversityManagement.Api.Exceptions;
using UniversityManagement.Api.Middleware;

namespace UniversityManagement.Api.Tests.Errors;

public class GlobalExceptionHandlerTests
{
    private static readonly ErrorMessages Errors = new();

    [Fact]
    public void Every_key_has_a_message()
    {
        var keys = typeof(ErrorKeys).GetFields().Select(f => (string)f.GetRawConstantValue()!);

        Assert.All(keys, key => Assert.NotEqual(key, Errors[key]));
    }

    [Fact]
    public async Task Expected_error_keeps_its_status_and_message()
    {
        var (context, problem) = await HandleAsync(AppException.Conflict(ErrorKeys.RecordInUse));

        Assert.Equal(StatusCodes.Status409Conflict, context.Response.StatusCode);
        Assert.Equal("Конфликт данных", problem.ProblemDetails.Title);
        Assert.Equal(Errors[ErrorKeys.RecordInUse], problem.ProblemDetails.Detail);
        Assert.Equal(ErrorKeys.RecordInUse, problem.ProblemDetails.Extensions["code"]);
    }

    [Fact]
    public async Task Unexpected_error_does_not_leak_its_message()
    {
        var (context, problem) = await HandleAsync(new InvalidOperationException("Password=123"));

        Assert.Equal(StatusCodes.Status500InternalServerError, context.Response.StatusCode);
        Assert.Equal(problem.ProblemDetails.Title, problem.ProblemDetails.Detail);
        Assert.DoesNotContain("Password", problem.ProblemDetails.Detail);
    }

    private static async Task<(HttpContext, ProblemDetailsContext)> HandleAsync(Exception exception)
    {
        ProblemDetailsContext? written = null;
        var service = new Mock<IProblemDetailsService>();
        service.Setup(s => s.TryWriteAsync(It.IsAny<ProblemDetailsContext>()))
            .Callback<ProblemDetailsContext>(c => written = c)
            .ReturnsAsync(true);
        var handler = new GlobalExceptionHandler(
            service.Object, new ProblemFactory(Errors), NullLogger<GlobalExceptionHandler>.Instance);
        var context = new DefaultHttpContext();

        await handler.TryHandleAsync(context, exception, CancellationToken.None);

        return (context, written!);
    }
}
