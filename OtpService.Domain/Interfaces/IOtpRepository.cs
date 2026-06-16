using OtpService.Domain.Entities;

namespace OtpService.Domain.Interfaces;

public interface IOtpRepository
{
    Task<Otp?> GetByIdAsync(Guid id);
    Task<Otp?> GetLatestByRecipientAndPurposeAsync(string recipient, OtpPurpose purpose);
    Task AddAsync(Otp otp);
    Task UpdateAsync(Otp otp);
}
