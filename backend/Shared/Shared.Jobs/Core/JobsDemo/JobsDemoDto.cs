namespace Shared.Jobs.Core.JobsDemo;

public sealed record JobsDemoDto(List<ScheduledJobDto> Jobs, DateTime? PeriodicJobLastExecutedAt);
