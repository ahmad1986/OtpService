using System.Security.Cryptography;
using OtpService.Application.Interfaces;

namespace OtpService.Infrastructure.Generators;

public class DefaultOtpGenerator : IOtpGenerator
{
    public string Generate(int length)
    {
        if (length <= 0)
            throw new ArgumentException("Length must be positive.", nameof(length));
        if (length > 10)
            throw new ArgumentException("Length must not exceed 10.", nameof(length));

        var maxValue = (int)Math.Pow(10, length);
        var code = RandomNumberGenerator.GetInt32(0, maxValue);
        return code.ToString().PadLeft(length, '0');
    }
}
