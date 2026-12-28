using Games.Application.DeadlineTracking;
using Games.Application.GoalSetting;
using Games.Application.PlayerProgresses;
using Games.Application.ProgressViewing;
using Games.Domain.PlayerProgresses;
using Microsoft.EntityFrameworkCore;
using Shared.Domain;

namespace Games.Infrastructure.Persistence.PlayerProgresses;

internal sealed class PlayerProgressReadRepository : IPlayerProgressReadRepository
{
    private readonly GamesDbContext _dbContext;

    public PlayerProgressReadRepository(GamesDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    // A player without progress has no gains, so the page is empty.
    public async Task<PageResult<XpGainDto>> GetXpHistoryAsync(Guid userId, int page, int pageSize)
    {
        var xpGains = _dbContext.PlayerProgresses
            .Where(progress => progress.UserId == userId)
            .SelectMany(progress => progress.XpGains);

        var totalCount = await xpGains.CountAsync();
        var items = await xpGains
            .OrderByDescending(gain => gain.EarnedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(gain => new XpGainDto(gain.Source, gain.SourceId, gain.Xp, gain.EarnedAt))
            .ToListAsync();

        return new PageResult<XpGainDto>(items, totalCount);
    }

    // Soonest deadline first. A player without progress has no goals.
    public Task<List<GoalDto>> GetActiveGoalsAsync(Guid userId)
    {
        return GoalsOf(userId)
            .Where(goal => goal.Status == GoalStatus.Active)
            .OrderBy(goal => goal.Deadline)
            .Select(goal => new GoalDto(
                goal.Id,
                goal.Type,
                goal.TargetValue,
                goal.Progress,
                goal.Deadline,
                goal.SetAt,
                goal.Status,
                goal.FulfilledAt,
                goal.ExpiredAt))
            .ToListAsync();
    }

    // Fulfilled and expired goals, the most recently finished first.
    public async Task<PageResult<GoalDto>> GetGoalHistoryAsync(Guid userId, int page, int pageSize)
    {
        var finishedGoals = GoalsOf(userId).Where(goal => goal.Status != GoalStatus.Active);

        var totalCount = await finishedGoals.CountAsync();
        var items = await finishedGoals
            .OrderByDescending(goal => goal.FulfilledAt ?? goal.ExpiredAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(goal => new GoalDto(
                goal.Id,
                goal.Type,
                goal.TargetValue,
                goal.Progress,
                goal.Deadline,
                goal.SetAt,
                goal.Status,
                goal.FulfilledAt,
                goal.ExpiredAt))
            .ToListAsync();

        return new PageResult<GoalDto>(items, totalCount);
    }

    public Task<GoalDto?> GetGoalAsync(Guid userId, Guid goalId)
    {
        return GoalsOf(userId)
            .Where(goal => goal.Id == goalId)
            .Select(goal => new GoalDto(
                goal.Id,
                goal.Type,
                goal.TargetValue,
                goal.Progress,
                goal.Deadline,
                goal.SetAt,
                goal.Status,
                goal.FulfilledAt,
                goal.ExpiredAt))
            .FirstOrDefaultAsync();
    }

    // An active goal whose deadline has passed waits only for its expiry job, so it is left out.
    public Task<List<GoalDeadlineDto>> GetActiveGoalDeadlinesAsync(Guid userId, DateTime now)
    {
        return GoalsOf(userId)
            .Where(goal => goal.Status == GoalStatus.Active && goal.Deadline > now)
            .Select(goal => new GoalDeadlineDto(
                goal.Id,
                goal.Type,
                goal.TargetValue,
                goal.Progress,
                goal.SetAt,
                goal.Deadline))
            .ToListAsync();
    }

    private IQueryable<Goal> GoalsOf(Guid userId)
    {
        return _dbContext.PlayerProgresses
            .Where(progress => progress.UserId == userId)
            .SelectMany(progress => progress.Goals);
    }
}
