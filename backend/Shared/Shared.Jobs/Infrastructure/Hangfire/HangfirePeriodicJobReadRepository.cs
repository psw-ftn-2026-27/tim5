using Hangfire;
using Hangfire.Storage;
using Shared.Jobs.Core.JobsOverview;
using Shared.Jobs.Core.PeriodicJobs;

namespace Shared.Jobs.Infrastructure.Hangfire;

internal sealed class HangfirePeriodicJobReadRepository : IPeriodicJobReadRepository
{
    private readonly JobStorage _storage;

    public HangfirePeriodicJobReadRepository(JobStorage storage)
    {
        _storage = storage;
    }

    public DateTime? GetLastExecutedAt(string kind)
    {
        using var connection = _storage.GetConnection();
        return connection.GetRecurringJobs([kind]).SingleOrDefault()?.LastExecution;
    }

    // A periodic job is kept in Hangfire under its kind, so the recurring job's identifier is the kind.
    public List<PeriodicJobDto> GetAll()
    {
        using var connection = _storage.GetConnection();
        return connection.GetRecurringJobs()
            .Select(job => new PeriodicJobDto(job.Id, job.LastExecution))
            .ToList();
    }
}
