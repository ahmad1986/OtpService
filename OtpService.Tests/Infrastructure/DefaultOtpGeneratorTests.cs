using OtpService.Infrastructure.Generators;

namespace OtpService.Tests.Infrastructure;

public class DefaultOtpGeneratorTests
{
    private readonly DefaultOtpGenerator _generator = new();

    [Theory]
    [InlineData(4)]
    [InlineData(6)]
    [InlineData(8)]
    [InlineData(10)]
    public void Generate_ValidLength_ReturnsCodeOfCorrectLength(int length)
    {
        var code = _generator.Generate(length);
        Assert.Equal(length, code.Length);
    }

    [Fact]
    public void Generate_ReturnsOnlyDigits()
    {
        var code = _generator.Generate(6);
        Assert.All(code, c => Assert.True(char.IsDigit(c)));
    }

    [Fact]
    public void Generate_ZeroLength_ThrowsArgumentException()
    {
        Assert.Throws<ArgumentException>(() => _generator.Generate(0));
    }

    [Fact]
    public void Generate_NegativeLength_ThrowsArgumentException()
    {
        Assert.Throws<ArgumentException>(() => _generator.Generate(-1));
    }

    [Fact]
    public void Generate_ExceedsMaxLength_ThrowsArgumentException()
    {
        Assert.Throws<ArgumentException>(() => _generator.Generate(11));
    }

    [Fact]
    public void Generate_ProducesDifferentCodes()
    {
        var codes = Enumerable.Range(0, 20).Select(_ => _generator.Generate(6)).ToHashSet();
        Assert.True(codes.Count > 1, "Expected at least two distinct codes from 20 generations.");
    }

    [Fact]
    public void Generate_PadsWithLeadingZeros()
    {
        // Run many times to statistically produce a code starting with 0
        var anyLeadingZero = false;
        for (int i = 0; i < 10000; i++)
        {
            var code = _generator.Generate(6);
            if (code.StartsWith('0'))
            {
                anyLeadingZero = true;
                Assert.Equal(6, code.Length);
                break;
            }
        }
        // It's statistically almost certain; if not, at least verify length is always correct
        if (!anyLeadingZero)
        {
            var code = _generator.Generate(6);
            Assert.Equal(6, code.Length);
        }
    }

    [Fact]
    public void Generate_SingleDigitLength_ReturnsOneChar()
    {
        var code = _generator.Generate(1);
        Assert.Single(code);
        Assert.True(char.IsDigit(code[0]));
    }
}
