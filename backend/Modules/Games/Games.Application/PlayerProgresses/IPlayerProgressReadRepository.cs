using Games.Application.DeadlineTracking;
using Games.Application.GoalSetting;
using Games.Application.ProgressViewing;
using Shared.Domain;

namespace Games.Application.PlayerProgresses;

public interface IPlayerProgressReadRepository
{
    Task<PageResult<XpGainDto>> GetXpHistoryAsync(Guid userId, int page, int pageSize);
    Task<List<GoalDto>> GetActiveGoalsAsync(Guid userId);
    Task<PageResult<GoalDto>> GetGoalHistoryAsync(Guid userId, int page, int pageSize);
    Task<GoalDto?> GetGoalAsync(Guid userId, Guid goalId);
    Task<List<GoalDeadlineDto>> GetActiveGoalDeadlinesAsync(Guid userId, DateTime now);
}
