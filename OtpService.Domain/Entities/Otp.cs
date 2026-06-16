namespace OtpService.Domain.Entities;

public class Otp
{
    public Guid Id { get; private set; }
    public string Code { get; private set; } = string.Empty;
    public string Recipient { get; private set; } = string.Empty;
    public OtpPurpose Purpose { get; private set; }
    public DateTime CreatedAtUtc { get; private set; }
    public DateTime ExpiresAtUtc { get; private set; }
    public bool IsUsed { get; private set; }
    public int Attempts { get; private set; }

    private Otp() { }

    public static Otp Create(string code, string recipient, OtpPurpose purpose, TimeSpan lifetime)
    {
        if (string.IsNullOrWhiteSpace(code))
            throw new ArgumentException("Code cannot be empty.", nameof(code));
        if (string.IsNullOrWhiteSpace(recipient))
            throw new ArgumentException("Recipient cannot be empty.", nameof(recipient));
        if (lifetime <= TimeSpan.Zero)
            throw new ArgumentException("Lifetime must be positive.", nameof(lifetime));

        var now = DateTime.UtcNow;
        return new Otp
        {
            Id = Guid.NewGuid(),
            Code = code,
            Recipient = recipient,
            Purpose = purpose,
            CreatedAtUtc = now,
            ExpiresAtUtc = now.Add(lifetime),
            IsUsed = false,
            Attempts = 0
        };
    }

    public bool IsExpired() => DateTime.UtcNow > ExpiresAtUtc;

    public void MarkAsUsed()
    {
        if (IsUsed)
            throw new InvalidOperationException("OTP has already been used.");
        IsUsed = true;
    }

    public void IncrementAttempts() => Attempts++;

    public bool Verify(string code, int maxAttempts)
    {
        if (IsUsed)
            return false;
        if (IsExpired())
            return false;
        if (Attempts >= maxAttempts)
            return false;

        IncrementAttempts();

        if (Code != code)
            return false;

        MarkAsUsed();
        return true;
    }
}
