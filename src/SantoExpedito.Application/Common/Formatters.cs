using System.Globalization;
using System.Text.RegularExpressions;

namespace SantoExpedito.Application.Common;

public static class Formatters
{
    public static string OnlyDigits(string? value) => Regex.Replace(value ?? string.Empty, @"\D", "");

    public static string FormatCpf(string? value)
    {
        var digits = OnlyDigits(value);
        if (digits.Length != 11) return value?.Trim() ?? string.Empty;
        return Convert.ToUInt64(digits).ToString(@"000\.000\.000\-00");
    }

    public static string FormatPhone(string? value)
    {
        var digits = OnlyDigits(value);
        if (digits.Length == 11)
            return Regex.Replace(digits, @"(\d{2})(\d{5})(\d{4})", "($1) $2-$3");
        if (digits.Length == 10)
            return Regex.Replace(digits, @"(\d{2})(\d{4})(\d{4})", "($1) $2-$3");
        return value?.Trim() ?? string.Empty;
    }

    public static string FormatCep(string? value)
    {
        var digits = OnlyDigits(value);
        if (digits.Length != 8) return value?.Trim() ?? string.Empty;
        return Regex.Replace(digits, @"(\d{5})(\d{3})", "$1-$2");
    }

    public static string NormalizeEmail(string? value) => (value ?? string.Empty).Trim().ToLowerInvariant();

    public static string FormatCurrency(decimal value) => value.ToString("C", CultureInfo.GetCultureInfo("pt-BR"));

    public static string FormatDate(DateOnly? date) => date?.ToString("dd/MM/yyyy") ?? string.Empty;
    public static string FormatDate(DateTime? date) => date?.ToString("dd/MM/yyyy") ?? string.Empty;
}
