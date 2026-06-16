namespace OtpService.Infrastructure.Exceptions;

/// <summary>
/// Base exception for infrastructure-level failures (database, external services, etc.).
/// Wraps underlying exceptions to prevent implementation details from leaking to upper layers.
/// </summary>
public class InfrastructureException : Exception
{
    public InfrastructureException(string message)
        : base(message)
    {
    }

    public InfrastructureException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}
