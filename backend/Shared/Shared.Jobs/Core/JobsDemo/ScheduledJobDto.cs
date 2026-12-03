using Shared.Domain.Jobs;

namespace Shared.Jobs.Core.JobsDemo;

public sealed record ScheduledJobDto(Guid SubjectId, DateTime RunAt, ScheduledJobStatus Status, DateTime? ExecutedAt);
