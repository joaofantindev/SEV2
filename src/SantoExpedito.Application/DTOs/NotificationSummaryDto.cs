namespace SantoExpedito.Application.DTOs;

public sealed record NotificationSummaryDto(int AffectedClients, int ChangedData, DateTime? LastClearedAtUtc);
