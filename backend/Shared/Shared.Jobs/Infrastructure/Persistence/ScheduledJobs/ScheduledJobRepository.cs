using Microsoft.EntityFrameworkCore;
using Shared.Domain.Jobs;
using Shared.Jobs.Core.ScheduledJobs;

namespace Shared.Jobs.Infrastructure.Persistence.ScheduledJobs;

internal sealed class ScheduledJobRepository : IScheduledJobRepository
{
    private readonly JobsDbContext _dbContext;

    public ScheduledJobRepository(JobsDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<ScheduledJob?> GetByIdAsync(Guid id)
    {
        return _dbContext.ScheduledJobs.FirstOrDefaultAsync(job => job.Id == id);
    }

    public Task<ScheduledJob?> GetByKindAndSubjectAsync(string kind, Guid subjectId)
    {
        return _dbContext.ScheduledJobs.FirstOrDefaultAsync(job => job.Kind == kind && job.SubjectId == subjectId);
    }

    public void Add(ScheduledJob job)
    {
        _dbContext.ScheduledJobs.Add(job);
    }
}
