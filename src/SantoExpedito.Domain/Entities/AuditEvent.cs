using SantoExpedito.Domain.Common;
using SantoExpedito.Domain.Enums;

namespace SantoExpedito.Domain.Entities;

public sealed class AuditEvent : Entity
{
    public string EntityType { get; set; } = string.Empty;
    public string EntityId { get; set; } = string.Empty;
    public AuditAction Action { get; set; }
    public string Summary { get; set; } = string.Empty;
    public string? Actor { get; set; }
    public string? DetailsJson { get; set; }
}
