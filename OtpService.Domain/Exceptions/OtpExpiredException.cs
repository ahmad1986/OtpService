namespace OtpService.Domain.Exceptions;

/// <summary>
/// Thrown when an OTP code has expired and is no longer valid for verification.
/// </summary>
public sealed class OtpExpiredException : DomainException
{
    public OtpExpiredException()
        : base("OTP_EXPIRED", "The OTP code has expired.")
    {
    }

    public OtpExpiredException(string message)
        : base("OTP_EXPIRED", message)
    {
    }
}
