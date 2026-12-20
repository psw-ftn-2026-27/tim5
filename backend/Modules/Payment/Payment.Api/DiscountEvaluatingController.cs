using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Payment.Application.DiscountEvaluating;
using Shared.Api;

namespace Payment.Api;

[ApiController]
[Route("api/payment/discounts")]
[Authorize(Roles = "explorer")]
public sealed class DiscountEvaluatingController : ControllerBase
{
    private readonly DiscountEvaluatingQueries _discountEvaluatingQueries;

    public DiscountEvaluatingController(DiscountEvaluatingQueries discountEvaluatingQueries)
    {
        _discountEvaluatingQueries = discountEvaluatingQueries;
    }

    [HttpGet("{id:guid}/results")]
    public async Task<ActionResult<DiscountResultsDto>> GetDiscountResults(Guid id)
    {
        return Ok(await _discountEvaluatingQueries.GetDiscountResultsAsync(User.GetUserId(), id));
    }
}
