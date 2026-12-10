using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Payment.Application.BundleBrowsing;
using Shared.Domain;

namespace Payment.Api;

[ApiController]
[Route("api/payment/offer")]
[Authorize(Roles = "explorer")]
public sealed class BundleBrowsingController : ControllerBase
{
    private readonly BundleBrowsingQueries _bundleBrowsingQueries;

    public BundleBrowsingController(BundleBrowsingQueries bundleBrowsingQueries)
    {
        _bundleBrowsingQueries = bundleBrowsingQueries;
    }

    [HttpGet]
    public async Task<ActionResult<PageResult<OfferedBundleDto>>> SearchBundles(
        [FromQuery] BundleSearchCriteriaDto criteria,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20)
    {
        return await _bundleBrowsingQueries.SearchBundlesAsync(criteria, page, pageSize);
    }
}
