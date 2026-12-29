using Games.Domain.PlayerProgresses;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Games.Infrastructure.Persistence.PlayerProgresses;

internal static class PlayerProgressConfiguration
{
    public static void ConfigurePlayerProgresses(this ModelBuilder modelBuilder)
    {
        ConfigurePlayerProgress(modelBuilder.Entity<PlayerProgress>());
        ConfigureGoal(modelBuilder.Entity<Goal>());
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

        builder.HasMany(progress => progress.Goals)
            .WithOne()
            .IsRequired()
            .OnDelete(DeleteBehavior.Cascade);

        builder.Navigation(progress => progress.Goals).AutoInclude();
    }

    private static void ConfigureGoal(EntityTypeBuilder<Goal> builder)
    {
        builder.ToTable("Goals");
        builder.Property(goal => goal.Id).ValueGeneratedNever();

        builder.Property(goal => goal.Type).HasConversion<string>().HasMaxLength(30);
        builder.Property(goal => goal.Status).HasConversion<string>().HasMaxLength(20);

        builder.Ignore(goal => goal.ActiveDeadline);
    }
}
