using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Payment.Application.Discounting;
using Shared.Api;

namespace Payment.Api;

[ApiController]
[Route("api/payment/discounts")]
[Authorize(Roles = "explorer")]
public sealed class DiscountingController : ControllerBase
{
    private readonly DiscountingService _discountingService;
    private readonly DiscountingQueries _discountingQueries;

    public DiscountingController(DiscountingService discountingService, DiscountingQueries discountingQueries)
    {
        _discountingService = discountingService;
        _discountingQueries = discountingQueries;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<DiscountDto>>> GetMyDiscounts()
    {
        return Ok(await _discountingQueries.GetMyDiscountsAsync(User.GetUserId()));
    }

    [HttpGet("products")]
    public async Task<ActionResult<IReadOnlyList<DiscountableProductDto>>> GetDiscountableProducts()
    {
        return Ok(await _discountingQueries.GetDiscountableProductsAsync(User.GetUserId()));
    }

    [HttpGet("{id:guid}/results")]
    public async Task<ActionResult<DiscountResultsDto>> GetDiscountResults(Guid id)
    {
        return Ok(await _discountingQueries.GetDiscountResultsAsync(User.GetUserId(), id));
    }

    [HttpPost]
    public async Task<ActionResult<CreatedDiscountDto>> CreateDiscount(SaveDiscountDto dto)
    {
        return Ok(await _discountingService.CreateDiscountAsync(User.GetUserId(), dto));
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult> ChangeDiscount(Guid id, SaveDiscountDto dto)
    {
        await _discountingService.ChangeDiscountAsync(User.GetUserId(), id, dto);
        return NoContent();
    }

    [HttpDelete("{id:guid}")]
    public async Task<ActionResult> DeleteDiscount(Guid id)
    {
        await _discountingService.DeleteDiscountAsync(User.GetUserId(), id);
        return NoContent();
    }

    [HttpPost("{id:guid}/end")]
    public async Task<ActionResult> EndDiscountEarly(Guid id)
    {
        await _discountingService.EndDiscountEarlyAsync(User.GetUserId(), id);
        return NoContent();
    }
}
