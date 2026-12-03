using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Shared.Domain.Jobs;

namespace Shared.Jobs.Infrastructure.Persistence.ScheduledJobs;

internal static class ScheduledJobConfiguration
{
    public static void ConfigureScheduledJobs(this ModelBuilder modelBuilder)
    {
        ConfigureScheduledJob(modelBuilder.Entity<ScheduledJob>());
    }

    private static void ConfigureScheduledJob(EntityTypeBuilder<ScheduledJob> builder)
    {
        builder.Property(job => job.Kind).HasMaxLength(100);
        builder.Property(job => job.ExternalJobId).HasMaxLength(100);
        builder.Property(job => job.Status).HasConversion<string>().HasMaxLength(20);

        builder.HasIndex(job => new { job.Kind, job.SubjectId }).IsUnique();
    }
}
