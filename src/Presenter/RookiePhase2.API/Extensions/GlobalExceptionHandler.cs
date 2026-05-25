using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using RookiePhase2.API.Exceptions;
using ValidationException = RookiePhase2.API.Exceptions.ValidationException;

namespace RookiePhase2.API.Extensions;

public sealed class GlobalExceptionHandler(
    ILogger<GlobalExceptionHandler> logger,
    IHostEnvironment environment)
    : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        logger.LogError(exception,
            "Unhandled exception occurred. TraceId: {TraceId}",
            httpContext.TraceIdentifier);

        var problemDetails = exception switch
        {
            NotFoundException ex => new ProblemDetails
            {
                Status = StatusCodes.Status404NotFound,
                Type = "https://httpstatuses.com/404",
                Title = "Not Found",
                Detail = ex.Message,
            },
            ValidationException ex => new ProblemDetails
            {
                Status = StatusCodes.Status400BadRequest,
                Type = "https://httpstatuses.com/400",
                Title = "Validation Failed",
                Detail = ex.Message,
                Extensions = { ["errors"] = ex.Errors },
            },
            BadRequestException ex => new ProblemDetails
            {
                Status = StatusCodes.Status400BadRequest,
                Type = "https://httpstatuses.com/400",
                Title = "Bad Request",
                Detail = ex.Message,
            },
            UnauthorizedAccessException => new ProblemDetails
            {
                Status = StatusCodes.Status401Unauthorized,
                Type = "https://httpstatuses.com/401",
                Title = "Unauthorized",
                Detail = "Authentication is required.",
            },
            ForbiddenAccessException ex => new ProblemDetails
            {
                Status = StatusCodes.Status403Forbidden,
                Type = "https://httpstatuses.com/403",
                Title = "Forbidden",
                Detail = ex.Message,
            },
            ConflictException ex => new ProblemDetails
            {
                Status = StatusCodes.Status409Conflict,
                Type = "https://httpstatuses.com/409",
                Title = "Conflict",
                Detail = ex.Message,
            },
            _ => new ProblemDetails
            {
                Status = StatusCodes.Status500InternalServerError,
                Type = "https://httpstatuses.com/500",
                Title = "Server Failure",
                Detail = environment.IsDevelopment()
                    ? exception.InnerException?.Message ?? exception.Message
                    : "An unexpected error occurred.",
            },
        };

        problemDetails.Extensions["traceId"] = httpContext.TraceIdentifier;
        httpContext.Response.StatusCode = problemDetails.Status!.Value;

        await httpContext.Response.WriteAsJsonAsync(problemDetails, cancellationToken);

        return true;
    }
}