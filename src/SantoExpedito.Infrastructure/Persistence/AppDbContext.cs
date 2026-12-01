using Microsoft.EntityFrameworkCore;
using SantoExpedito.Application.Interfaces;
using SantoExpedito.Domain.Entities;

namespace SantoExpedito.Infrastructure.Persistence;

public sealed class AppDbContext : DbContext, IAppDbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Client> Clients => Set<Client>();
    public DbSet<Pet> Pets => Set<Pet>();
    public DbSet<Subscription> Subscriptions => Set<Subscription>();
    public DbSet<Appointment> Appointments => Set<Appointment>();
    public DbSet<Payment> Payments => Set<Payment>();
    public DbSet<AuditEvent> AuditEvents => Set<AuditEvent>();
    public DbSet<AdminUser> AdminUsers => Set<AdminUser>();
    public DbSet<NotificationReadState> NotificationReadStates => Set<NotificationReadState>();

    IQueryable<Client> IAppDbContext.Clients => Clients;
    IQueryable<Pet> IAppDbContext.Pets => Pets;
    IQueryable<Subscription> IAppDbContext.Subscriptions => Subscriptions;
    IQueryable<Appointment> IAppDbContext.Appointments => Appointments;
    IQueryable<Payment> IAppDbContext.Payments => Payments;
    IQueryable<AuditEvent> IAppDbContext.AuditEvents => AuditEvents;
    IQueryable<AdminUser> IAppDbContext.AdminUsers => AdminUsers;
    IQueryable<NotificationReadState> IAppDbContext.NotificationReadStates => NotificationReadStates;

    public async Task AddAsync<T>(T entity, CancellationToken cancellationToken = default) where T : class
        => await Set<T>().AddAsync(entity, cancellationToken);

    void IAppDbContext.Remove<T>(T entity) => Set<T>().Remove(entity);

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Client>().HasIndex(x => x.Cpf);
        modelBuilder.Entity<Client>().Property(x => x.Name).HasMaxLength(120).IsRequired();
        modelBuilder.Entity<Client>().Property(x => x.Cpf).HasMaxLength(14).IsRequired();
        modelBuilder.Entity<Client>().Property(x => x.Phone).HasMaxLength(20).IsRequired();
        modelBuilder.Entity<Client>().Property(x => x.Email).HasMaxLength(120);
        modelBuilder.Entity<Client>().Property(x => x.Cep).HasMaxLength(10);
        modelBuilder.Entity<Client>().Property(x => x.Address).HasMaxLength(250);

        modelBuilder.Entity<Pet>().Property(x => x.Name).HasMaxLength(120).IsRequired();
        modelBuilder.Entity<Pet>().HasOne(x => x.Client).WithMany(x => x.Pets).HasForeignKey(x => x.ClientId).OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Subscription>().Property(x => x.Amount).HasColumnType("decimal(10,2)");
        modelBuilder.Entity<Subscription>().HasOne(x => x.Client).WithMany(x => x.Subscriptions).HasForeignKey(x => x.ClientId).OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Appointment>().HasOne(x => x.Pet).WithMany(x => x.Appointments).HasForeignKey(x => x.PetId).OnDelete(DeleteBehavior.Cascade);
        modelBuilder.Entity<Appointment>().HasOne(x => x.Subscription).WithMany().HasForeignKey(x => x.SubscriptionId).OnDelete(DeleteBehavior.SetNull);

        modelBuilder.Entity<Payment>().Property(x => x.Amount).HasColumnType("decimal(10,2)");
        modelBuilder.Entity<Payment>().HasOne(x => x.Subscription).WithMany(x => x.Payments).HasForeignKey(x => x.SubscriptionId).OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<AuditEvent>().Property(x => x.EntityType).HasMaxLength(80).IsRequired();
        modelBuilder.Entity<AuditEvent>().Property(x => x.EntityId).HasMaxLength(80).IsRequired();
        modelBuilder.Entity<AuditEvent>().Property(x => x.Summary).HasMaxLength(300).IsRequired();

        modelBuilder.Entity<AdminUser>().HasIndex(x => x.Username).IsUnique();
        modelBuilder.Entity<AdminUser>().Property(x => x.Username).HasMaxLength(60).IsRequired();
        modelBuilder.Entity<AdminUser>().Property(x => x.PasswordHash).HasMaxLength(255).IsRequired();

        modelBuilder.Entity<NotificationReadState>().HasIndex(x => x.UserKey).IsUnique();
    }
}
