using Shared.Domain.Exceptions;
using Shared.Jobs.Core.PeriodicJobs;
using Shared.Jobs.Core.ScheduledJobs;

namespace Shared.Jobs.Core.JobsOverview;

public sealed class JobsOverviewQueries
{
    private readonly IScheduledJobReadRepository _jobReadRepository;
    private readonly IPeriodicJobReadRepository _periodicJobReadRepository;
    private readonly IJobHistoryReadRepository _jobHistoryReadRepository;

    public JobsOverviewQueries(
        IScheduledJobReadRepository jobReadRepository,
        IPeriodicJobReadRepository periodicJobReadRepository,
        IJobHistoryReadRepository jobHistoryReadRepository)
    {
        _jobReadRepository = jobReadRepository;
        _periodicJobReadRepository = periodicJobReadRepository;
        _jobHistoryReadRepository = jobHistoryReadRepository;
    }

    public async Task<JobsOverviewDto> GetJobsAsync(int page, int pageSize)
    {
        page = Math.Max(page, 1);
        pageSize = Math.Clamp(pageSize, 1, 100);

        var jobs = await _jobReadRepository.GetPageAsync(page, pageSize);
        var periodicJobs = _periodicJobReadRepository.GetAll();

        return new JobsOverviewDto(jobs, periodicJobs);
    }

    public async Task<JobDetailsDto> GetJobDetailsAsync(Guid id)
    {
        var externalJobId = await _jobReadRepository.GetExternalJobIdAsync(id);
        if (externalJobId is null)
        {
            throw new NotFoundException("The job does not exist.");
        }

        return _jobHistoryReadRepository.GetDetails(externalJobId);
    }
}
