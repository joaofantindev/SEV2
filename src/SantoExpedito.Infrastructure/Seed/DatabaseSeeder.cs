using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using SantoExpedito.Domain.Entities;
using SantoExpedito.Domain.Enums;
using SantoExpedito.Infrastructure.Persistence;
using SantoExpedito.Infrastructure.Security;

namespace SantoExpedito.Infrastructure.Seed;

public static class DatabaseSeeder
{
    public static async Task SeedAsync(AppDbContext db, IConfiguration configuration, CancellationToken cancellationToken = default)
    {
        await db.Database.MigrateAsync(cancellationToken);

        var username = configuration["SeedAdmin:Username"];
        var password = configuration["SeedAdmin:Password"];
        if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
        {
            return;
        }

        if (!await db.AdminUsers.AnyAsync(cancellationToken))
        {
            db.AdminUsers.Add(new AdminUser
            {
                Username = username.Trim(),
                PasswordHash = PasswordHasher.Hash(password),
                Role = UserRole.SuperAdmin,
                IsActive = true
            });
            await db.SaveChangesAsync(cancellationToken);
        }
    }
}
