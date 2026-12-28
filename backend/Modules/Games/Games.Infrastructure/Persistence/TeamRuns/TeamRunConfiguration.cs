using Games.Domain.TeamRuns;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Games.Infrastructure.Persistence.TeamRuns;

internal static class TeamRunConfiguration
{
    public static void ConfigureTeamRuns(this ModelBuilder modelBuilder)
    {
        ConfigureTeamRun(modelBuilder.Entity<TeamRun>());
    }

    // A team takes part in a race once, so it has at most one run.
    private static void ConfigureTeamRun(EntityTypeBuilder<TeamRun> builder)
    {
        builder.HasIndex(run => run.TeamId).IsUnique();
        builder.HasIndex(run => run.RaceId);

        builder.PrimitiveCollection(run => run.MemberIds);
        builder.PrimitiveCollection(run => run.DiscoveredPointIds);

        builder.OwnsMany(run => run.Steps, steps => steps.ToJson());

        builder.OwnsOne(run => run.Badge);

        builder.Ignore(run => run.LastSolvedAt);
    }
}
