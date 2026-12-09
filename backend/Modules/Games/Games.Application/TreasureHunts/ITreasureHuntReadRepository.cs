using Games.Application.TreasureHuntAuthoring;
using Games.Application.TreasureHuntBrowsing;

namespace Games.Application.TreasureHunts;

public interface ITreasureHuntReadRepository
{
    Task<List<TreasureHuntSummaryDto>> GetAllAsync();
    Task<TreasureHuntDto?> GetByIdAsync(Guid id);
    Task<HuntLocationChallengeDto?> GetLocationChallengeAsync(Guid huntId, Guid challengeId);
    Task<List<PublishedTreasureHuntDto>> GetPublishedAsync(Guid userId);
    Task<TreasureHuntOverviewDto?> GetOverviewAsync(Guid huntId, Guid userId);
}
