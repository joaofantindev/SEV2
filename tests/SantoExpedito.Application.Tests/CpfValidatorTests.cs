using SantoExpedito.Application.Common;

namespace SantoExpedito.Application.Tests;

public sealed class CpfValidatorTests
{
    [Theory]
    [InlineData("529.982.247-25")]
    [InlineData("52998224725")]
    [InlineData("111.444.777-35")]
    public void ValidCpfIsAccepted(string value) => Assert.True(CpfValidator.IsValid(value));

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("123")]
    [InlineData("123.456.789-01")]
    [InlineData("11111111111")]
    public void InvalidCpfIsRejected(string? value) => Assert.False(CpfValidator.IsValid(value));
}
