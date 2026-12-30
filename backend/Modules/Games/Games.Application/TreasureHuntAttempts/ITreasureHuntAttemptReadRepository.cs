using Games.Application.DeadlineTracking;
using Games.Application.LeaderboardViewing;
using Games.Application.ProgressViewing;
using Games.Application.TreasureHuntPlaying;
using Games.Contracts;

namespace Games.Application.TreasureHuntAttempts;

public interface ITreasureHuntAttemptReadRepository
{
    Task<HuntAttemptDto?> GetStartedAsync(Guid huntId, Guid userId);
    Task<TreasureDto?> GetTreasureAsync(Guid huntId, Guid userId);
    Task<LeaderboardDto?> GetLeaderboardAsync(Guid huntId, int page, int pageSize);
    Task<List<BadgeDto>> GetBadgesAsync(Guid userId);
    Task<List<HuntAttemptDeadlineDto>> GetStartedAttemptDeadlinesAsync(Guid userId, DateTime now);
    Task<List<HuntUsageDto>> GetUsageAsync(IReadOnlyCollection<Guid> huntIds);
}
