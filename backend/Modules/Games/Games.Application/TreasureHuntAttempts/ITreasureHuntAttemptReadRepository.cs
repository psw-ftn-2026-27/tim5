using Games.Application.TreasureHuntPlaying;

namespace Games.Application.TreasureHuntAttempts;

public interface ITreasureHuntAttemptReadRepository
{
    Task<HuntAttemptDto?> GetStartedAsync(Guid huntId, Guid userId);
}
