using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Notifications.Application;
using Notifications.Application.NotificationInbox;
using Notifications.Application.NotificationPreferences;
using Notifications.Application.Notifications;
using Notifications.Contracts;
using Notifications.Infrastructure.Persistence;
using Notifications.Infrastructure.Persistence.NotificationPreferences;
using Notifications.Infrastructure.Persistence.Notifications;
using Shared.Infrastructure;

namespace Notifications.Infrastructure;

public static class NotificationsModuleExtensions
{
    public static IServiceCollection AddNotificationsModule(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddModuleDbContext<NotificationsDbContext>(configuration, "notifications");
        services.AddHostedService<NotificationsModuleInitializer>();

        services.AddScoped<INotificationRepository, NotificationRepository>();
        services.AddScoped<IUnitOfWork>(provider => provider.GetRequiredService<NotificationsDbContext>());
        services.AddScoped<INotificationReadRepository, NotificationReadRepository>();
        services.AddScoped<INotificationPreferencesRepository, NotificationPreferencesRepository>();
        services.AddScoped<INotificationPreferencesReadRepository, NotificationPreferencesReadRepository>();

        services.AddScoped<NotificationInboxService>();
        services.AddScoped<NotificationInboxQueries>();
        services.AddScoped<NotificationPreferencesService>();
        services.AddScoped<NotificationPreferencesQueries>();

        services.AddScoped<INotificationsApi, NotificationsApi>();

        return services;
    }
}
