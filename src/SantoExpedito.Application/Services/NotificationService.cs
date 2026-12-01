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
            .Where(x => x.EntityType == nameof(Client) || x.EntityType == nameof(Pet) || x.EntityType == nameof(Subscription))
            .ToListAsync(cancellationToken);

        var affectedClientIds = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var e in events)
        {
            if (e.EntityType == nameof(Client))
            {
                affectedClientIds.Add(e.EntityId);
                continue;
            }

            if (Guid.TryParse(e.EntityId, out var id))
            {
                if (e.EntityType == nameof(Pet))
                {
                    var clientId = await _db.Pets.Where(p => p.Id == id).Select(p => p.ClientId.ToString()).FirstOrDefaultAsync(cancellationToken);
                    if (!string.IsNullOrWhiteSpace(clientId)) affectedClientIds.Add(clientId);
                }
                else if (e.EntityType == nameof(Subscription))
                {
                    var clientId = await _db.Subscriptions.Where(s => s.Id == id).Select(s => s.ClientId.ToString()).FirstOrDefaultAsync(cancellationToken);
                    if (!string.IsNullOrWhiteSpace(clientId)) affectedClientIds.Add(clientId);
                }
            }
        }

        return new NotificationSummaryDto(affectedClientIds.Count, events.Count, state?.LastClearedAtUtc);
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
