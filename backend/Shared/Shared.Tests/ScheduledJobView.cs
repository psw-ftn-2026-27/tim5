using Shared.Domain.Jobs;

namespace Shared.Tests;

/// <summary>
/// What a test sees of a scheduled job through <see cref="ExplorerApiFactory.GetScheduledJob"/>:
/// a read-only view, so the test has nothing to change.
/// </summary>
public sealed record ScheduledJobView(ScheduledJobStatus Status, DateTime RunAt);
