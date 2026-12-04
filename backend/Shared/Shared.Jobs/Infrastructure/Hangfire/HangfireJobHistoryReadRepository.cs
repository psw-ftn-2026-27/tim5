using Hangfire;
using Hangfire.States;
using Shared.Jobs.Core.JobsOverview;

namespace Shared.Jobs.Infrastructure.Hangfire;

// Hangfire keeps every state a job passes through: each attempt enters Processing, and each failed
// attempt, including those AutomaticRetry retried, is kept as a Failed state with its exception type
// and message.
internal sealed class HangfireJobHistoryReadRepository : IJobHistoryReadRepository
{
    private readonly JobStorage _storage;

    public HangfireJobHistoryReadRepository(JobStorage storage)
    {
        _storage = storage;
    }

    // A job unknown to Hangfire (for example one whose history Hangfire has expired) has no recorded attempts.
    public JobDetailsDto GetDetails(string externalJobId)
    {
        var history = _storage.GetMonitoringApi().JobDetails(externalJobId)?.History ?? [];

        var attemptCount = history.Count(state => state.StateName == ProcessingState.StateName);
        var failures = history
            .Where(state => state.StateName == FailedState.StateName)
            .Select(state => new JobFailureDto(
                state.CreatedAt,
                state.Data["ExceptionType"],
                state.Data["ExceptionMessage"]))
            .ToList();

        return new JobDetailsDto(attemptCount, failures);
    }
}
