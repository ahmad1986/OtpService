namespace OtpService.Infrastructure.Exceptions;

/// <summary>
/// Thrown when storing or retrieving OTP data from the persistence layer fails.
/// </summary>
public sealed class OtpPersistenceException : InfrastructureException
{
    public OtpPersistenceException(string message)
        : base(message)
    {
    }

    public OtpPersistenceException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}
