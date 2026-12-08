using Shared.Domain.Jobs;

namespace Shared.Jobs.Core.JobsOverview;

public sealed record JobOverviewDto(
    Guid Id, string Kind, Guid SubjectId, DateTime RunAt, ScheduledJobStatus Status, DateTime? ExecutedAt);
