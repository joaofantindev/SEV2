using Microsoft.Extensions.DependencyInjection;
using SantoExpedito.Application.Services;

namespace SantoExpedito.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<NotificationService>();
        return services;
    }
}
