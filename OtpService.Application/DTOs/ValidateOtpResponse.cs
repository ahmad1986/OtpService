namespace OtpService.Application.DTOs;

public class ValidateOtpResponse
{
    public bool IsValid { get; set; }
    public string? Message { get; set; }
}
