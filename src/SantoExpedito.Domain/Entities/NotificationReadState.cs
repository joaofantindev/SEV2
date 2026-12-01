using SantoExpedito.Domain.Common;

namespace SantoExpedito.Domain.Entities;

public sealed class NotificationReadState : Entity
{
    public string UserKey { get; set; } = string.Empty;
    public DateTime LastClearedAtUtc { get; set; } = DateTime.UtcNow;
}
