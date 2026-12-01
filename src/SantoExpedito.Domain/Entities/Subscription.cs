using SantoExpedito.Domain.Common;
using SantoExpedito.Domain.Enums;

namespace SantoExpedito.Domain.Entities;

public sealed class Subscription : Entity
{
    public Guid ClientId { get; set; }
    public Client? Client { get; set; }

    public PlanType PlanType { get; set; }
    public decimal Amount { get; set; }
    public int BathsPerCycle { get; set; }
    public string BathDays { get; set; } = string.Empty; // comma-separated day numbers
    public DateOnly StartDate { get; set; }
    public DateOnly DueDate { get; set; }
    public bool IsActive { get; set; } = true;

    public ICollection<Payment> Payments { get; set; } = new List<Payment>();
}
