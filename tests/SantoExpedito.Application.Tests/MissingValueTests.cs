using SantoExpedito.Application.Common;
using Xunit;

namespace SantoExpedito.Application.Tests;

public sealed class MissingValueTests
{
    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("faltante")]
    [InlineData("FALTANDO")]
    [InlineData("vazio")]
    [InlineData("N/A")]
    [InlineData("nao informado")]
    [InlineData("-")]
    public void IsMissing_ShouldDetectMarkers(string? value)
    {
        Assert.True(MissingValue.IsMissing(value));
        Assert.Null(MissingValue.NormalizeOptional(value));
    }

    [Theory]
    [InlineData("faltante")]
    [InlineData("N/A")]
    public void IsExplicitMissing_ShouldDetectMarkers(string value)
    {
        Assert.True(MissingValue.IsExplicitMissing(value));
    }

    [Fact]
    public void IsExplicitMissing_ShouldIgnoreBlank()
    {
        Assert.False(MissingValue.IsExplicitMissing(""));
        Assert.False(MissingValue.IsExplicitMissing(null));
    }

    [Fact]
    public void NormalizeOptional_ShouldTrimRealValue()
    {
        Assert.False(MissingValue.IsMissing("  valor  "));
        Assert.Equal("valor", MissingValue.NormalizeOptional("  valor  "));
        Assert.Equal("Não informado", MissingValue.Display(null));
        Assert.Equal("ok", MissingValue.Display("ok"));
    }
}
