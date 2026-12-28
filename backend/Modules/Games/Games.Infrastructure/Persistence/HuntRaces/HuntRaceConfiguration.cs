using Games.Domain.HuntRaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Games.Infrastructure.Persistence.HuntRaces;

internal static class HuntRaceConfiguration
{
    public static void ConfigureHuntRaces(this ModelBuilder modelBuilder)
    {
        ConfigureHuntRace(modelBuilder.Entity<HuntRace>());
        ConfigureRaceTeam(modelBuilder.Entity<RaceTeam>());
    }

    private static void ConfigureHuntRace(EntityTypeBuilder<HuntRace> builder)
    {
        builder.Property(race => race.Status).HasConversion<string>().HasMaxLength(20);

        builder.OwnsOne(race => race.Schedule, schedule => schedule.Ignore(value => value.EndsAt));

        builder.HasMany(race => race.Teams)
            .WithOne()
            .IsRequired()
            .OnDelete(DeleteBehavior.Cascade);

        builder.Navigation(race => race.Teams).AutoInclude();
    }

    // A player joins a team by its code alone, so the code is unique across all races.
    private static void ConfigureRaceTeam(EntityTypeBuilder<RaceTeam> builder)
    {
        builder.ToTable("RaceTeams");
        builder.Property(team => team.Id).ValueGeneratedNever();

        builder.HasIndex(team => team.Code).IsUnique();

        builder.OwnsMany(team => team.Members, members => members.ToJson());
    }
}
