using SantoExpedito.Application.Common;
using SantoExpedito.Domain.Enums;

namespace SantoExpedito.Application.Tests;

public sealed class PlanRulesTests
{
    [Theory]
    [InlineData(PlanType.Semanal, 7, 1)]
    [InlineData(PlanType.Quinzenal, 15, 2)]
    [InlineData(PlanType.Mensal, 30, 4)]
    public void PlanCyclesMatchExpectedRules(PlanType planType, int expectedDays, int expectedBaths)
    {
        Assert.Equal(expectedDays, PlanRules.GetCycleDays(planType));
        Assert.Equal(expectedBaths, PlanRules.GetBathsPerCycle(planType));
    }

    [Fact]
    public void DueDateUsesPlanCycle()
    {
        var start = new DateOnly(2026, 12, 1);

        Assert.Equal(new DateOnly(2026, 12, 8), PlanRules.CalculateDueDate(start, PlanType.Semanal));
        Assert.Equal(new DateOnly(2026, 12, 16), PlanRules.CalculateDueDate(start, PlanType.Quinzenal));
        Assert.Equal(new DateOnly(2026, 12, 31), PlanRules.CalculateDueDate(start, PlanType.Mensal));
    }

    [Fact]
    public void BathDaysAreNormalizedAndFiltered()
    {
        Assert.Equal("5,10,20", PlanRules.NormalizeBathDays([20, 5, 10, 5, 0, 32, -1]));
        Assert.Equal(new[] { 5, 10, 20 }, PlanRules.ParseBathDays("20, 5,10,5,x,0,32"));
        Assert.Empty(PlanRules.ParseBathDays(null));
        Assert.Empty(PlanRules.ParseBathDays("   "));
    }

    [Fact]
    public void SundayIsAdjustedToMonday()
    {
        // 06/12/2026 is a Sunday.
        Assert.Equal(new DateOnly(2026, 12, 7), PlanRules.AdjustSunday(new DateOnly(2026, 12, 6)));
        Assert.Equal(new DateOnly(2026, 12, 8), PlanRules.AdjustSunday(new DateOnly(2026, 12, 8)));
    }

    [Fact]
    public void RecurringDatesSkipPastDatesAdjustSundayAndAreIdempotent()
    {
        var from = new DateOnly(2026, 12, 10);

        var first = PlanRules.GenerateRecurringDates(from, "6,20", months: 2);
        var second = PlanRules.GenerateRecurringDates(from, "20,6", months: 2);

        Assert.Equal(first, second);
        Assert.DoesNotContain(new DateOnly(2026, 12, 7), first); // before `from`
        Assert.Contains(new DateOnly(2026, 12, 21), first); // 20/12 was Sunday -> 21/12
        Assert.Equal(first.Distinct(), first);
    }

    [Fact]
    public void RecurringDatesSkipDaysThatDoNotExistInShortMonths()
    {
        var result = PlanRules.GenerateRecurringDates(new DateOnly(2026, 2, 1), "31", months: 1);

        Assert.Empty(result);
    }
}
