using OtpService.Domain.Entities;
using OtpService.Infrastructure.Repositories;

namespace OtpService.Tests.Infrastructure;

public class InMemoryOtpRepositoryTests
{
    private readonly InMemoryOtpRepository _repo = new();

    [Fact]
    public async Task AddAsync_AndGetById_ReturnsOtp()
    {
        var otp = Otp.Create("123456", "user@test.com", OtpPurpose.Login, TimeSpan.FromMinutes(5));
        await _repo.AddAsync(otp);

        var result = await _repo.GetByIdAsync(otp.Id);

        Assert.NotNull(result);
        Assert.Equal(otp.Id, result.Id);
        Assert.Equal("123456", result.Code);
    }

    [Fact]
    public async Task GetByIdAsync_NotFound_ReturnsNull()
    {
        var result = await _repo.GetByIdAsync(Guid.NewGuid());
        Assert.Null(result);
    }

    [Fact]
    public async Task GetLatestByRecipientAndPurposeAsync_ReturnsLatest()
    {
        var otp1 = Otp.Create("111111", "user@test.com", OtpPurpose.Login, TimeSpan.FromMinutes(5));
        await _repo.AddAsync(otp1);
        await Task.Delay(10);

        var otp2 = Otp.Create("222222", "user@test.com", OtpPurpose.Login, TimeSpan.FromMinutes(5));
        await _repo.AddAsync(otp2);

        var result = await _repo.GetLatestByRecipientAndPurposeAsync("user@test.com", OtpPurpose.Login);

        Assert.NotNull(result);
        Assert.Equal("222222", result.Code);
    }

    [Fact]
    public async Task GetLatestByRecipientAndPurposeAsync_DifferentPurpose_ReturnsNull()
    {
        var otp = Otp.Create("123456", "user@test.com", OtpPurpose.Login, TimeSpan.FromMinutes(5));
        await _repo.AddAsync(otp);

        var result = await _repo.GetLatestByRecipientAndPurposeAsync("user@test.com", OtpPurpose.PasswordReset);
        Assert.Null(result);
    }

    [Fact]
    public async Task GetLatestByRecipientAndPurposeAsync_DifferentRecipient_ReturnsNull()
    {
        var otp = Otp.Create("123456", "user@test.com", OtpPurpose.Login, TimeSpan.FromMinutes(5));
        await _repo.AddAsync(otp);

        var result = await _repo.GetLatestByRecipientAndPurposeAsync("other@test.com", OtpPurpose.Login);
        Assert.Null(result);
    }

    [Fact]
    public async Task UpdateAsync_PersistsChanges()
    {
        var otp = Otp.Create("123456", "user@test.com", OtpPurpose.Login, TimeSpan.FromMinutes(5));
        await _repo.AddAsync(otp);

        otp.MarkAsUsed();
        await _repo.UpdateAsync(otp);

        var result = await _repo.GetByIdAsync(otp.Id);
        Assert.NotNull(result);
        Assert.True(result.IsUsed);
    }

    [Fact]
    public async Task AddAsync_NullOtp_ThrowsArgumentNullException()
    {
        await Assert.ThrowsAsync<ArgumentNullException>(() => _repo.AddAsync(null!));
    }

    [Fact]
    public async Task UpdateAsync_NullOtp_ThrowsArgumentNullException()
    {
        await Assert.ThrowsAsync<ArgumentNullException>(() => _repo.UpdateAsync(null!));
    }

    [Fact]
    public async Task GetLatestByRecipientAndPurposeAsync_Empty_ReturnsNull()
    {
        var result = await _repo.GetLatestByRecipientAndPurposeAsync("nobody@test.com", OtpPurpose.Login);
        Assert.Null(result);
    }

    [Fact]
    public async Task AddAsync_MultipleOtps_AllRetrievable()
    {
        var otp1 = Otp.Create("111111", "a@test.com", OtpPurpose.Login, TimeSpan.FromMinutes(5));
        var otp2 = Otp.Create("222222", "b@test.com", OtpPurpose.Registration, TimeSpan.FromMinutes(5));
        await _repo.AddAsync(otp1);
        await _repo.AddAsync(otp2);

        Assert.NotNull(await _repo.GetByIdAsync(otp1.Id));
        Assert.NotNull(await _repo.GetByIdAsync(otp2.Id));
    }
}
