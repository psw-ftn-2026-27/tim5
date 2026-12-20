namespace Shared.Jobs.Core.JobsOverview;

// Errors and attempts are not kept in ScheduledJob; Hangfire records them for every run, so they are read from Hangfire.
public interface IJobHistoryReadRepository
{
    JobDetailsDto GetDetails(string externalJobId);
}
