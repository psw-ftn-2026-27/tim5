using Exploration.Domain.TourExecutions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Exploration.Infrastructure.Persistence.TourExecutions;

internal static class TourExecutionConfiguration
{
    public static void ConfigureTourExecutions(this ModelBuilder modelBuilder)
    {
        ConfigureTourExecution(modelBuilder.Entity<TourExecution>());
    }

    private static void ConfigureTourExecution(EntityTypeBuilder<TourExecution> builder)
    {
        builder.Property(execution => execution.Status).HasConversion<string>().HasMaxLength(20);

        builder.OwnsOne(execution => execution.StartPosition);
        builder.Navigation(execution => execution.StartPosition).IsRequired();

        builder.OwnsMany(execution => execution.CompletedKeyPoints, completedKeyPoints => completedKeyPoints.ToJson());

        builder.OwnsMany(execution => execution.RecordedPositions, recordedPositions =>
        {
            recordedPositions.ToJson();
            recordedPositions.OwnsOne(recorded => recorded.Location);
        });

        builder.OwnsMany(execution => execution.Pauses, pauses => pauses.ToJson());
    }
}
