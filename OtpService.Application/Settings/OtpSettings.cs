namespace OtpService.Application.Settings;

public class OtpSettings
{
    public int CodeLength { get; set; } = 6;
    public int ExpirationMinutes { get; set; } = 5;
    public int MaxAttempts { get; set; } = 3;
}
