using Hangfire;
using Hangfire.Storage;
using Shared.Jobs.Core.JobsDemo;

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
}
