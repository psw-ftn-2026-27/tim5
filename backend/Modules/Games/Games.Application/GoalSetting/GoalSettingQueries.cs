using Games.Application.PlayerProgresses;
using Games.Domain.PlayerProgresses;
using Shared.Domain;
using Shared.Domain.Exceptions;

namespace Games.Application.GoalSetting;

public sealed class GoalSettingQueries
{
    private readonly IPlayerProgressRepository _progressRepository;
    private readonly IPlayerProgressReadRepository _progressReadRepository;

    public GoalSettingQueries(
        IPlayerProgressRepository progressRepository,
        IPlayerProgressReadRepository progressReadRepository)
    {
        _progressRepository = progressRepository;
        _progressReadRepository = progressReadRepository;
    }

    public Task<List<GoalDto>> GetGoalsAsync(Guid userId)
    {
        return _progressReadRepository.GetActiveGoalsAsync(userId);
    }

    public Task<PageResult<GoalDto>> GetGoalHistoryAsync(Guid userId, int page, int pageSize)
    {
        page = Math.Max(page, 1);
        pageSize = Math.Clamp(pageSize, 1, 100);

        return _progressReadRepository.GetGoalHistoryAsync(userId, page, pageSize);
    }

    public async Task<GoalDto> GetGoalAsync(Guid userId, Guid goalId)
    {
        var goal = await _progressReadRepository.GetGoalAsync(userId, goalId);
        if (goal is null)
        {
            throw new NotFoundException("The goal does not exist.");
        }
        return goal;
    }

    // Loads the aggregate because the statistics are derived by the domain rule P11.
    // A player without progress gets a new, unsaved one, which has no goals and so empty statistics.
    public async Task<GoalStatisticsDto> GetGoalStatisticsAsync(Guid userId)
    {
        var progress = await _progressRepository.GetByUserAsync(userId) ?? new PlayerProgress(userId);

        var statistics = progress.GoalStatistics();
        var byType = statistics.ByType
            .Select(type => new GoalTypeStatisticsDto(type.Type, type.FulfilledPercentage))
            .ToList();

        return new GoalStatisticsDto(byType, statistics.AverageFulfillmentHours);
    }
}
