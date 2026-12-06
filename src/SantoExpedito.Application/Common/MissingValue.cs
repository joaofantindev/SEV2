namespace SantoExpedito.Application.Common;

public static class MissingValue
{
    private static readonly HashSet<string> Markers = new(StringComparer.OrdinalIgnoreCase)
    {
        "-", "--", "n/a", "na", "n/d", "nd", "null", "vazio", "sem", "nenhum", "nenhuma",
        "faltante", "faltando", "nao informado", "não informado", "ausente"
    };

    public static bool IsMissing(string? value)
    {
        if (string.IsNullOrWhiteSpace(value)) return true;
        return Markers.Contains(value.Trim());
    }

    public static bool IsExplicitMissing(string? value)
    {
        if (string.IsNullOrWhiteSpace(value)) return false;
        return Markers.Contains(value.Trim());
    }

    public static string? NormalizeOptional(string? value)
    {
        if (IsMissing(value)) return null;
        return value!.Trim();
    }

    public static string Display(string? value, string fallback = "Não informado")
        => string.IsNullOrWhiteSpace(value) ? fallback : value.Trim();
}
