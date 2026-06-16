namespace OtpService.Domain.Exceptions;

/// <summary>
/// Thrown when an OTP code does not match the expected value.
/// </summary>
public sealed class InvalidOtpException : DomainException
{
    public InvalidOtpException()
        : base("OTP_INVALID", "The OTP code is invalid.")
    {
    }

    public InvalidOtpException(string message)
        : base("OTP_INVALID", message)
    {
    }
}
