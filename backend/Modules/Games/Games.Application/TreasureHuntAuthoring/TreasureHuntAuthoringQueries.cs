using Games.Application.TreasureHunts;
using Shared.Domain.Exceptions;

namespace Games.Application.TreasureHuntAuthoring;

public sealed class TreasureHuntAuthoringQueries
{
    private readonly ITreasureHuntReadRepository _huntReadRepository;

    public TreasureHuntAuthoringQueries(ITreasureHuntReadRepository huntReadRepository)
    {
        _huntReadRepository = huntReadRepository;
    }

    public Task<List<TreasureHuntSummaryDto>> GetAllAsync()
    {
        return _huntReadRepository.GetAllAsync();
    }

    public async Task<TreasureHuntDto> GetByIdAsync(Guid huntId)
    {
        var hunt = await _huntReadRepository.GetByIdAsync(huntId);
        if (hunt is null)
        {
            throw new NotFoundException("The treasure hunt no longer exists.");
        }

        return hunt;
    }

    public async Task<HuntLocationChallengeDto> GetLocationChallengeAsync(Guid huntId, Guid challengeId)
    {
        var challenge = await _huntReadRepository.GetLocationChallengeAsync(huntId, challengeId);
        if (challenge is null)
        {
            throw new NotFoundException("The location challenge of the treasure hunt no longer exists.");
        }

        return challenge;
    }
}
