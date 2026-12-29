using Games.Domain.TreasureHuntAttempts;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Games.Infrastructure.Persistence.TreasureHuntAttempts;

internal static class TreasureHuntAttemptConfiguration
{
    public static void ConfigureTreasureHuntAttempts(this ModelBuilder modelBuilder)
    {
        ConfigureTreasureHuntAttempt(modelBuilder.Entity<TreasureHuntAttempt>());
    }

    private static void ConfigureTreasureHuntAttempt(EntityTypeBuilder<TreasureHuntAttempt> builder)
    {
        builder.Property(attempt => attempt.Status).HasConversion<string>().HasMaxLength(20);

        builder.PrimitiveCollection(attempt => attempt.DiscoveredPointIds);

        builder.OwnsOne(attempt => attempt.Badge);

        builder.Ignore(attempt => attempt.Duration);
        builder.Ignore(attempt => attempt.ActiveDeadline);
    }
}
