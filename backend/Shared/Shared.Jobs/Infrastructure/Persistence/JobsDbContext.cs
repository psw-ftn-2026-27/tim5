using Microsoft.EntityFrameworkCore;
using Shared.Domain.Jobs;
using Shared.Jobs.Core;
using Shared.Jobs.Infrastructure.Persistence.ScheduledJobs;

namespace Shared.Jobs.Infrastructure.Persistence;

internal sealed class JobsDbContext : DbContext, IUnitOfWork
{
    public JobsDbContext(DbContextOptions<JobsDbContext> options) : base(options) { }

    public DbSet<ScheduledJob> ScheduledJobs => Set<ScheduledJob>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        builder.HasDefaultSchema("jobs");
        builder.ConfigureScheduledJobs();
    }
}
