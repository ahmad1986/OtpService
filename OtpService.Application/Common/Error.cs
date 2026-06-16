namespace OtpService.Application.Common;

/// <summary>
/// Represents a structured error with a code and description.
/// </summary>
public sealed record Error(string Code, string Description)
{
    public static readonly Error None = new(string.Empty, string.Empty);

    public static readonly Error OtpExpired = new("OTP_EXPIRED", "The OTP code has expired.");
    public static readonly Error OtpInvalid = new("OTP_INVALID", "The OTP code is invalid.");
    public static readonly Error OtpMaxAttemptsExceeded = new("OTP_MAX_ATTEMPTS_EXCEEDED", "Maximum verification attempts exceeded.");
    public static readonly Error OtpNotFound = new("OTP_NOT_FOUND", "No OTP request found for the given identifier.");
    public static readonly Error OtpDeliveryFailed = new("OTP_DELIVERY_FAILED", "Failed to deliver the OTP code.");
    public static readonly Error ValidationFailed = new("VALIDATION_FAILED", "One or more validation errors occurred.");
    public static readonly Error InternalError = new("INTERNAL_ERROR", "An unexpected error occurred.");
}
