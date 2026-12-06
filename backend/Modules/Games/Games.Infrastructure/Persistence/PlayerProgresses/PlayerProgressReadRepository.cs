using Games.Application.PlayerProgresses;
using Games.Application.ProgressViewing;
using Microsoft.EntityFrameworkCore;
using Shared.Domain;

namespace Games.Infrastructure.Persistence.PlayerProgresses;

internal sealed class PlayerProgressReadRepository : IPlayerProgressReadRepository
{
    private readonly GamesDbContext _dbContext;

    public PlayerProgressReadRepository(GamesDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    // A player without progress has no gains, so the page is empty.
    public async Task<PageResult<XpGainDto>> GetXpHistoryAsync(Guid userId, int page, int pageSize)
    {
        var xpGains = _dbContext.PlayerProgresses
            .Where(progress => progress.UserId == userId)
            .SelectMany(progress => progress.XpGains);

        var totalCount = await xpGains.CountAsync();
        var items = await xpGains
            .OrderByDescending(gain => gain.EarnedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(gain => new XpGainDto(gain.Source, gain.SourceId, gain.Xp, gain.EarnedAt))
            .ToListAsync();

        return new PageResult<XpGainDto>(items, totalCount);
    }
}
