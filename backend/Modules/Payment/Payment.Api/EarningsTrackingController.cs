using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Payment.Application.EarningsTracking;
using Shared.Api;

namespace Payment.Api;

[ApiController]
[Route("api/payment/earnings")]
[Authorize(Roles = "explorer")]
public sealed class EarningsTrackingController : ControllerBase
{
    private readonly EarningsTrackingService _earningsTrackingService;
    private readonly EarningsTrackingQueries _earningsTrackingQueries;

    public EarningsTrackingController(EarningsTrackingService earningsTrackingService, EarningsTrackingQueries earningsTrackingQueries)
    {
        _earningsTrackingService = earningsTrackingService;
        _earningsTrackingQueries = earningsTrackingQueries;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<StatementSummaryDto>>> GetMyStatements()
    {
        return Ok(await _earningsTrackingQueries.GetMyStatementsAsync(User.GetUserId()));
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<StatementDto>> GetMyStatement(Guid id)
    {
        return await _earningsTrackingQueries.GetMyStatementAsync(User.GetUserId(), id);
    }

    [HttpPost("{id:guid}/payout-request")]
    public async Task<ActionResult> RequestPayout(Guid id)
    {
        await _earningsTrackingService.RequestPayoutAsync(User.GetUserId(), id);
        return NoContent();
    }
}
