using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Payment.Application.PayoutReviewing;
using Shared.Api;

namespace Payment.Api;

[ApiController]
[Route("api/payment/payouts")]
[Authorize(Roles = "administrator")]
public sealed class PayoutReviewingController : ControllerBase
{
    private readonly PayoutReviewingService _payoutReviewingService;
    private readonly PayoutReviewingQueries _payoutReviewingQueries;

    public PayoutReviewingController(PayoutReviewingService payoutReviewingService, PayoutReviewingQueries payoutReviewingQueries)
    {
        _payoutReviewingService = payoutReviewingService;
        _payoutReviewingQueries = payoutReviewingQueries;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<PendingPayoutDto>>> GetPendingPayouts()
    {
        return Ok(await _payoutReviewingQueries.GetPendingPayoutsAsync());
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<PayoutStatementDto>> GetPayoutStatement(Guid id)
    {
        return await _payoutReviewingQueries.GetPayoutStatementAsync(id);
    }

    [HttpPost("{id:guid}/approval")]
    public async Task<ActionResult> Approve(Guid id)
    {
        await _payoutReviewingService.ApprovePayoutAsync(User.GetUserId(), id);
        return NoContent();
    }

    [HttpPost("{id:guid}/rejection")]
    public async Task<ActionResult> Reject(Guid id, RejectPayoutDto dto)
    {
        await _payoutReviewingService.RejectPayoutAsync(id, dto);
        return NoContent();
    }
}
