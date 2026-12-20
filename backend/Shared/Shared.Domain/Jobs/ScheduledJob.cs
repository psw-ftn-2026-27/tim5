using Shared.Domain.Exceptions;

namespace Shared.Domain.Jobs;

public sealed class ScheduledJob : AggregateRoot
{
    public string Kind { get; private set; }
    public Guid SubjectId { get; private set; }
    public DateTime RunAt { get; private set; }
    public string ExternalJobId { get; private set; }
    public ScheduledJobStatus Status { get; private set; }
    public DateTime? ExecutedAt { get; private set; }

    private ScheduledJob()
    {
        Kind = null!;
        ExternalJobId = null!;
    }

    // Created after the job is scheduled in Hangfire, which hands back the external identifier.
    public ScheduledJob(string kind, Guid subjectId, DateTime runAt, string externalJobId) : base(Guid.NewGuid())
    {
        if (string.IsNullOrWhiteSpace(kind))
        {
            throw new DomainException("A scheduled job requires a kind.");
        }
        if (string.IsNullOrWhiteSpace(externalJobId))
        {
            throw new DomainException("A scheduled job requires an external job identifier.");
        }

        Kind = kind;
        SubjectId = subjectId;
        RunAt = runAt;
        ExternalJobId = externalJobId;
        Status = ScheduledJobStatus.Scheduled;
    }

    public void Reschedule(DateTime runAt)
    {
        EnsureScheduled();

        RunAt = runAt;
    }

    public void Cancel()
    {
        EnsureScheduled();

        Status = ScheduledJobStatus.Cancelled;
    }

    // Hangfire runs a job at least once, so a second execution of the same job is rejected here.
    public void MarkExecuted(DateTime at)
    {
        EnsureScheduled();

        Status = ScheduledJobStatus.Executed;
        ExecutedAt = at;
    }

    // Recorded when Hangfire has used up all retries of the job.
    public void MarkFailed()
    {
        EnsureScheduled();

        Status = ScheduledJobStatus.Failed;
    }

    // A manual retry returns the same job to scheduled, so its next run is recorded by MarkExecuted or MarkFailed.
    public void Retry()
    {
        if (Status != ScheduledJobStatus.Failed)
        {
            throw new DomainException("Only a failed job can be retried.");
        }

        Status = ScheduledJobStatus.Scheduled;
    }

    private void EnsureScheduled()
    {
        if (Status != ScheduledJobStatus.Scheduled)
        {
            throw new DomainException("The job is not scheduled; it has already been executed, cancelled or has failed.");
        }
    }
}
