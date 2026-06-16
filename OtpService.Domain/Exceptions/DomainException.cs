namespace OtpService.Domain.Exceptions;

/// <summary>
/// Base exception for all domain-level errors.
/// Represents a violation of business rules or domain invariants.
/// </summary>
public abstract class DomainException : Exception
{
    public string Code { get; }

    protected DomainException(string code, string message)
        : base(message)
    {
        Code = code;
    }

    protected DomainException(string code, string message, Exception innerException)
        : base(message, innerException)
    {
        Code = code;
    }
}
