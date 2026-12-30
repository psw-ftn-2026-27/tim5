using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Payment.Application.UsageReporting;
using Shared.Api;

namespace Payment.Api;

[ApiController]
[Route("api/payment/usage")]
[Authorize(Roles = "explorer")]
public sealed class UsageReportingController : ControllerBase
{
    private readonly UsageReportingQueries _usageReportingQueries;

    public UsageReportingController(UsageReportingQueries usageReportingQueries)
    {
        _usageReportingQueries = usageReportingQueries;
    }

    [HttpGet]
    public async Task<ActionResult<UsageOverviewDto>> GetUsageOverview()
    {
        return Ok(await _usageReportingQueries.GetUsageOverviewAsync(User.GetUserId()));
    }
}
