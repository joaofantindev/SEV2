using SantoExpedito.Domain.Enums;

namespace SantoExpedito.Web.ViewModels;

public sealed class DashboardViewModel
{
    public int TotalClients { get; set; }
    public int TotalPets { get; set; }
    public int WeeklyPlans { get; set; }
    public int BiweeklyPlans { get; set; }
    public int MonthlyPlans { get; set; }
    public int PaidPayments { get; set; }
    public int PendingPayments { get; set; }
    public int OverduePayments { get; set; }
    public int DueTodayPayments { get; set; }
    public int AppointmentsToday { get; set; }
}
