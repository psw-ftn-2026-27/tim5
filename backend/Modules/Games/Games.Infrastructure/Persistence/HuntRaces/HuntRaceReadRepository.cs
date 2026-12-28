using Games.Application.HuntRaces;
using Games.Application.RaceScheduling;
using Microsoft.EntityFrameworkCore;

namespace Games.Infrastructure.Persistence.HuntRaces;

internal sealed class HuntRaceReadRepository : IHuntRaceReadRepository
{
    private readonly GamesDbContext _dbContext;

    public HuntRaceReadRepository(GamesDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<List<RaceSummaryDto>> GetAllAsync()
    {
        return _dbContext.HuntRaces
            .OrderBy(race => race.Schedule.StartsAt)
            .Select(race => new RaceSummaryDto(
                race.Id,
                race.HuntId,
                _dbContext.TreasureHunts
                    .Where(hunt => hunt.Id == race.HuntId)
                    .Select(hunt => hunt.Name)
                    .FirstOrDefault()!,
                race.Name,
                race.Schedule.StartsAt,
                race.Schedule.DurationInMinutes,
                race.MaxTeams,
                race.Status))
            .ToListAsync();
    }

    public Task<RaceDto?> GetByIdAsync(Guid id)
    {
        return _dbContext.HuntRaces
            .Where(race => race.Id == id)
            .Select(race => new RaceDto(
                race.Id,
                race.HuntId,
                race.Name,
                race.Schedule.StartsAt,
                race.Schedule.DurationInMinutes,
                race.MaxTeams,
                race.Status))
            .FirstOrDefaultAsync();
    }
}
