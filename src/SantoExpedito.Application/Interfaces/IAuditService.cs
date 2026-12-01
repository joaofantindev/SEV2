using SantoExpedito.Domain.Enums;

namespace SantoExpedito.Application.Interfaces;

public interface IAuditService
{
    Task LogAsync(string entityType, string entityId, AuditAction action, string summary, string? actor = null, object? details = null, CancellationToken cancellationToken = default);
}
