using System.Collections.Concurrent;
using OtpService.Domain.Entities;
using OtpService.Domain.Interfaces;

namespace OtpService.Infrastructure.Repositories;

public class InMemoryOtpRepository : IOtpRepository
{
    private readonly ConcurrentDictionary<Guid, Otp> _store = new();

    public Task<Otp?> GetByIdAsync(Guid id)
    {
        _store.TryGetValue(id, out var otp);
        return Task.FromResult(otp);
    }

    public Task<Otp?> GetLatestByRecipientAndPurposeAsync(string recipient, OtpPurpose purpose)
    {
        var otp = _store.Values
            .Where(o => o.Recipient == recipient && o.Purpose == purpose)
            .OrderByDescending(o => o.CreatedAtUtc)
            .FirstOrDefault();
        return Task.FromResult(otp);
    }

    public Task AddAsync(Otp otp)
    {
        if (otp is null)
            throw new ArgumentNullException(nameof(otp));
        _store[otp.Id] = otp;
        return Task.CompletedTask;
    }

    public Task UpdateAsync(Otp otp)
    {
        if (otp is null)
            throw new ArgumentNullException(nameof(otp));
        _store[otp.Id] = otp;
        return Task.CompletedTask;
    }
}
