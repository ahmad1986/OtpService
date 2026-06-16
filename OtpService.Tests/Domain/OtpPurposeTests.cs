using OtpService.Domain.Entities;

namespace OtpService.Tests.Domain;

public class OtpPurposeTests
{
    [Fact]
    public void OtpPurpose_HasExpectedValues()
    {
        Assert.Equal(0, (int)OtpPurpose.Login);
        Assert.Equal(1, (int)OtpPurpose.Registration);
        Assert.Equal(2, (int)OtpPurpose.PasswordReset);
        Assert.Equal(3, (int)OtpPurpose.Transaction);
    }

    [Fact]
    public void OtpPurpose_HasFourMembers()
    {
        var values = Enum.GetValues<OtpPurpose>();
        Assert.Equal(4, values.Length);
    }
}
