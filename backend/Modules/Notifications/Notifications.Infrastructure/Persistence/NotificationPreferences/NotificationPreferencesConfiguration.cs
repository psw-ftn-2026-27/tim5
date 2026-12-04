using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Notifications.Infrastructure.Persistence.NotificationPreferences;

// The aggregate's name is qualified because, inside this namespace, the simple name
// NotificationPreferences means the folder's namespace.
internal static class NotificationPreferencesConfiguration
{
    public static void ConfigureNotificationPreferences(this ModelBuilder modelBuilder)
    {
        ConfigureNotificationPreferences(modelBuilder.Entity<Domain.NotificationPreferences.NotificationPreferences>());
    }

    private static void ConfigureNotificationPreferences(EntityTypeBuilder<Domain.NotificationPreferences.NotificationPreferences> builder)
    {
        builder.HasIndex(preferences => preferences.UserId).IsUnique();

        builder.PrimitiveCollection(preferences => preferences.DisabledTypes)
            .ElementType(type => type.HasConversion<string>().HasMaxLength(20));
    }
}
