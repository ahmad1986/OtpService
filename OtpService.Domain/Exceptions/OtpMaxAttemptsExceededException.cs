namespace OtpService.Domain.Exceptions;

/// <summary>
/// Thrown when the maximum number of verification attempts has been exceeded.
/// </summary>
public sealed class OtpMaxAttemptsExceededException : DomainException
{
    public OtpMaxAttemptsExceededException()
        : base("OTP_MAX_ATTEMPTS_EXCEEDED", "Maximum verification attempts exceeded. Please request a new OTP.")
    {
    }
}
