using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Notifications.Application;
using Notifications.Application.NotificationDemo;
using Notifications.Application.NotificationInbox;
using Notifications.Application.NotificationPreferences;
using Notifications.Application.Notifications;
using Notifications.Contracts;
using Notifications.Infrastructure.Persistence;
using Notifications.Infrastructure.Persistence.NotificationPreferences;
using Notifications.Infrastructure.Persistence.Notifications;
using Notifications.Infrastructure.SignalR;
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
        services.AddScoped<NotificationDemoService>();

        services.AddScoped<INotificationsApi, NotificationsApi>();
        services.AddScoped<IRecipientNotifier, SignalRRecipientNotifier>();

        return services;
    }

    // The hub is internal to the module, so the host maps it through this extension.
    public static IEndpointRouteBuilder MapNotificationsHub(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapHub<NotificationHub>("/hubs/notifications");
        return endpoints;
    }
}
