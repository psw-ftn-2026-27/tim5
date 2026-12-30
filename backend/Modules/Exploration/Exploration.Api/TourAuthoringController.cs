using Exploration.Application.TourAuthoring;
using Exploration.Application.Tours;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shared.Api;

namespace Exploration.Api;

[ApiController]
[Route("api/exploration/tours")]
[Authorize(Roles = "explorer")]
public sealed class TourAuthoringController : ControllerBase
{
    private readonly TourAuthoringService _authoringService;
    private readonly TourAuthoringQueries _authoringQueries;

    public TourAuthoringController(
        TourAuthoringService authoringService,
        TourAuthoringQueries authoringQueries)
    {
        _authoringService = authoringService;
        _authoringQueries = authoringQueries;
    }

    [HttpPost]
    public async Task<ActionResult<TourDto>> Create(CreateTourDto dto)
    {
        return await _authoringService.CreateAsync(User.GetUserId(), dto);
    }

    [HttpPost("from-zone")]
    public async Task<ActionResult<TourDto>> CreateFromZone(CreateTourFromZoneDto dto)
    {
        return await _authoringService.CreateFromZoneAsync(User.GetUserId(), dto);
    }

    [HttpPost("{id:guid}/transport-times")]
    public async Task<ActionResult> AddTransportTime(Guid id, TransportTimeDto dto)
    {
        await _authoringService.AddTransportTimeAsync(id, User.GetUserId(), dto);
        return NoContent();
    }

    [HttpPost("{id:guid}/archive")]
    public async Task<ActionResult> Archive(Guid id)
    {
        await _authoringService.ArchiveAsync(id, User.GetUserId());
        return NoContent();
    }

    [HttpPost("{id:guid}/reactivate")]
    public async Task<ActionResult> Reactivate(Guid id)
    {
        await _authoringService.ReactivateAsync(id, User.GetUserId());
        return NoContent();
    }

    [HttpPut("{id:guid}/recommended-group-size")]
    public async Task<ActionResult> ChangeRecommendedGroupSize(Guid id, GroupSizeDto dto)
    {
        await _authoringService.ChangeRecommendedGroupSizeAsync(id, User.GetUserId(), dto);
        return NoContent();
    }

    [HttpGet("mine")]
    public async Task<ActionResult<List<TourWithIndicatorsDto>>> GetMine()
    {
        return await _authoringQueries.GetByAuthorAsync(User.GetUserId());
    }

    [HttpGet("mine/{id:guid}")]
    public async Task<ActionResult<TourWithKeyPointsDto>> GetMineWithKeyPoints(Guid id)
    {
        return await _authoringQueries.GetOwnedTourWithKeyPointsAsync(id, User.GetUserId());
    }
}
