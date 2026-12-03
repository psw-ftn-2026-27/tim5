using Microsoft.EntityFrameworkCore;
using Shared.Jobs.Core.JobsDemo;
using Shared.Jobs.Core.ScheduledJobs;

namespace Shared.Jobs.Infrastructure.Persistence.ScheduledJobs;

internal sealed class ScheduledJobReadRepository : IScheduledJobReadRepository
{
    private readonly JobsDbContext _dbContext;

    public ScheduledJobReadRepository(JobsDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<List<ScheduledJobDto>> GetByKindAsync(string kind)
    {
        return _dbContext.ScheduledJobs
            .Where(job => job.Kind == kind)
            .OrderBy(job => job.RunAt)
            .Select(job => new ScheduledJobDto(job.SubjectId, job.RunAt, job.Status, job.ExecutedAt))
            .ToListAsync();
    }
}
