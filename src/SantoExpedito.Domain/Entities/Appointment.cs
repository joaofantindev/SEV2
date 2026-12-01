using SantoExpedito.Domain.Common;
using SantoExpedito.Domain.Enums;

namespace SantoExpedito.Domain.Entities;

public sealed class Appointment : Entity
{
    public Guid PetId { get; set; }
    public Pet? Pet { get; set; }

    public Guid? SubscriptionId { get; set; }
    public Subscription? Subscription { get; set; }

    public DateOnly Date { get; set; }
    public TimeOnly Time { get; set; }
    public AppointmentStatus Status { get; set; } = AppointmentStatus.EmEspera;
    public bool IsOneOff { get; set; }
    public string? Notes { get; set; }
}
