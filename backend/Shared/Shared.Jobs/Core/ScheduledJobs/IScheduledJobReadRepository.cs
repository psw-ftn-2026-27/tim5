using Shared.Domain;
using Shared.Jobs.Core.JobsDemo;
using Shared.Jobs.Core.JobsOverview;

namespace Shared.Jobs.Core.ScheduledJobs;

public interface IScheduledJobReadRepository
{
    Task<List<ScheduledJobDto>> GetByKindAsync(string kind);
    Task<PageResult<JobOverviewDto>> GetPageAsync(int page, int pageSize);
    Task<string?> GetExternalJobIdAsync(Guid id);
}
