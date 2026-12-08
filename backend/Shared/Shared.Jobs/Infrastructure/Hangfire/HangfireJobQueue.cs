using Hangfire;
using Shared.Jobs.Core.JobExecution;
using Shared.Jobs.Core.JobScheduling;

namespace Shared.Jobs.Infrastructure.Hangfire;

internal sealed class HangfireJobQueue : IJobQueue
{
    private readonly IBackgroundJobClient _backgroundJobs;
    private readonly IRecurringJobManager _recurringJobs;

    public HangfireJobQueue(IBackgroundJobClient backgroundJobs, IRecurringJobManager recurringJobs)
    {
        _backgroundJobs = backgroundJobs;
        _recurringJobs = recurringJobs;
    }

    public string Schedule(string kind, Guid subjectId, DateTime runAt)
    {
        return _backgroundJobs.Schedule<JobExecutionService>(
            service => service.ExecuteJobAsync(kind, subjectId), new DateTimeOffset(runAt));
    }

    public void Reschedule(string externalJobId, DateTime runAt)
    {
        _backgroundJobs.Reschedule(externalJobId, new DateTimeOffset(runAt));
    }

    public void Delete(string externalJobId)
    {
        _backgroundJobs.Delete(externalJobId);
    }

    // Requeues the existing Hangfire job instead of creating a new one. Its retry count stays at the
    // limit, so AutomaticRetry does not retry it again and the requeued job gets one attempt.
    public void Requeue(string externalJobId)
    {
        _backgroundJobs.Requeue(externalJobId);
    }

    // The periodic job is kept under its kind as a fixed identifier, so a second definition replaces the first.
    public void DefinePeriodic(string kind, TimeSpan interval)
    {
        _recurringJobs.AddOrUpdate<JobExecutionService>(
            kind, service => service.ExecutePeriodicJobAsync(kind), ToCron(interval));
    }

    private static string ToCron(TimeSpan interval)
    {
        if (interval.Ticks % TimeSpan.TicksPerMinute != 0)
        {
            throw new ArgumentOutOfRangeException(nameof(interval), "A periodic job runs in whole minutes or hours.");
        }

        var minutes = (int)interval.TotalMinutes;
        if (minutes >= 1 && minutes < 60 && 60 % minutes == 0)
        {
            return $"*/{minutes} * * * *";
        }

        var hours = minutes / 60;
        if (minutes % 60 == 0 && hours >= 1 && hours <= 24 && 24 % hours == 0)
        {
            return $"0 */{hours} * * *";
        }

        throw new ArgumentOutOfRangeException(nameof(interval),
            "A periodic job runs every whole number of minutes that divides an hour or hours that divides a day.");
    }
}
