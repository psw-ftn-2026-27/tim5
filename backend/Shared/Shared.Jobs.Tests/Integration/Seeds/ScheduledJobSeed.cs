using Shared.Domain.Jobs;
using Shared.Jobs.Core.JobsDemo;

namespace Shared.Jobs.Tests.Integration.Seeds;

// External job identifiers are numeric because Hangfire's PostgreSQL storage numbers its jobs;
// no Hangfire job exists under them, which Hangfire treats as nothing to move or delete.
internal static class ScheduledJobSeed
{
    public static readonly ScheduledJob ScheduledDemoJob = new(
        DemoJobHandler.DemoKind,
        Guid.Parse("00000000-0000-0000-0009-000000000001"),
        new DateTime(2030, 1, 10, 9, 0, 0, DateTimeKind.Utc),
        "900001");

    public static readonly ScheduledJob ExecutedDemoJob = new(
        DemoJobHandler.DemoKind,
        Guid.Parse("00000000-0000-0000-0009-000000000002"),
        new DateTime(2026, 11, 20, 9, 0, 0, DateTimeKind.Utc),
        "900002");

    public static readonly ScheduledJob ScheduledRecordingJob = new(
        RecordingJobHandler.RecordingKind,
        Guid.Parse("00000000-0000-0000-0009-000000000003"),
        new DateTime(2026, 11, 21, 9, 0, 0, DateTimeKind.Utc),
        "900003");

    public static readonly ScheduledJob ExecutedRecordingJob = new(
        RecordingJobHandler.RecordingKind,
        Guid.Parse("00000000-0000-0000-0009-000000000004"),
        new DateTime(2026, 11, 21, 10, 0, 0, DateTimeKind.Utc),
        "900004");

    public static readonly ScheduledJob FailedDemoJob = new(
        DemoJobHandler.DemoKind,
        Guid.Parse("00000000-0000-0000-0009-000000000005"),
        new DateTime(2026, 11, 22, 9, 0, 0, DateTimeKind.Utc),
        "900005");

    public static readonly ScheduledJob ScheduledFailingRecordingJob = new(
        RecordingJobHandler.RecordingKind,
        RecordingJobHandler.FailingSubjectId,
        new DateTime(2026, 11, 23, 9, 0, 0, DateTimeKind.Utc),
        "900006");

    static ScheduledJobSeed()
    {
        ExecutedDemoJob.MarkExecuted(new DateTime(2026, 11, 20, 9, 0, 5, DateTimeKind.Utc));
        ExecutedRecordingJob.MarkExecuted(new DateTime(2026, 11, 21, 10, 0, 5, DateTimeKind.Utc));
        FailedDemoJob.MarkFailed();
    }

    public static ScheduledJob[] All => [ScheduledDemoJob, ExecutedDemoJob, ScheduledRecordingJob, ExecutedRecordingJob, FailedDemoJob, ScheduledFailingRecordingJob];
}
