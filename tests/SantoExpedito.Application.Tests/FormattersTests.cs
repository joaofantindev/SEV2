using System.Globalization;
using SantoExpedito.Application.Common;

namespace SantoExpedito.Application.Tests;

public sealed class FormattersTests
{
    [Fact]
    public void OnlyDigitsStripsFormatting()
    {
        Assert.Equal("12345678901", Formatters.OnlyDigits("123.456.789-01"));
        Assert.Equal(string.Empty, Formatters.OnlyDigits(null));
    }

    [Fact]
    public void CpfIsFormattedOnlyWhenItHasElevenDigits()
    {
        Assert.Equal("123.456.789-01", Formatters.FormatCpf("12345678901"));
        Assert.Equal("123", Formatters.FormatCpf("123"));
    }

    [Theory]
    [InlineData("11987654321", "(11) 98765-4321")]
    [InlineData("1133334444", "(11) 3333-4444")]
    public void PhoneIsFormattedByLength(string input, string expected)
    {
        Assert.Equal(expected, Formatters.FormatPhone(input));
    }

    [Fact]
    public void CepAndEmailAreNormalized()
    {
        Assert.Equal("12345-678", Formatters.FormatCep("12345678"));
        Assert.Equal("cliente@exemplo.com", Formatters.NormalizeEmail(" Cliente@Exemplo.COM "));
    }

    [Fact]
    public void CurrencyAndDatesUsePtBr()
    {
        var currency = Formatters.FormatCurrency(1234.5m);

        Assert.Contains("R$", currency, StringComparison.Ordinal);
        Assert.Contains("1.234,50", currency, StringComparison.Ordinal);
        Assert.Equal("01/12/2026", Formatters.FormatDate(new DateOnly(2026, 12, 1)));
    }
}
