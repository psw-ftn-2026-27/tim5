namespace Shared.Jobs.Core.JobScheduling;

// The port to the library that persists and runs the jobs (Hangfire), implemented in Infrastructure.
public interface IJobQueue
{
    string Schedule(string kind, Guid subjectId, DateTime runAt);
    void Reschedule(string externalJobId, DateTime runAt);
    void Delete(string externalJobId);
    void Requeue(string externalJobId);
    void DefinePeriodic(string kind, TimeSpan interval);
}
