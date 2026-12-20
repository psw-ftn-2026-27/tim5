using Shared.Domain.Exceptions;
using Shared.Jobs.Core.JobScheduling;
using Shared.Jobs.Core.ScheduledJobs;

namespace Shared.Jobs.Core.JobsOverview;

public sealed class JobsOverviewService
{
    private readonly IScheduledJobRepository _jobRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IJobQueue _jobQueue;

    public JobsOverviewService(IScheduledJobRepository jobRepository, IUnitOfWork unitOfWork, IJobQueue jobQueue)
    {
        _jobRepository = jobRepository;
        _unitOfWork = unitOfWork;
        _jobQueue = jobQueue;
    }

    // The same Hangfire job is requeued, so no new job is made. Hangfire has already used up its
    // automatic retries on it, so the requeued job gets one attempt. The job is saved as scheduled
    // before it is requeued, because Hangfire may run it at once and must find it scheduled.
    public async Task RetryJobAsync(Guid id)
    {
        var job = await _jobRepository.GetByIdAsync(id);
        if (job is null)
        {
            throw new NotFoundException("The job does not exist.");
        }

        job.Retry();
        await _unitOfWork.SaveChangesAsync();
        _jobQueue.Requeue(job.ExternalJobId);
    }
}
