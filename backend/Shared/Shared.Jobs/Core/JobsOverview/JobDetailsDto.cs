namespace Shared.Jobs.Core.JobsOverview;

public sealed record JobDetailsDto(int AttemptCount, List<JobFailureDto> Failures);
