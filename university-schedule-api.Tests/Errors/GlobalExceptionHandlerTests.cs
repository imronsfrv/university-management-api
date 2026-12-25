using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using university_schedule_api.Exceptions;
using university_schedule_api.Middleware;

namespace university_schedule_api.Tests.Errors;

public class GlobalExceptionHandlerTests
{
    [Fact]
    public async Task Expected_error_keeps_its_status_and_message()
    {
        var (context, problem) = await HandleAsync(AppException.NotFound("Студент не найден."));

        Assert.Equal(StatusCodes.Status404NotFound, context.Response.StatusCode);
        Assert.Equal("Студент не найден.", problem.ProblemDetails.Detail);
    }

    [Fact]
    public async Task Unexpected_error_does_not_leak_its_message()
    {
        var (context, problem) = await HandleAsync(new InvalidOperationException("Password=123"));

        Assert.Equal(StatusCodes.Status500InternalServerError, context.Response.StatusCode);
        Assert.Null(problem.ProblemDetails.Detail);
    }

    private static async Task<(HttpContext, ProblemDetailsContext)> HandleAsync(Exception exception)
    {
        ProblemDetailsContext? written = null;
        var service = new Mock<IProblemDetailsService>();
        service.Setup(s => s.TryWriteAsync(It.IsAny<ProblemDetailsContext>()))
            .Callback<ProblemDetailsContext>(c => written = c)
            .ReturnsAsync(true);
        var handler = new GlobalExceptionHandler(service.Object, NullLogger<GlobalExceptionHandler>.Instance);
        var context = new DefaultHttpContext();

        await handler.TryHandleAsync(context, exception, CancellationToken.None);

        return (context, written!);
    }
}
