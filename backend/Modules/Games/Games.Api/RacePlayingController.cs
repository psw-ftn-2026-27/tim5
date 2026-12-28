using Games.Application.RacePlaying;
using Games.Application.TreasureHunts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shared.Api;

namespace Games.Api;

// Shares the explorer's race pages' prefix with RaceRegistrationController.
[ApiController]
[Route("api/games/open-races")]
[Authorize(Roles = "explorer")]
public sealed class RacePlayingController : ControllerBase
{
    private readonly RacePlayingService _playingService;
    private readonly RacePlayingQueries _playingQueries;

    public RacePlayingController(RacePlayingService playingService, RacePlayingQueries playingQueries)
    {
        _playingService = playingService;
        _playingQueries = playingQueries;
    }

    [HttpGet("{id:guid}/play")]
    public async Task<ActionResult<RacePlayDto>> GetRacePlay(Guid id)
    {
        return await _playingQueries.GetRacePlayAsync(User.GetUserId(), id);
    }

    [HttpPost("{id:guid}/play/quiz-answers")]
    public async Task<ActionResult<QuizResultDto>> SubmitRaceQuiz(Guid id, QuizSubmissionDto submission)
    {
        return await _playingService.SubmitRaceQuizAsync(User.GetUserId(), id, submission);
    }

    [HttpPost("{id:guid}/play/location-check")]
    public async Task<ActionResult> CheckRaceLocation(Guid id)
    {
        await _playingService.CheckRaceLocationAsync(User.GetUserId(), id);
        return NoContent();
    }

    [HttpGet("{id:guid}/results")]
    public async Task<ActionResult<RaceResultsDto>> GetRaceResults(Guid id)
    {
        return await _playingQueries.GetRaceResultsAsync(User.GetUserId(), id);
    }
}
