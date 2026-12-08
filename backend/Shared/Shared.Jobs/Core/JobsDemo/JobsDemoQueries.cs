using Shared.Jobs.Core.PeriodicJobs;
using Shared.Jobs.Core.ScheduledJobs;

namespace Shared.Jobs.Core.JobsDemo;

public sealed class JobsDemoQueries
{
    private readonly IScheduledJobReadRepository _jobReadRepository;
    private readonly IPeriodicJobReadRepository _periodicJobReadRepository;

    public JobsDemoQueries(
        IScheduledJobReadRepository jobReadRepository,
        IPeriodicJobReadRepository periodicJobReadRepository)
    {
        _jobReadRepository = jobReadRepository;
        _periodicJobReadRepository = periodicJobReadRepository;
    }

    public async Task<JobsDemoDto> GetDemoJobsAsync()
    {
        var jobs = await _jobReadRepository.GetByKindAsync(DemoJobHandler.DemoKind);
        var periodicJobLastExecutedAt = _periodicJobReadRepository.GetLastExecutedAt(DemoPeriodicJobHandler.DemoKind);

        return new JobsDemoDto(jobs, periodicJobLastExecutedAt);
    }
}
