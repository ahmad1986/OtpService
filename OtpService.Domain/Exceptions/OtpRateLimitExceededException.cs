namespace OtpService.Domain.Exceptions;

/// <summary>
/// Thrown when the OTP generation or verification rate limit has been exceeded.
/// </summary>
public sealed class OtpRateLimitExceededException : DomainException
{
    public TimeSpan RetryAfter { get; }

    public OtpRateLimitExceededException(TimeSpan retryAfter)
        : base("OTP_RATE_LIMIT_EXCEEDED", $"Rate limit exceeded. Retry after {retryAfter.TotalSeconds:F0} seconds.")
    {
        RetryAfter = retryAfter;
    }
}
