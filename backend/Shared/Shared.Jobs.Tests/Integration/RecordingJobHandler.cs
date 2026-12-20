using Shared.Jobs.Contracts;

namespace Shared.Jobs.Tests.Integration;

// The one test double allowed for jobs (see backend/AGENTS.md, Testing): a handler of a test-only
// kind that records each call, so a test can observe whether ExecuteJob ran the module's handler.
public sealed class RecordingJobHandler : IJobHandler
{
    public const string RecordingKind = "test.recording";

    private readonly RecordedJobCalls _calls;

    public RecordingJobHandler(RecordedJobCalls calls)
    {
        _calls = calls;
    }

    public string Kind => RecordingKind;

    public Task ExecuteAsync(Guid subjectId)
    {
        _calls.SubjectIds.Add(subjectId);
        return Task.CompletedTask;
    }
}

// Cleared by the base class before every test, the same way Reseed restores the database.
public sealed class RecordedJobCalls
{
    public List<Guid> SubjectIds { get; } = [];
}
