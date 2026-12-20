using Shared.Jobs.Core.JobsOverview;

namespace Shared.Jobs.Core.PeriodicJobs;

// Periodic jobs are not an aggregate; Hangfire keeps them, so their runs are read from Hangfire.
public interface IPeriodicJobReadRepository
{
    DateTime? GetLastExecutedAt(string kind);
    List<PeriodicJobDto> GetAll();
}
