using Moq;
using OtpService.Application.DTOs;
using OtpService.Application.Interfaces;
using OtpService.Application.Services;
using OtpService.Application.Settings;
using OtpService.Domain.Entities;
using OtpService.Domain.Interfaces;

namespace OtpService.Tests.Application;

public class OtpAppServiceTests
{
    private readonly Mock<IOtpRepository> _repoMock;
    private readonly Mock<IOtpGenerator> _generatorMock;
    private readonly OtpSettings _settings;
    private readonly OtpAppService _service;

    public OtpAppServiceTests()
    {
        _repoMock = new Mock<IOtpRepository>();
        _generatorMock = new Mock<IOtpGenerator>();
        _settings = new OtpSettings { CodeLength = 6, ExpirationMinutes = 5, MaxAttempts = 3 };
        _service = new OtpAppService(_repoMock.Object, _generatorMock.Object, _settings);
    }

    [Fact]
    public void Constructor_NullRepository_ThrowsArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(() =>
            new OtpAppService(null!, _generatorMock.Object, _settings));
    }

    [Fact]
    public void Constructor_NullGenerator_ThrowsArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(() =>
            new OtpAppService(_repoMock.Object, null!, _settings));
    }

    [Fact]
    public void Constructor_NullSettings_ThrowsArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(() =>
            new OtpAppService(_repoMock.Object, _generatorMock.Object, null!));
    }

    [Fact]
    public async Task GenerateAsync_ValidRequest_ReturnsOtpIdAndExpiry()
    {
        _generatorMock.Setup(g => g.Generate(6)).Returns("654321");
        _repoMock.Setup(r => r.AddAsync(It.IsAny<Otp>())).Returns(Task.CompletedTask);

        var request = new GenerateOtpRequest { Recipient = "user@test.com", Purpose = OtpPurpose.Login };
        var response = await _service.GenerateAsync(request);

        Assert.NotEqual(Guid.Empty, response.OtpId);
        Assert.True(response.ExpiresAtUtc > DateTime.UtcNow);
        _repoMock.Verify(r => r.AddAsync(It.Is<Otp>(o => o.Code == "654321" && o.Recipient == "user@test.com")), Times.Once);
    }

    [Fact]
    public async Task GenerateAsync_NullRequest_ThrowsArgumentNullException()
    {
        await Assert.ThrowsAsync<ArgumentNullException>(() => _service.GenerateAsync(null!));
    }

    [Fact]
    public async Task GenerateAsync_EmptyRecipient_ThrowsArgumentException()
    {
        var request = new GenerateOtpRequest { Recipient = "", Purpose = OtpPurpose.Login };
        await Assert.ThrowsAsync<ArgumentException>(() => _service.GenerateAsync(request));
    }

    [Fact]
    public async Task ValidateAsync_CorrectCode_ReturnsValid()
    {
        var otp = Otp.Create("123456", "user@test.com", OtpPurpose.Login, TimeSpan.FromMinutes(5));
        _repoMock.Setup(r => r.GetLatestByRecipientAndPurposeAsync("user@test.com", OtpPurpose.Login))
            .ReturnsAsync(otp);
        _repoMock.Setup(r => r.UpdateAsync(It.IsAny<Otp>())).Returns(Task.CompletedTask);

        var request = new ValidateOtpRequest { Recipient = "user@test.com", Code = "123456", Purpose = OtpPurpose.Login };
        var response = await _service.ValidateAsync(request);

        Assert.True(response.IsValid);
        Assert.Equal("OTP validated successfully.", response.Message);
        _repoMock.Verify(r => r.UpdateAsync(otp), Times.Once);
    }

    [Fact]
    public async Task ValidateAsync_WrongCode_ReturnsInvalid()
    {
        var otp = Otp.Create("123456", "user@test.com", OtpPurpose.Login, TimeSpan.FromMinutes(5));
        _repoMock.Setup(r => r.GetLatestByRecipientAndPurposeAsync("user@test.com", OtpPurpose.Login))
            .ReturnsAsync(otp);
        _repoMock.Setup(r => r.UpdateAsync(It.IsAny<Otp>())).Returns(Task.CompletedTask);

        var request = new ValidateOtpRequest { Recipient = "user@test.com", Code = "000000", Purpose = OtpPurpose.Login };
        var response = await _service.ValidateAsync(request);

        Assert.False(response.IsValid);
        Assert.Equal("Invalid OTP code.", response.Message);
    }

    [Fact]
    public async Task ValidateAsync_NoOtpFound_ReturnsNotFound()
    {
        _repoMock.Setup(r => r.GetLatestByRecipientAndPurposeAsync("user@test.com", OtpPurpose.Login))
            .ReturnsAsync((Otp?)null);

        var request = new ValidateOtpRequest { Recipient = "user@test.com", Code = "123456", Purpose = OtpPurpose.Login };
        var response = await _service.ValidateAsync(request);

        Assert.False(response.IsValid);
        Assert.Contains("No OTP found", response.Message);
    }

    [Fact]
    public async Task ValidateAsync_ExpiredOtp_ReturnsExpired()
    {
        var otp = Otp.Create("123456", "user@test.com", OtpPurpose.Login, TimeSpan.FromMilliseconds(1));
        Thread.Sleep(10);

        _repoMock.Setup(r => r.GetLatestByRecipientAndPurposeAsync("user@test.com", OtpPurpose.Login))
            .ReturnsAsync(otp);
        _repoMock.Setup(r => r.UpdateAsync(It.IsAny<Otp>())).Returns(Task.CompletedTask);

        var request = new ValidateOtpRequest { Recipient = "user@test.com", Code = "123456", Purpose = OtpPurpose.Login };
        var response = await _service.ValidateAsync(request);

        Assert.False(response.IsValid);
        Assert.Equal("OTP has expired.", response.Message);
    }

    [Fact]
    public async Task ValidateAsync_MaxAttemptsExceeded_ReturnsMaxAttempts()
    {
        var otp = Otp.Create("123456", "user@test.com", OtpPurpose.Login, TimeSpan.FromMinutes(5));
        otp.Verify("wrong1", 3);
        otp.Verify("wrong2", 3);
        otp.Verify("wrong3", 3);

        _repoMock.Setup(r => r.GetLatestByRecipientAndPurposeAsync("user@test.com", OtpPurpose.Login))
            .ReturnsAsync(otp);
        _repoMock.Setup(r => r.UpdateAsync(It.IsAny<Otp>())).Returns(Task.CompletedTask);

        var request = new ValidateOtpRequest { Recipient = "user@test.com", Code = "123456", Purpose = OtpPurpose.Login };
        var response = await _service.ValidateAsync(request);

        Assert.False(response.IsValid);
        Assert.Equal("Maximum attempts exceeded.", response.Message);
    }

    [Fact]
    public async Task ValidateAsync_NullRequest_ThrowsArgumentNullException()
    {
        await Assert.ThrowsAsync<ArgumentNullException>(() => _service.ValidateAsync(null!));
    }

    [Fact]
    public async Task ValidateAsync_EmptyRecipient_ThrowsArgumentException()
    {
        var request = new ValidateOtpRequest { Recipient = "", Code = "123456", Purpose = OtpPurpose.Login };
        await Assert.ThrowsAsync<ArgumentException>(() => _service.ValidateAsync(request));
    }

    [Fact]
    public async Task ValidateAsync_EmptyCode_ThrowsArgumentException()
    {
        var request = new ValidateOtpRequest { Recipient = "user@test.com", Code = "", Purpose = OtpPurpose.Login };
        await Assert.ThrowsAsync<ArgumentException>(() => _service.ValidateAsync(request));
    }

    [Fact]
    public async Task ValidateAsync_AlreadyUsedOtp_ReturnsAlreadyUsed()
    {
        var otp = Otp.Create("123456", "user@test.com", OtpPurpose.Login, TimeSpan.FromMinutes(5));
        otp.MarkAsUsed();

        _repoMock.Setup(r => r.GetLatestByRecipientAndPurposeAsync("user@test.com", OtpPurpose.Login))
            .ReturnsAsync(otp);
        _repoMock.Setup(r => r.UpdateAsync(It.IsAny<Otp>())).Returns(Task.CompletedTask);

        var request = new ValidateOtpRequest { Recipient = "user@test.com", Code = "123456", Purpose = OtpPurpose.Login };
        var response = await _service.ValidateAsync(request);

        Assert.False(response.IsValid);
        Assert.Equal("OTP has already been used.", response.Message);
    }

    [Fact]
    public async Task GenerateAsync_UsesConfiguredCodeLength()
    {
        _settings.CodeLength = 8;
        _generatorMock.Setup(g => g.Generate(8)).Returns("12345678");
        _repoMock.Setup(r => r.AddAsync(It.IsAny<Otp>())).Returns(Task.CompletedTask);

        var request = new GenerateOtpRequest { Recipient = "user@test.com", Purpose = OtpPurpose.Registration };
        await _service.GenerateAsync(request);

        _generatorMock.Verify(g => g.Generate(8), Times.Once);
    }
}
