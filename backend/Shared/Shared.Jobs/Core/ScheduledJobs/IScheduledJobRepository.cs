using Shared.Domain.Jobs;

namespace Shared.Jobs.Core.ScheduledJobs;

public interface IScheduledJobRepository
{
    Task<ScheduledJob?> GetByIdAsync(Guid id);
    Task<ScheduledJob?> GetByKindAndSubjectAsync(string kind, Guid subjectId);
    void Add(ScheduledJob job);
}
