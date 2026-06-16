namespace OtpService.Application.Interfaces;

public interface IOtpGenerator
{
    string Generate(int length);
}
