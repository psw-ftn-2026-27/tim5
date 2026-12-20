namespace Shared.Jobs.Core.JobsOverview;

public sealed record PeriodicJobDto(string Kind, DateTime? LastExecutedAt);
