using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Payment.Application.SalesReporting;
using Shared.Api;

namespace Payment.Api;

[ApiController]
[Route("api/payment/sales")]
[Authorize(Roles = "explorer")]
public sealed class SalesReportingController : ControllerBase
{
    private readonly SalesReportingQueries _salesReportingQueries;

    public SalesReportingController(SalesReportingQueries salesReportingQueries)
    {
        _salesReportingQueries = salesReportingQueries;
    }

    [HttpGet]
    public async Task<ActionResult<SalesOverviewDto>> GetSalesOverview(
        [FromQuery] DateOnly? from,
        [FromQuery] DateOnly? to,
        [FromQuery] Guid? productId)
    {
        return Ok(await _salesReportingQueries.GetSalesOverviewAsync(User.GetUserId(), from, to, productId));
    }
}
