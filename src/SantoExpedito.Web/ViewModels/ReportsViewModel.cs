namespace SantoExpedito.Web.ViewModels;

public sealed class ReportsViewModel
{
    public decimal TotalRevenue { get; set; }
    public int PendingCount { get; set; }
    public int OverdueCount { get; set; }
}
