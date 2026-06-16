using OtpService.Domain.Entities;

namespace OtpService.Application.DTOs;

public class ValidateOtpRequest
{
    public string Recipient { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public OtpPurpose Purpose { get; set; }
}
