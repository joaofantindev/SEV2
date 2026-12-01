using SantoExpedito.Domain.Entities;
using SantoExpedito.Domain.Enums;

namespace SantoExpedito.Application.Interfaces;

public interface IAppDbContext
{
    IQueryable<Client> Clients { get; }
    IQueryable<Pet> Pets { get; }
    IQueryable<Subscription> Subscriptions { get; }
    IQueryable<Appointment> Appointments { get; }
    IQueryable<Payment> Payments { get; }
    IQueryable<AuditEvent> AuditEvents { get; }
    IQueryable<AdminUser> AdminUsers { get; }
    IQueryable<NotificationReadState> NotificationReadStates { get; }

    Task AddAsync<T>(T entity, CancellationToken cancellationToken = default) where T : class;
    void Remove<T>(T entity) where T : class;
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
