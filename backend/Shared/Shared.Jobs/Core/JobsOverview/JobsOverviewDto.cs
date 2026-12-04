using Shared.Domain;

namespace Shared.Jobs.Core.JobsOverview;

public sealed record JobsOverviewDto(PageResult<JobOverviewDto> Jobs, List<PeriodicJobDto> PeriodicJobs);
