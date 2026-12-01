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
        await db.Database.EnsureCreatedAsync(cancellationToken);

        if (!await db.AdminUsers.AnyAsync(cancellationToken))
        {
            var username = configuration["SeedAdmin:Username"] ?? "admin";
            var password = configuration["SeedAdmin:Password"] ?? "admin123";
            db.AdminUsers.Add(new AdminUser
            {
                Username = username,
                PasswordHash = PasswordHasher.Hash(password),
                Role = UserRole.SuperAdmin,
                IsActive = true
            });
            await db.SaveChangesAsync(cancellationToken);
        }
    }
}
