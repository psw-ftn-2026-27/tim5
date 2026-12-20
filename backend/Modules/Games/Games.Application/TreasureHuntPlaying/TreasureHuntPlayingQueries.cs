using Games.Application.TreasureHuntAttempts;
using Shared.Domain.Exceptions;

namespace Games.Application.TreasureHuntPlaying;

public sealed class TreasureHuntPlayingQueries
{
    private readonly ITreasureHuntAttemptReadRepository _attemptReadRepository;

    public TreasureHuntPlayingQueries(ITreasureHuntAttemptReadRepository attemptReadRepository)
    {
        _attemptReadRepository = attemptReadRepository;
    }

    public async Task<HuntAttemptDto> GetAttemptAsync(Guid userId, Guid huntId)
    {
        var attempt = await _attemptReadRepository.GetStartedAsync(huntId, userId);
        if (attempt is null)
        {
            throw new NotFoundException("You have no started attempt of this treasure hunt.");
        }

        return attempt;
    }

    public async Task<TreasureDto> GetTreasureAsync(Guid userId, Guid huntId)
    {
        var treasure = await _attemptReadRepository.GetTreasureAsync(huntId, userId);
        if (treasure is null)
        {
            throw new NotFoundException("You have not completed this treasure hunt.");
        }

        return treasure;
    }
}
