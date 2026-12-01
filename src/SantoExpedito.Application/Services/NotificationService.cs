using Microsoft.EntityFrameworkCore;
using SantoExpedito.Application.DTOs;
using SantoExpedito.Application.Interfaces;
using SantoExpedito.Domain.Entities;
using SantoExpedito.Domain.Enums;

namespace SantoExpedito.Application.Services;

public sealed class NotificationService
{
    private readonly IAppDbContext _db;
    private readonly IAuditService _audit;

    public NotificationService(IAppDbContext db, IAuditService audit)
    {
        _db = db;
        _audit = audit;
    }

    public async Task<NotificationSummaryDto> GetSummaryAsync(string userKey, CancellationToken cancellationToken = default)
    {
        var state = await _db.NotificationReadStates.FirstOrDefaultAsync(x => x.UserKey == userKey, cancellationToken);
        var since = state?.LastClearedAtUtc ?? DateTime.MinValue;

        var events = await _db.AuditEvents
            .Where(x => x.CreatedAtUtc > since && x.Action != AuditAction.ClearNotifications)
            .ToListAsync(cancellationToken);

        var affectedClients = events
            .Where(x => x.EntityType == nameof(Client))
            .Select(x => x.EntityId)
            .Distinct()
            .Count();

        return new NotificationSummaryDto(affectedClients, events.Count, state?.LastClearedAtUtc);
    }

    public async Task ClearAsync(string userKey, string? actor, CancellationToken cancellationToken = default)
    {
        var state = await _db.NotificationReadStates.FirstOrDefaultAsync(x => x.UserKey == userKey, cancellationToken);
        if (state is null)
        {
            state = new NotificationReadState { UserKey = userKey, LastClearedAtUtc = DateTime.UtcNow };
            await _db.AddAsync(state, cancellationToken);
        }
        else
        {
            state.LastClearedAtUtc = DateTime.UtcNow;
            state.UpdatedAtUtc = DateTime.UtcNow;
        }

        await _db.SaveChangesAsync(cancellationToken);
        await _audit.LogAsync(nameof(NotificationReadState), userKey, AuditAction.ClearNotifications, "Notificações limpas", actor, cancellationToken: cancellationToken);
    }
}
