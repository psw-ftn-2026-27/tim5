using Shared.Domain.Exceptions;
using Shared.Jobs.Contracts;
using Shared.Jobs.Core.ScheduledJobs;

namespace Shared.Jobs.Core.JobExecution;

// Hangfire calls this class when a job is due. It is kept apart from JobSchedulingService, so a
// module's handler may itself depend on IJobScheduler without a circular dependency.
public sealed class JobExecutionService
{
    private readonly IScheduledJobRepository _jobRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IEnumerable<IJobHandler> _jobHandlers;
    private readonly IEnumerable<IPeriodicJobHandler> _periodicJobHandlers;

    public JobExecutionService(
        IScheduledJobRepository jobRepository,
        IUnitOfWork unitOfWork,
        IEnumerable<IJobHandler> jobHandlers,
        IEnumerable<IPeriodicJobHandler> periodicJobHandlers)
    {
        _jobRepository = jobRepository;
        _unitOfWork = unitOfWork;
        _jobHandlers = jobHandlers;
        _periodicJobHandlers = periodicJobHandlers;
    }

    // The execution is marked before the module's handler runs, so a repeated call fails before the
    // handler; it is saved only after the handler succeeds, so a failing handler writes nothing and
    // Hangfire retries.
    public async Task ExecuteJobAsync(string kind, Guid subjectId)
    {
        var job = await _jobRepository.GetByKindAndSubjectAsync(kind, subjectId);
        if (job is null)
        {
            throw new NotFoundException("No job of this kind is scheduled for the subject.");
        }

        job.MarkExecuted(DateTime.UtcNow);
        await _jobHandlers.Single(handler => handler.Kind == kind).ExecuteAsync(subjectId);
        await _unitOfWork.SaveChangesAsync();
    }

    // Called by Hangfire once a job has used up all its retries. The failure itself (error and attempt)
    // is recorded by Hangfire; the job only records that it failed, so it can be retried manually.
    public async Task FailJobAsync(string kind, Guid subjectId)
    {
        var job = await _jobRepository.GetByKindAndSubjectAsync(kind, subjectId);
        if (job is null)
        {
            throw new NotFoundException("No job of this kind is scheduled for the subject.");
        }

        job.MarkFailed();
        await _unitOfWork.SaveChangesAsync();
    }

    // Called by Hangfire for each run of a periodic job.
    public Task ExecutePeriodicJobAsync(string kind)
    {
        return _periodicJobHandlers.Single(handler => handler.Kind == kind).ExecuteAsync();
    }
}
