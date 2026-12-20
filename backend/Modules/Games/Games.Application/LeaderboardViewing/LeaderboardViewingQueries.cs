using Games.Application.TreasureHuntAttempts;
using Identity.Contracts;
using Shared.Domain;
using Shared.Domain.Exceptions;

namespace Games.Application.LeaderboardViewing;

public sealed class LeaderboardViewingQueries
{
    private readonly ITreasureHuntAttemptReadRepository _attemptReadRepository;
    private readonly IIdentityApi _identityApi;

    public LeaderboardViewingQueries(ITreasureHuntAttemptReadRepository attemptReadRepository, IIdentityApi identityApi)
    {
        _attemptReadRepository = attemptReadRepository;
        _identityApi = identityApi;
    }

    // The leaderboard of a hunt in any state, so an archived hunt's leaderboard stays reachable from its badges.
    public async Task<LeaderboardDto> GetLeaderboardAsync(Guid huntId, int page, int pageSize)
    {
        page = Math.Max(page, 1);
        pageSize = Math.Clamp(pageSize, 1, 100);

        var leaderboard = await _attemptReadRepository.GetLeaderboardAsync(huntId, page, pageSize);
        if (leaderboard is null)
        {
            throw new NotFoundException("The treasure hunt no longer exists.");
        }

        var userIds = leaderboard.Entries.Items.Select(entry => entry.UserId).Distinct().ToList();
        var users = await _identityApi.GetByIdsAsync(userIds);
        var usernamesById = users.ToDictionary(user => user.UserId, user => user.Username);

        var items = leaderboard.Entries.Items
            .Select(entry => entry with { Username = usernamesById.GetValueOrDefault(entry.UserId) })
            .ToList();
        return new LeaderboardDto(leaderboard.HuntName, new PageResult<LeaderboardEntryDto>(items, leaderboard.Entries.TotalCount));
    }
}
