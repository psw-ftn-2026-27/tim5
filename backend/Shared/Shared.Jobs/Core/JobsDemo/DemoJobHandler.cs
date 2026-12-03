using Shared.Jobs.Contracts;

namespace Shared.Jobs.Core.JobsDemo;

// The demo job does no work of its own; the demo page shows that it ran through the recorded execution.
public sealed class DemoJobHandler : IJobHandler
{
    public const string DemoKind = "platform.demo";

    public string Kind => DemoKind;

    public Task ExecuteAsync(Guid subjectId) => Task.CompletedTask;
}
