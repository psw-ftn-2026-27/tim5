using Microsoft.EntityFrameworkCore;
using Shared.Domain;
using Shared.Jobs.Core.JobsDemo;
using Shared.Jobs.Core.JobsOverview;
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

    // Newest first, so jobs that have just run or failed are on the first page.
    public async Task<PageResult<JobOverviewDto>> GetPageAsync(int page, int pageSize)
    {
        var totalCount = await _dbContext.ScheduledJobs.CountAsync();
        var items = await _dbContext.ScheduledJobs
            .OrderByDescending(job => job.RunAt)
            .ThenBy(job => job.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(job => new JobOverviewDto(job.Id, job.Kind, job.SubjectId, job.RunAt, job.Status, job.ExecutedAt))
            .ToListAsync();

        return new PageResult<JobOverviewDto>(items, totalCount);
    }

    public Task<string?> GetExternalJobIdAsync(Guid id)
    {
        return _dbContext.ScheduledJobs
            .Where(job => job.Id == id)
            .Select(job => job.ExternalJobId)
            .FirstOrDefaultAsync();
    }
}
