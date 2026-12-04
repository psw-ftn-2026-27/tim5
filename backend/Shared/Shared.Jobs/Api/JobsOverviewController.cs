using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shared.Jobs.Core.JobsOverview;

namespace Shared.Jobs.Api;

// The administrator's overview of the jobs of all modules, with a manual retry of a failed job.
[ApiController]
[Route("api/platform/jobs")]
[Authorize(Roles = "administrator")]
public sealed class JobsOverviewController : ControllerBase
{
    private readonly JobsOverviewQueries _overviewQueries;
    private readonly JobsOverviewService _overviewService;

    public JobsOverviewController(JobsOverviewQueries overviewQueries, JobsOverviewService overviewService)
    {
        _overviewQueries = overviewQueries;
        _overviewService = overviewService;
    }

    [HttpGet]
    public async Task<ActionResult<JobsOverviewDto>> GetJobs([FromQuery] int page = 1, [FromQuery] int pageSize = 20)
    {
        return await _overviewQueries.GetJobsAsync(page, pageSize);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<JobDetailsDto>> GetJobDetails(Guid id)
    {
        return await _overviewQueries.GetJobDetailsAsync(id);
    }

    [HttpPost("{id:guid}/retry")]
    public async Task<ActionResult> RetryJob(Guid id)
    {
        await _overviewService.RetryJobAsync(id);
        return NoContent();
    }
}
