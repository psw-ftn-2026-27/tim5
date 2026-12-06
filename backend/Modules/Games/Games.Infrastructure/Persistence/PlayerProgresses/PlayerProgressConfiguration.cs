using Games.Domain.PlayerProgresses;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Games.Infrastructure.Persistence.PlayerProgresses;

internal static class PlayerProgressConfiguration
{
    public static void ConfigurePlayerProgresses(this ModelBuilder modelBuilder)
    {
        ConfigurePlayerProgress(modelBuilder.Entity<PlayerProgress>());
    }

    private static void ConfigurePlayerProgress(EntityTypeBuilder<PlayerProgress> builder)
    {
        builder.HasIndex(progress => progress.UserId).IsUnique();

        builder.Ignore(progress => progress.TotalXp);
        builder.Ignore(progress => progress.CurrentTitle);
        builder.Ignore(progress => progress.NextTitle);

        builder.OwnsMany(progress => progress.XpGains, xpGains => xpGains.ToJson());

        builder.OwnsMany(progress => progress.AchievedTitles, achievedTitles =>
        {
            achievedTitles.ToJson();
            achievedTitles.OwnsOne(achieved => achieved.Title);
        });
    }
}
