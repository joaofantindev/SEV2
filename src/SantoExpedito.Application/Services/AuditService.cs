using Microsoft.EntityFrameworkCore;
using SantoExpedito.Application.Interfaces;
using SantoExpedito.Domain.Enums;

namespace SantoExpedito.Application.Services;

public sealed class AuditService : IAuditService
{
    private readonly IAppDbContext _db;

    public AuditService(IAppDbContext db)
    {
        _db = db;
    }

    public async Task LogAsync(string entityType, string entityId, AuditAction action, string summary, string? actor = null, object? details = null, CancellationToken cancellationToken = default)
    {
        var json = details is null ? null : System.Text.Json.JsonSerializer.Serialize(details);
        await _db.AddAsync(new SantoExpedito.Domain.Entities.AuditEvent
        {
            EntityType = entityType,
            EntityId = entityId,
            Action = action,
            Summary = summary,
            Actor = actor,
            DetailsJson = json
        }, cancellationToken);
        await _db.SaveChangesAsync(cancellationToken);
    }
}
