using Shared.Jobs.Core.JobsDemo;

namespace Shared.Jobs.Core.ScheduledJobs;

public interface IScheduledJobReadRepository
{
    Task<List<ScheduledJobDto>> GetByKindAsync(string kind);
}
