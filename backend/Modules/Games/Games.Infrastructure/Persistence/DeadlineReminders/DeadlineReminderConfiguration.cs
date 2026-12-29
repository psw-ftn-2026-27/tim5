using Games.Domain.DeadlineReminders;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Games.Infrastructure.Persistence.DeadlineReminders;

internal static class DeadlineReminderConfiguration
{
    public static void ConfigureDeadlineReminders(this ModelBuilder modelBuilder)
    {
        ConfigureDeadlineReminder(modelBuilder.Entity<DeadlineReminder>());
    }

    private static void ConfigureDeadlineReminder(EntityTypeBuilder<DeadlineReminder> builder)
    {
        builder.Property(reminder => reminder.DeadlineKind).HasConversion<string>().HasMaxLength(20);

        // One reminder per deadline; a send job finds its reminder by the schedule.
        builder.HasIndex(reminder => new { reminder.DeadlineKind, reminder.DeadlineId }).IsUnique();
        builder.HasIndex(reminder => reminder.ScheduleId).IsUnique();

        builder.Ignore(reminder => reminder.SendAt);
    }
}
