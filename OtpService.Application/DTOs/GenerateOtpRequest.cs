using OtpService.Domain.Entities;

namespace OtpService.Application.DTOs;

public class GenerateOtpRequest
{
    public string Recipient { get; set; } = string.Empty;
    public OtpPurpose Purpose { get; set; }
}
