using Games.Application.GoalSetting;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shared.Api;
using Shared.Domain;

namespace Games.Api;

[ApiController]
[Route("api/games/goals")]
[Authorize(Roles = "explorer")]
public sealed class GoalSettingController : ControllerBase
{
    private readonly GoalSettingService _goalService;
    private readonly GoalSettingQueries _goalQueries;

    public GoalSettingController(GoalSettingService goalService, GoalSettingQueries goalQueries)
    {
        _goalService = goalService;
        _goalQueries = goalQueries;
    }

    [HttpGet]
    public async Task<ActionResult<List<GoalDto>>> GetGoals()
    {
        return await _goalQueries.GetGoalsAsync(User.GetUserId());
    }

    [HttpGet("history")]
    public async Task<ActionResult<PageResult<GoalDto>>> GetGoalHistory(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20)
    {
        return await _goalQueries.GetGoalHistoryAsync(User.GetUserId(), page, pageSize);
    }

    [HttpGet("statistics")]
    public async Task<ActionResult<GoalStatisticsDto>> GetGoalStatistics()
    {
        return await _goalQueries.GetGoalStatisticsAsync(User.GetUserId());
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<GoalDto>> GetGoal(Guid id)
    {
        return await _goalQueries.GetGoalAsync(User.GetUserId(), id);
    }

    [HttpPost]
    public async Task<ActionResult> SetGoal(GoalInputDto dto)
    {
        await _goalService.SetGoalAsync(User.GetUserId(), dto);
        return NoContent();
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult> ChangeGoal(Guid id, GoalChangeDto dto)
    {
        await _goalService.ChangeGoalAsync(User.GetUserId(), id, dto);
        return NoContent();
    }

    [HttpDelete("{id:guid}")]
    public async Task<ActionResult> RemoveGoal(Guid id)
    {
        await _goalService.RemoveGoalAsync(User.GetUserId(), id);
        return NoContent();
    }
}
