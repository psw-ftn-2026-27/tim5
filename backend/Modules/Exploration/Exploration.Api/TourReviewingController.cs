using Exploration.Application.TourReviewing;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shared.Api;

namespace Exploration.Api;

[ApiController]
[Route("api/exploration/tours")]
[Authorize(Roles = "explorer")]
public sealed class TourReviewingController : ControllerBase
{
    private readonly TourReviewingService _reviewingService;
    private readonly TourReviewingQueries _reviewingQueries;

    public TourReviewingController(
        TourReviewingService reviewingService,
        TourReviewingQueries reviewingQueries)
    {
        _reviewingService = reviewingService;
        _reviewingQueries = reviewingQueries;
    }

    [HttpGet("{tourId:guid}/reviews")]
    public async Task<ActionResult<TourReviewsDto>> GetReviews(
        Guid tourId,
        [FromQuery] TourReviewSortOrder sort = TourReviewSortOrder.Newest,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10)
    {
        return await _reviewingQueries.GetTourReviewsAsync(tourId, sort, page, pageSize);
    }

    [HttpGet("{tourId:guid}/reviews/mine")]
    public async Task<ActionResult<MyTourReviewDto>> GetMyReview(Guid tourId)
    {
        return await _reviewingQueries.GetMyReviewAsync(tourId, User.GetUserId());
    }

    [HttpPost("{tourId:guid}/reviews")]
    public async Task<ActionResult> WriteReview(Guid tourId, WriteReviewDto dto)
    {
        await _reviewingService.WriteAsync(tourId, User.GetUserId(), dto);
        return NoContent();
    }

    [HttpPut("{tourId:guid}/reviews/mine")]
    public async Task<ActionResult> EditReview(Guid tourId, EditReviewDto dto)
    {
        await _reviewingService.EditAsync(tourId, User.GetUserId(), dto);
        return NoContent();
    }
}
