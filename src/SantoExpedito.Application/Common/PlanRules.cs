using SantoExpedito.Domain.Enums;

namespace SantoExpedito.Application.Common;

public static class PlanRules
{
    public static int GetCycleDays(PlanType planType) => planType switch
    {
        PlanType.Semanal => 7,
        PlanType.Quinzenal => 15,
        PlanType.Mensal => 30,
        _ => 30
    };

    public static int GetBathsPerCycle(PlanType planType) => planType switch
    {
        PlanType.Semanal => 1,
        PlanType.Quinzenal => 2,
        PlanType.Mensal => 4,
        _ => 4
    };

    public static DateOnly CalculateDueDate(DateOnly startDate, PlanType planType)
        => startDate.AddDays(GetCycleDays(planType));

    public static string NormalizeBathDays(IEnumerable<int> days)
        => string.Join(",", days.Where(d => d >= 1 && d <= 31).Distinct().OrderBy(d => d));

    public static IReadOnlyList<int> ParseBathDays(string? bathDays)
    {
        if (string.IsNullOrWhiteSpace(bathDays)) return [];
        return bathDays.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Select(x => int.TryParse(x, out var d) ? d : 0)
            .Where(d => d >= 1 && d <= 31)
            .Distinct()
            .OrderBy(d => d)
            .ToList();
    }
}
