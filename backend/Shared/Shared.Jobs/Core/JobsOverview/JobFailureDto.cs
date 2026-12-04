namespace Shared.Jobs.Core.JobsOverview;

public sealed record JobFailureDto(DateTime FailedAt, string ExceptionType, string ExceptionMessage);
