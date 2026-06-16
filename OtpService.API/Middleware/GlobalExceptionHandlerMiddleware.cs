using System.Net;
using Microsoft.AspNetCore.Mvc;
using OtpService.Domain.Exceptions;
using OtpService.Infrastructure.Exceptions;

namespace OtpService.API.Middleware;

/// <summary>
/// Catches unhandled exceptions and returns structured ProblemDetails responses.
/// Prevents stack traces and internal details from leaking to clients.
/// </summary>
public sealed class GlobalExceptionHandlerMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<GlobalExceptionHandlerMiddleware> _logger;

    public GlobalExceptionHandlerMiddleware(RequestDelegate next, ILogger<GlobalExceptionHandlerMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            await HandleExceptionAsync(context, ex);
        }
    }

    private async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        var problemDetails = exception switch
        {
            DomainException domainEx => HandleDomainException(domainEx),
            InfrastructureException infraEx => HandleInfrastructureException(infraEx),
            OperationCanceledException => HandleCancellation(),
            _ => HandleUnexpectedException(exception)
        };

        problemDetails.Instance = context.Request.Path;

        context.Response.StatusCode = problemDetails.Status ?? (int)HttpStatusCode.InternalServerError;
        context.Response.ContentType = "application/problem+json";

        await context.Response.WriteAsJsonAsync(problemDetails, context.RequestAborted);
    }

    private ProblemDetails HandleDomainException(DomainException exception)
    {
        _logger.LogWarning(exception, "Domain rule violation: {Code} - {Message}", exception.Code, exception.Message);

        var (statusCode, title) = exception switch
        {
            OtpExpiredException => ((int)HttpStatusCode.Gone, "OTP Expired"),
            InvalidOtpException => ((int)HttpStatusCode.UnprocessableEntity, "Invalid OTP"),
            OtpRateLimitExceededException => ((int)HttpStatusCode.TooManyRequests, "Rate Limit Exceeded"),
            OtpMaxAttemptsExceededException => ((int)HttpStatusCode.Forbidden, "Max Attempts Exceeded"),
            _ => ((int)HttpStatusCode.BadRequest, "Domain Error")
        };

        var problemDetails = new ProblemDetails
        {
            Status = statusCode,
            Title = title,
            Detail = exception.Message,
            Type = $"https://docs.otpservice.com/errors/{exception.Code.ToLowerInvariant()}"
        };
        problemDetails.Extensions["errorCode"] = exception.Code;

        if (exception is OtpRateLimitExceededException rateLimitEx)
        {
            problemDetails.Extensions["retryAfterSeconds"] = (int)rateLimitEx.RetryAfter.TotalSeconds;
        }

        return problemDetails;
    }

    private ProblemDetails HandleInfrastructureException(InfrastructureException exception)
    {
        _logger.LogError(exception, "Infrastructure failure: {Message}", exception.Message);

        return new ProblemDetails
        {
            Status = (int)HttpStatusCode.ServiceUnavailable,
            Title = "Service Unavailable",
            Detail = "A downstream service is temporarily unavailable. Please try again later.",
            Type = "https://docs.otpservice.com/errors/service-unavailable"
        };
    }

    private ProblemDetails HandleCancellation()
    {
        _logger.LogInformation("Request was cancelled by the client.");

        return new ProblemDetails
        {
            Status = 499, // Client Closed Request
            Title = "Request Cancelled",
            Detail = "The request was cancelled.",
            Type = "https://docs.otpservice.com/errors/request-cancelled"
        };
    }

    private ProblemDetails HandleUnexpectedException(Exception exception)
    {
        _logger.LogError(exception, "Unhandled exception: {Message}", exception.Message);

        return new ProblemDetails
        {
            Status = (int)HttpStatusCode.InternalServerError,
            Title = "Internal Server Error",
            Detail = "An unexpected error occurred. Please try again later.",
            Type = "https://docs.otpservice.com/errors/internal-error"
        };
    }
}
