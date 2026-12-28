using Games.Domain.PlayerProgresses;

namespace Games.Application.PlayerProgresses;

public interface IPlayerProgressRepository
{
    Task<PlayerProgress?> GetByUserAsync(Guid userId);
    Task<PlayerProgress?> GetByGoalAsync(Guid goalId);
    Task<List<PlayerProgress>> GetByUsersAsync(List<Guid> userIds);
    void Add(PlayerProgress progress);
}
