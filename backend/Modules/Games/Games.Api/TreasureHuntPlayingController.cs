using Games.Application.TreasureHuntPlaying;
using Games.Application.TreasureHunts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shared.Api;

namespace Games.Api;

[ApiController]
[Route("api/games/treasure-hunts")]
[Authorize(Roles = "explorer")]
public sealed class TreasureHuntPlayingController : ControllerBase
{
    private readonly TreasureHuntPlayingService _playingService;
    private readonly TreasureHuntPlayingQueries _playingQueries;

    public TreasureHuntPlayingController(
        TreasureHuntPlayingService playingService,
        TreasureHuntPlayingQueries playingQueries)
    {
        _playingService = playingService;
        _playingQueries = playingQueries;
    }

    [HttpPost("{id:guid}/attempt")]
    public async Task<ActionResult> Start(Guid id)
    {
        await _playingService.StartAsync(User.GetUserId(), id);
        return NoContent();
    }

    [HttpPost("{id:guid}/attempt/abandon")]
    public async Task<ActionResult> Abandon(Guid id)
    {
        await _playingService.AbandonAsync(User.GetUserId(), id);
        return NoContent();
    }

    [HttpPost("{id:guid}/attempt/quiz-answers")]
    public async Task<ActionResult<QuizResultDto>> SubmitQuizAnswers(Guid id, QuizSubmissionDto submission)
    {
        return await _playingService.SubmitQuizAnswersAsync(User.GetUserId(), id, submission);
    }

    [HttpPost("{id:guid}/attempt/location-check")]
    public async Task<ActionResult<HuntLocationCheckResultDto>> CheckHuntLocation(Guid id)
    {
        return await _playingService.CheckHuntLocationAsync(User.GetUserId(), id);
    }

    [HttpGet("{id:guid}/attempt")]
    public async Task<ActionResult<HuntAttemptDto>> GetAttempt(Guid id)
    {
        return await _playingQueries.GetAttemptAsync(User.GetUserId(), id);
    }

    [HttpGet("{id:guid}/treasure")]
    public async Task<ActionResult<TreasureDto>> GetTreasure(Guid id)
    {
        return await _playingQueries.GetTreasureAsync(User.GetUserId(), id);
    }
}
