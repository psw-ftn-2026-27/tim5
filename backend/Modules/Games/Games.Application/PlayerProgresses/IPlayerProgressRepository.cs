using Games.Domain.PlayerProgresses;

namespace Games.Application.PlayerProgresses;

public interface IPlayerProgressRepository
{
    Task<PlayerProgress?> GetByUserAsync(Guid userId);
    Task<PlayerProgress?> GetByGoalAsync(Guid goalId);
    void Add(PlayerProgress progress);
}
