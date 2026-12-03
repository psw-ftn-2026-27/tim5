namespace Shared.Jobs.Core.JobsDemo;

// Periodic jobs are not an aggregate; Hangfire keeps them, so their runs are read from Hangfire.
public interface IPeriodicJobReadRepository
{
    DateTime? GetLastExecutedAt(string kind);
}
