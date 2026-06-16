using OtpService.Application.Settings;

namespace OtpService.Tests.Application;

public class OtpSettingsTests
{
    [Fact]
    public void Defaults_AreReasonable()
    {
        var settings = new OtpSettings();
        Assert.Equal(6, settings.CodeLength);
        Assert.Equal(5, settings.ExpirationMinutes);
        Assert.Equal(3, settings.MaxAttempts);
    }

    [Fact]
    public void Properties_CanBeSet()
    {
        var settings = new OtpSettings
        {
            CodeLength = 8,
            ExpirationMinutes = 10,
            MaxAttempts = 5
        };
        Assert.Equal(8, settings.CodeLength);
        Assert.Equal(10, settings.ExpirationMinutes);
        Assert.Equal(5, settings.MaxAttempts);
    }
}
