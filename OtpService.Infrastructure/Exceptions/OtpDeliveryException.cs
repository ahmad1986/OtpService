namespace OtpService.Infrastructure.Exceptions;

/// <summary>
/// Thrown when the OTP delivery mechanism (SMS, email, etc.) fails.
/// Wraps the underlying transport error with context for upstream handling.
/// </summary>
public sealed class OtpDeliveryException : InfrastructureException
{
    public string DeliveryChannel { get; }

    public OtpDeliveryException(string deliveryChannel, string message)
        : base(message)
    {
        DeliveryChannel = deliveryChannel;
    }

    public OtpDeliveryException(string deliveryChannel, string message, Exception innerException)
        : base(message, innerException)
    {
        DeliveryChannel = deliveryChannel;
    }
}
