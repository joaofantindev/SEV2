namespace SantoExpedito.Application.Common;

/// <summary>
/// CPF check-digit validation shared by the web layer and importers.
/// </summary>
public static class CpfValidator
{
    public static bool IsValid(string? value)
    {
        var digits = Formatters.OnlyDigits(value);
        if (digits.Length != 11 || digits.All(d => d == digits[0]))
        {
            return false;
        }

        for (var position = 0; position < 2; position++)
        {
            var length = 9 + position;
            var sum = 0;
            for (var index = 0; index < length; index++)
            {
                sum += (digits[index] - '0') * (length + 1 - index);
            }

            var expected = (sum * 10) % 11;
            if (expected == 10) expected = 0;
            if (expected != digits[length] - '0')
            {
                return false;
            }
        }

        return true;
    }

    /// <summary>
    /// Generates a valid, formatted CPF placeholder for internal one-off records.
    /// Deterministic for a given seed to avoid accidental collisions in normal use.
    /// </summary>
    public static string GenerateValidPlaceholder(Guid seed)
    {
        var bytes = seed.ToByteArray();
        var digits = new int[11];
        for (var i = 0; i < 9; i++)
        {
            digits[i] = bytes[i % bytes.Length] % 10;
        }

        if (digits.All(d => d == digits[0]))
        {
            digits[0] = (digits[0] + 1) % 10;
        }

        digits[9] = CheckDigit(digits, 9);
        digits[10] = CheckDigit(digits, 10);
        return Formatters.FormatCpf(string.Concat(digits.Select(d => d.ToString())));
    }

    private static int CheckDigit(int[] digits, int length)
    {
        var sum = 0;
        for (var index = 0; index < length; index++)
        {
            sum += digits[index] * (length + 1 - index);
        }

        var expected = (sum * 10) % 11;
        return expected == 10 ? 0 : expected;
    }
}
