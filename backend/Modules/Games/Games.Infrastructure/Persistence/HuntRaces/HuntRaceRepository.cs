using Games.Application.HuntRaces;
using Games.Domain.HuntRaces;
using Microsoft.EntityFrameworkCore;

namespace Games.Infrastructure.Persistence.HuntRaces;

internal sealed class HuntRaceRepository : IHuntRaceRepository
{
    private readonly GamesDbContext _dbContext;

    public HuntRaceRepository(GamesDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<HuntRace?> GetByIdAsync(Guid id)
    {
        return _dbContext.HuntRaces.FirstOrDefaultAsync(race => race.Id == id);
    }

    public Task<HuntRace?> GetByTeamCodeAsync(string code)
    {
        return _dbContext.HuntRaces.FirstOrDefaultAsync(race => race.Teams.Any(team => team.Code == code));
    }

    public Task<List<HuntRace>> GetByHuntAsync(Guid huntId)
    {
        return _dbContext.HuntRaces
            .Where(race => race.HuntId == huntId)
            .ToListAsync();
    }

    public void Add(HuntRace race)
    {
        _dbContext.HuntRaces.Add(race);
    }
}
