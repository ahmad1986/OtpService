using OtpService.Application.DTOs;
using OtpService.Application.Interfaces;
using OtpService.Application.Settings;
using OtpService.Domain.Entities;
using OtpService.Domain.Interfaces;

namespace OtpService.Application.Services;

public class OtpAppService
{
    private readonly IOtpRepository _repository;
    private readonly IOtpGenerator _generator;
    private readonly OtpSettings _settings;

    public OtpAppService(IOtpRepository repository, IOtpGenerator generator, OtpSettings settings)
    {
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
        _generator = generator ?? throw new ArgumentNullException(nameof(generator));
        _settings = settings ?? throw new ArgumentNullException(nameof(settings));
    }

    public async Task<GenerateOtpResponse> GenerateAsync(GenerateOtpRequest request)
    {
        if (request is null)
            throw new ArgumentNullException(nameof(request));
        if (string.IsNullOrWhiteSpace(request.Recipient))
            throw new ArgumentException("Recipient is required.", nameof(request));

        var code = _generator.Generate(_settings.CodeLength);
        var lifetime = TimeSpan.FromMinutes(_settings.ExpirationMinutes);
        var otp = Otp.Create(code, request.Recipient, request.Purpose, lifetime);

        await _repository.AddAsync(otp);

        return new GenerateOtpResponse
        {
            OtpId = otp.Id,
            ExpiresAtUtc = otp.ExpiresAtUtc
        };
    }

    public async Task<ValidateOtpResponse> ValidateAsync(ValidateOtpRequest request)
    {
        if (request is null)
            throw new ArgumentNullException(nameof(request));
        if (string.IsNullOrWhiteSpace(request.Recipient))
            throw new ArgumentException("Recipient is required.", nameof(request));
        if (string.IsNullOrWhiteSpace(request.Code))
            throw new ArgumentException("Code is required.", nameof(request));

        var otp = await _repository.GetLatestByRecipientAndPurposeAsync(request.Recipient, request.Purpose);

        if (otp is null)
            return new ValidateOtpResponse { IsValid = false, Message = "No OTP found for the given recipient and purpose." };

        var isValid = otp.Verify(request.Code, _settings.MaxAttempts);
        await _repository.UpdateAsync(otp);

        if (!isValid)
        {
            if (otp.IsExpired())
                return new ValidateOtpResponse { IsValid = false, Message = "OTP has expired." };
            if (otp.IsUsed)
                return new ValidateOtpResponse { IsValid = false, Message = "OTP has already been used." };
            if (otp.Attempts >= _settings.MaxAttempts)
                return new ValidateOtpResponse { IsValid = false, Message = "Maximum attempts exceeded." };
            return new ValidateOtpResponse { IsValid = false, Message = "Invalid OTP code." };
        }

        return new ValidateOtpResponse { IsValid = true, Message = "OTP validated successfully." };
    }
}
