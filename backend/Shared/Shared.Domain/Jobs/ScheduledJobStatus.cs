namespace Shared.Domain.Jobs;

public enum ScheduledJobStatus
{
    Scheduled,
    Executed,
    Cancelled,
    Failed
}
