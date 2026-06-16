namespace OtpService.Application.DTOs;

public class GenerateOtpResponse
{
    public Guid OtpId { get; set; }
    public DateTime ExpiresAtUtc { get; set; }
}
