using Games.Domain.HuntRaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Games.Infrastructure.Persistence.HuntRaces;

internal static class HuntRaceConfiguration
{
    public static void ConfigureHuntRaces(this ModelBuilder modelBuilder)
    {
        ConfigureHuntRace(modelBuilder.Entity<HuntRace>());
    }

    private static void ConfigureHuntRace(EntityTypeBuilder<HuntRace> builder)
    {
        builder.Property(race => race.Status).HasConversion<string>().HasMaxLength(20);

        builder.OwnsOne(race => race.Schedule, schedule => schedule.Ignore(value => value.EndsAt));
    }
}
