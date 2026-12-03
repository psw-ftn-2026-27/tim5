using Shared.Domain.Exceptions;
using Shared.Domain.Jobs;
using Shared.Jobs.Contracts;
using Shared.Jobs.Core.ScheduledJobs;

namespace Shared.Jobs.Core.JobScheduling;

public sealed class JobSchedulingService : IJobScheduler
{
    private readonly IScheduledJobRepository _jobRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IJobQueue _jobQueue;

    public JobSchedulingService(IScheduledJobRepository jobRepository, IUnitOfWork unitOfWork, IJobQueue jobQueue)
    {
        _jobRepository = jobRepository;
        _unitOfWork = unitOfWork;
        _jobQueue = jobQueue;
    }

    public async Task ScheduleJobAsync(string kind, Guid subjectId, DateTime runAt)
    {
        var job = await _jobRepository.GetByKindAndSubjectAsync(kind, subjectId);
        if (job is null)
        {
            var externalJobId = _jobQueue.Schedule(kind, subjectId, runAt);
            _jobRepository.Add(new ScheduledJob(kind, subjectId, runAt, externalJobId));
        }
        else
        {
            job.Reschedule(runAt);
            _jobQueue.Reschedule(job.ExternalJobId, runAt);
        }
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task CancelJobAsync(string kind, Guid subjectId)
    {
        var job = await GetJobAsync(kind, subjectId);

        job.Cancel();
        _jobQueue.Delete(job.ExternalJobId);
        await _unitOfWork.SaveChangesAsync();
    }

    public void DefinePeriodicJob(string kind, TimeSpan interval)
    {
        _jobQueue.DefinePeriodic(kind, interval);
    }

    private async Task<ScheduledJob> GetJobAsync(string kind, Guid subjectId)
    {
        var job = await _jobRepository.GetByKindAndSubjectAsync(kind, subjectId);
        if (job is null)
        {
            throw new NotFoundException("No job of this kind is scheduled for the subject.");
        }

        return job;
    }
}
