using Games.Application.HuntChallengeAuthoring;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Games.Api;

[ApiController]
[Route("api/games/treasure-hunts")]
[Authorize(Roles = "administrator")]
public sealed class HuntChallengeAuthoringController : ControllerBase
{
    private readonly HuntChallengeAuthoringService _challengeService;

    public HuntChallengeAuthoringController(HuntChallengeAuthoringService challengeService)
    {
        _challengeService = challengeService;
    }

    [HttpPost("{id:guid}/quiz")]
    public async Task<ActionResult> AddQuiz(Guid id, HuntQuizInputDto dto)
    {
        await _challengeService.AddQuizAsync(id, dto);
        return NoContent();
    }

    [HttpPut("{id:guid}/quiz")]
    public async Task<ActionResult> ChangeQuiz(Guid id, HuntQuizInputDto dto)
    {
        await _challengeService.ChangeQuizAsync(id, dto);
        return NoContent();
    }

    [HttpDelete("{id:guid}/quiz")]
    public async Task<ActionResult> RemoveQuiz(Guid id)
    {
        await _challengeService.RemoveQuizAsync(id);
        return NoContent();
    }

    [HttpPost("{id:guid}/location-challenges")]
    public async Task<ActionResult> AddLocationChallenge(Guid id, HuntLocationChallengeInputDto dto)
    {
        await _challengeService.AddLocationChallengeAsync(id, dto);
        return NoContent();
    }

    [HttpPut("{id:guid}/location-challenges/{challengeId:guid}")]
    public async Task<ActionResult> ChangeLocationChallenge(Guid id, Guid challengeId, HuntLocationChallengeInputDto dto)
    {
        await _challengeService.ChangeLocationChallengeAsync(id, challengeId, dto);
        return NoContent();
    }

    [HttpPut("{id:guid}/location-challenges/{challengeId:guid}/order")]
    public async Task<ActionResult> MoveLocationChallenge(Guid id, Guid challengeId, HuntLocationChallengeMoveDto dto)
    {
        await _challengeService.MoveLocationChallengeAsync(id, challengeId, dto);
        return NoContent();
    }

    [HttpDelete("{id:guid}/location-challenges/{challengeId:guid}")]
    public async Task<ActionResult> RemoveLocationChallenge(Guid id, Guid challengeId)
    {
        await _challengeService.RemoveLocationChallengeAsync(id, challengeId);
        return NoContent();
    }
}
