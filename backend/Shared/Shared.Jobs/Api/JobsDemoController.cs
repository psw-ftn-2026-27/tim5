using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shared.Jobs.Core.JobScheduling;
using Shared.Jobs.Core.JobsDemo;

namespace Shared.Jobs.Api;

// The demo page schedules, moves and cancels jobs through the same commands modules use, with the demo kind.
[ApiController]
[Route("api/platform/jobs-demo")]
[Authorize(Roles = "administrator")]
public sealed class JobsDemoController : ControllerBase
{
    private readonly JobSchedulingService _schedulingService;
    private readonly JobsDemoQueries _demoQueries;

    public JobsDemoController(JobSchedulingService schedulingService, JobsDemoQueries demoQueries)
    {
        _schedulingService = schedulingService;
        _demoQueries = demoQueries;
    }

    [HttpGet]
    public async Task<ActionResult<JobsDemoDto>> GetDemoJobs()
    {
        return await _demoQueries.GetDemoJobsAsync();
    }

    [HttpPut("jobs/{subjectId:guid}")]
    public async Task<ActionResult> ScheduleDemoJob(Guid subjectId, DemoJobTimeDto dto)
    {
        await _schedulingService.ScheduleJobAsync(DemoJobHandler.DemoKind, subjectId, dto.RunAt);
        return NoContent();
    }

    [HttpDelete("jobs/{subjectId:guid}")]
    public async Task<ActionResult> CancelDemoJob(Guid subjectId)
    {
        await _schedulingService.CancelJobAsync(DemoJobHandler.DemoKind, subjectId);
        return NoContent();
    }
}
