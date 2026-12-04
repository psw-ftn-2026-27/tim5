using Hangfire.States;
using Hangfire.Storage;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Shared.Jobs.Core.JobExecution;

namespace Shared.Jobs.Infrastructure.Hangfire;

// AutomaticRetry turns a failed attempt into a new scheduled attempt while retries are left, so a job
// is applied the Failed state only once its retries are used up, and again after a failed manual
// retry. That is when FailJob records the failure. Only scheduled jobs are recorded: periodic jobs
// and mail deliveries run on Hangfire too, but have no ScheduledJob.
internal sealed class JobFailureFilter : IApplyStateFilter
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<JobFailureFilter> _logger;

    public JobFailureFilter(IServiceScopeFactory scopeFactory, ILogger<JobFailureFilter> logger)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    public void OnStateApplied(ApplyStateContext context, IWriteOnlyTransaction transaction)
    {
        var job = context.BackgroundJob.Job;
        if (context.NewState is not FailedState
            || job.Type != typeof(JobExecutionService)
            || job.Method.Name != nameof(JobExecutionService.ExecuteJobAsync))
        {
            return;
        }

        var kind = (string)job.Args[0];
        var subjectId = (Guid)job.Args[1];

        // Hangfire calls filters synchronously. A filter that throws would break Hangfire's own state
        // change, so a job that cannot be marked failed (already executed, or no longer stored) is logged.
        try
        {
            using var scope = _scopeFactory.CreateScope();
            var executionService = scope.ServiceProvider.GetRequiredService<JobExecutionService>();
            executionService.FailJobAsync(kind, subjectId).GetAwaiter().GetResult();
        }
        catch (Exception exception)
        {
            _logger.LogError(exception, "Could not record the failure of job {Kind} for subject {SubjectId}.", kind, subjectId);
        }
    }

    public void OnStateUnapplied(ApplyStateContext context, IWriteOnlyTransaction transaction)
    {
    }
}
