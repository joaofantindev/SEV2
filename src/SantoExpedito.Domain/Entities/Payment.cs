using SantoExpedito.Domain.Common;
using SantoExpedito.Domain.Enums;

namespace SantoExpedito.Domain.Entities;

public sealed class Payment : Entity
{
    public Guid SubscriptionId { get; set; }
    public Subscription? Subscription { get; set; }

    public decimal Amount { get; set; }
    public DateOnly DueDate { get; set; }
    public DateTime? PaidAtUtc { get; set; }
    public PaymentStatus Status { get; set; } = PaymentStatus.Pendente;
}
