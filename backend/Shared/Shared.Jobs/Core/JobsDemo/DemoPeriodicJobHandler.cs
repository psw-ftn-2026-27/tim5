using Shared.Jobs.Contracts;

namespace Shared.Jobs.Core.JobsDemo;

// The periodic demo job does no work of its own; the demo page shows its last run as Hangfire records it.
public sealed class DemoPeriodicJobHandler : IPeriodicJobHandler
{
    public const string DemoKind = "platform.demo-periodic";
    public static readonly TimeSpan Interval = TimeSpan.FromMinutes(1);

    public string Kind => DemoKind;

    public Task ExecuteAsync() => Task.CompletedTask;
}
