using Games.Domain.TreasureHuntAttempts;

namespace Games.Application.TreasureHuntAttempts;

public interface ITreasureHuntAttemptRepository
{
    Task<TreasureHuntAttempt?> GetByIdAsync(Guid id);
    Task<List<TreasureHuntAttempt>> GetByHuntAndUserAsync(Guid huntId, Guid userId);
    Task<TreasureHuntAttempt?> GetStartedAsync(Guid huntId, Guid userId);
    Task<List<TreasureHuntAttempt>> GetStartedByHuntAsync(Guid huntId);
    void Add(TreasureHuntAttempt attempt);
}
