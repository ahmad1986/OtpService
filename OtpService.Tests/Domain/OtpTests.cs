using OtpService.Domain.Entities;

namespace OtpService.Tests.Domain;

public class OtpTests
{
    [Fact]
    public void Create_ValidParameters_ReturnsOtpWithCorrectProperties()
    {
        var otp = Otp.Create("123456", "user@test.com", OtpPurpose.Login, TimeSpan.FromMinutes(5));

        Assert.NotEqual(Guid.Empty, otp.Id);
        Assert.Equal("123456", otp.Code);
        Assert.Equal("user@test.com", otp.Recipient);
        Assert.Equal(OtpPurpose.Login, otp.Purpose);
        Assert.False(otp.IsUsed);
        Assert.Equal(0, otp.Attempts);
        Assert.True(otp.ExpiresAtUtc > otp.CreatedAtUtc);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Create_EmptyCode_ThrowsArgumentException(string? code)
    {
        Assert.Throws<ArgumentException>(() =>
            Otp.Create(code!, "user@test.com", OtpPurpose.Login, TimeSpan.FromMinutes(5)));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Create_EmptyRecipient_ThrowsArgumentException(string? recipient)
    {
        Assert.Throws<ArgumentException>(() =>
            Otp.Create("123456", recipient!, OtpPurpose.Login, TimeSpan.FromMinutes(5)));
    }

    [Fact]
    public void Create_ZeroLifetime_ThrowsArgumentException()
    {
        Assert.Throws<ArgumentException>(() =>
            Otp.Create("123456", "user@test.com", OtpPurpose.Login, TimeSpan.Zero));
    }

    [Fact]
    public void Create_NegativeLifetime_ThrowsArgumentException()
    {
        Assert.Throws<ArgumentException>(() =>
            Otp.Create("123456", "user@test.com", OtpPurpose.Login, TimeSpan.FromMinutes(-1)));
    }

    [Fact]
    public void IsExpired_NotExpired_ReturnsFalse()
    {
        var otp = Otp.Create("123456", "user@test.com", OtpPurpose.Login, TimeSpan.FromMinutes(5));
        Assert.False(otp.IsExpired());
    }

    [Fact]
    public void IsExpired_Expired_ReturnsTrue()
    {
        var otp = Otp.Create("123456", "user@test.com", OtpPurpose.Login, TimeSpan.FromMilliseconds(1));
        Thread.Sleep(10);
        Assert.True(otp.IsExpired());
    }

    [Fact]
    public void MarkAsUsed_NotYetUsed_SetsIsUsedTrue()
    {
        var otp = Otp.Create("123456", "user@test.com", OtpPurpose.Login, TimeSpan.FromMinutes(5));
        otp.MarkAsUsed();
        Assert.True(otp.IsUsed);
    }

    [Fact]
    public void MarkAsUsed_AlreadyUsed_ThrowsInvalidOperationException()
    {
        var otp = Otp.Create("123456", "user@test.com", OtpPurpose.Login, TimeSpan.FromMinutes(5));
        otp.MarkAsUsed();
        Assert.Throws<InvalidOperationException>(() => otp.MarkAsUsed());
    }

    [Fact]
    public void IncrementAttempts_IncrementsCounter()
    {
        var otp = Otp.Create("123456", "user@test.com", OtpPurpose.Login, TimeSpan.FromMinutes(5));
        Assert.Equal(0, otp.Attempts);
        otp.IncrementAttempts();
        Assert.Equal(1, otp.Attempts);
        otp.IncrementAttempts();
        Assert.Equal(2, otp.Attempts);
    }

    [Fact]
    public void Verify_CorrectCode_ReturnsTrue()
    {
        var otp = Otp.Create("123456", "user@test.com", OtpPurpose.Login, TimeSpan.FromMinutes(5));
        Assert.True(otp.Verify("123456", 3));
        Assert.True(otp.IsUsed);
        Assert.Equal(1, otp.Attempts);
    }

    [Fact]
    public void Verify_WrongCode_ReturnsFalse()
    {
        var otp = Otp.Create("123456", "user@test.com", OtpPurpose.Login, TimeSpan.FromMinutes(5));
        Assert.False(otp.Verify("000000", 3));
        Assert.False(otp.IsUsed);
        Assert.Equal(1, otp.Attempts);
    }

    [Fact]
    public void Verify_AlreadyUsed_ReturnsFalse()
    {
        var otp = Otp.Create("123456", "user@test.com", OtpPurpose.Login, TimeSpan.FromMinutes(5));
        otp.MarkAsUsed();
        Assert.False(otp.Verify("123456", 3));
    }

    [Fact]
    public void Verify_Expired_ReturnsFalse()
    {
        var otp = Otp.Create("123456", "user@test.com", OtpPurpose.Login, TimeSpan.FromMilliseconds(1));
        Thread.Sleep(10);
        Assert.False(otp.Verify("123456", 3));
    }

    [Fact]
    public void Verify_MaxAttemptsExceeded_ReturnsFalse()
    {
        var otp = Otp.Create("123456", "user@test.com", OtpPurpose.Login, TimeSpan.FromMinutes(5));
        otp.Verify("wrong1", 2);
        otp.Verify("wrong2", 2);
        Assert.False(otp.Verify("123456", 2));
    }

    [Theory]
    [InlineData(OtpPurpose.Login)]
    [InlineData(OtpPurpose.Registration)]
    [InlineData(OtpPurpose.PasswordReset)]
    [InlineData(OtpPurpose.Transaction)]
    public void Create_AllPurposes_SetsPurposeCorrectly(OtpPurpose purpose)
    {
        var otp = Otp.Create("123456", "user@test.com", purpose, TimeSpan.FromMinutes(5));
        Assert.Equal(purpose, otp.Purpose);
    }

    [Fact]
    public void Verify_CorrectCodeOnLastAttempt_ReturnsTrue()
    {
        var otp = Otp.Create("123456", "user@test.com", OtpPurpose.Login, TimeSpan.FromMinutes(5));
        otp.Verify("wrong1", 3);
        otp.Verify("wrong2", 3);
        Assert.True(otp.Verify("123456", 3));
    }
}
