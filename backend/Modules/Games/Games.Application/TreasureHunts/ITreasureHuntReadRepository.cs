using Games.Application.RaceScheduling;
using Games.Application.TreasureHuntAuthoring;
using Games.Application.TreasureHuntBrowsing;
using Games.Contracts;

namespace Games.Application.TreasureHunts;

public interface ITreasureHuntReadRepository
{
    Task<List<TreasureHuntSummaryDto>> GetAllAsync();
    Task<TreasureHuntDto?> GetByIdAsync(Guid id);
    Task<HuntLocationChallengeDto?> GetLocationChallengeAsync(Guid huntId, Guid challengeId);
    Task<List<PublishedTreasureHuntDto>> GetPublishedAsync(Guid userId);
    Task<TreasureHuntOverviewDto?> GetOverviewAsync(Guid huntId, Guid userId);
    Task<List<Guid>> GetUnpublishedIdsAsync(IReadOnlyCollection<Guid> huntIds);
    Task<List<HuntStartLocation>> GetStartLocationsAsync(IReadOnlyCollection<Guid> huntIds);
    Task<List<SchedulableHuntDto>> GetSchedulableAsync();
}
