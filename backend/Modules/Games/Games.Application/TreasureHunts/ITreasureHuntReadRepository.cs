using Games.Application.TreasureHuntAuthoring;

namespace Games.Application.TreasureHunts;

public interface ITreasureHuntReadRepository
{
    Task<List<TreasureHuntSummaryDto>> GetAllAsync();
    Task<TreasureHuntDto?> GetByIdAsync(Guid id);
    Task<HuntLocationChallengeDto?> GetLocationChallengeAsync(Guid huntId, Guid challengeId);
}
