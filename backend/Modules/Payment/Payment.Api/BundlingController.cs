using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Payment.Application.Bundling;
using Shared.Api;

namespace Payment.Api;

[ApiController]
[Route("api/payment/bundles")]
[Authorize(Roles = "explorer,administrator")]
public sealed class BundlingController : ControllerBase
{
    private readonly BundlingService _bundlingService;
    private readonly BundlingQueries _bundlingQueries;

    public BundlingController(BundlingService bundlingService, BundlingQueries bundlingQueries)
    {
        _bundlingService = bundlingService;
        _bundlingQueries = bundlingQueries;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<BundleDto>>> GetMyBundles()
    {
        return Ok(await _bundlingQueries.GetMyBundlesAsync(User.GetUserId()));
    }

    [HttpGet("products")]
    public async Task<ActionResult<IReadOnlyList<BundleableProductDto>>> GetBundleableProducts()
    {
        return Ok(await _bundlingQueries.GetBundleableProductsAsync(User.GetUserId()));
    }

    [HttpPost]
    public async Task<ActionResult<CreatedBundleDto>> CreateBundle(SaveBundleDto dto)
    {
        return Ok(await _bundlingService.CreateBundleAsync(User.GetUserId(), dto));
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult> ChangeBundle(Guid id, SaveBundleDto dto)
    {
        await _bundlingService.ChangeBundleAsync(User.GetUserId(), id, dto);
        return NoContent();
    }

    [HttpDelete("{id:guid}")]
    public async Task<ActionResult> DeleteBundle(Guid id)
    {
        await _bundlingService.DeleteBundleAsync(User.GetUserId(), id);
        return NoContent();
    }

    [HttpPost("{id:guid}/publish")]
    public async Task<ActionResult> PublishBundle(Guid id)
    {
        await _bundlingService.PublishBundleAsync(User.GetUserId(), id);
        return NoContent();
    }

    [HttpPost("{id:guid}/archive")]
    public async Task<ActionResult> ArchiveBundle(Guid id)
    {
        await _bundlingService.ArchiveBundleAsync(User.GetUserId(), id);
        return NoContent();
    }
}
