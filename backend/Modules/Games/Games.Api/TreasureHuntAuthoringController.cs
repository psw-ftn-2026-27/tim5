using Games.Application.TreasureHuntAuthoring;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Games.Api;

[ApiController]
[Route("api/games/treasure-hunts")]
[Authorize(Roles = "administrator")]
public sealed class TreasureHuntAuthoringController : ControllerBase
{
    private readonly TreasureHuntAuthoringService _authoringService;
    private readonly TreasureHuntAuthoringQueries _authoringQueries;

    public TreasureHuntAuthoringController(
        TreasureHuntAuthoringService authoringService,
        TreasureHuntAuthoringQueries authoringQueries)
    {
        _authoringService = authoringService;
        _authoringQueries = authoringQueries;
    }

    [HttpGet]
    public async Task<ActionResult<List<TreasureHuntSummaryDto>>> GetAll()
    {
        return await _authoringQueries.GetAllAsync();
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<TreasureHuntDto>> GetById(Guid id)
    {
        return await _authoringQueries.GetByIdAsync(id);
    }

    [HttpGet("{id:guid}/location-challenges/{challengeId:guid}")]
    public async Task<ActionResult<HuntLocationChallengeDto>> GetLocationChallenge(Guid id, Guid challengeId)
    {
        return await _authoringQueries.GetLocationChallengeAsync(id, challengeId);
    }

    [HttpPost]
    public async Task<ActionResult<TreasureHuntDto>> Create(TreasureHuntInputDto dto)
    {
        return await _authoringService.CreateAsync(dto);
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult> Update(Guid id, TreasureHuntInputDto dto)
    {
        await _authoringService.UpdateAsync(id, dto);
        return NoContent();
    }
}
