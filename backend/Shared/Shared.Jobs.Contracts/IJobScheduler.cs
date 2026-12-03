namespace Shared.Jobs.Contracts;

// The single interface through which a module schedules, moves and cancels its background jobs.
// A job is identified by its kind and subject, both chosen by the module.
public interface IJobScheduler
{
    // Schedules a one-off job, or moves the existing job of the same kind and subject to the new time.
    // A time in the past runs the job right away. The time is in UTC.
    Task ScheduleJobAsync(string kind, Guid subjectId, DateTime runAt);

    Task CancelJobAsync(string kind, Guid subjectId);

    // Called at server startup; replaces an earlier definition of the same kind. The interval is
    // whole minutes that divide an hour or whole hours that divide a day.
    void DefinePeriodicJob(string kind, TimeSpan interval);
}
