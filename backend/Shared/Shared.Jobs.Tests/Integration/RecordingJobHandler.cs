using Shared.Jobs.Contracts;

namespace Shared.Jobs.Tests.Integration;

// The one test double allowed for jobs (see backend/AGENTS.md, Testing): a handler of a test-only
// kind that records each call, so a test can observe whether ExecuteJob ran the module's handler.
// For one known subject it fails after recording the call, the way a module's handler fails.
public sealed class RecordingJobHandler : IJobHandler
{
    public const string RecordingKind = "test.recording";
    public static readonly Guid FailingSubjectId = Guid.Parse("00000000-0000-0000-0009-000000000006");

    private readonly RecordedJobCalls _calls;

    public RecordingJobHandler(RecordedJobCalls calls)
    {
        _calls = calls;
    }

    public string Kind => RecordingKind;

    public Task ExecuteAsync(Guid subjectId)
    {
        _calls.SubjectIds.Add(subjectId);
        if (subjectId == FailingSubjectId)
        {
            throw new InvalidOperationException("The handler failed for this subject.");
        }
        return Task.CompletedTask;
    }
}

// Cleared by the base class before every test, the same way Reseed restores the database.
public sealed class RecordedJobCalls
{
    public List<Guid> SubjectIds { get; } = [];
}
