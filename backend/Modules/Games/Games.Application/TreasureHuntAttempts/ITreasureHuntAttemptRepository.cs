using Games.Domain.TreasureHuntAttempts;

namespace Games.Application.TreasureHuntAttempts;

public interface ITreasureHuntAttemptRepository
{
    Task<TreasureHuntAttempt?> GetByIdAsync(Guid id);
    Task<TreasureHuntAttempt?> GetByIdAndUserAsync(Guid id, Guid userId);
    Task<List<TreasureHuntAttempt>> GetByHuntAndUserAsync(Guid huntId, Guid userId);
    Task<TreasureHuntAttempt?> GetStartedAsync(Guid huntId, Guid userId);
    Task<List<TreasureHuntAttempt>> GetByHuntAsync(Guid huntId);
    Task<List<TreasureHuntAttempt>> GetCompletedByOtherPlayersAsync(Guid huntId, Guid userId);
    void Add(TreasureHuntAttempt attempt);
}
