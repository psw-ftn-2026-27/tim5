using Games.Domain.PlayerProgresses;

namespace Games.Application.PlayerProgresses;

public interface IPlayerProgressRepository
{
    Task<PlayerProgress?> GetByUserAsync(Guid userId);
    void Add(PlayerProgress progress);
}
