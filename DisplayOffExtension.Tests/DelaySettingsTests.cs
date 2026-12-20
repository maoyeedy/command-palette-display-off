using Xunit;

namespace DisplayOffExtension.Tests;

public sealed class DelaySettingsTests
{
    [Theory]
    [InlineData(null, 500)]
    [InlineData("", 500)]
    [InlineData("   ", 500)]
    [InlineData("abc", 500)]
    [InlineData("3.5", 500)]
    [InlineData("0", 0)]
    [InlineData("1", 1)]
    [InlineData("500", 500)]
    [InlineData(" 250 ", 250)]
    [InlineData("+700", 700)]
    [InlineData("5000", 5000)]
    [InlineData("5001", 5000)]
    [InlineData("99999", 5000)]
    [InlineData("-1", 0)]
    [InlineData("-5000", 0)]
    public void Parse_clamps_to_0_5000_and_falls_back_to_the_default(string? raw, int expected)
    {
        Assert.Equal(expected, DelaySettings.ParseDelayMs(raw));
    }
}
