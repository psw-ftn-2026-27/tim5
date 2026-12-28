using Games.Application.TeamRuns;
using Games.Domain.TeamRuns;
using Microsoft.EntityFrameworkCore;

namespace Games.Infrastructure.Persistence.TeamRuns;

internal sealed class TeamRunRepository : ITeamRunRepository
{
    private readonly GamesDbContext _dbContext;

    public TeamRunRepository(GamesDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<TeamRun?> GetByRaceAndMemberAsync(Guid raceId, Guid userId)
    {
        return _dbContext.TeamRuns.FirstOrDefaultAsync(run => run.RaceId == raceId && run.MemberIds.Contains(userId));
    }

    public Task<List<TeamRun>> GetByRaceAsync(Guid raceId)
    {
        return _dbContext.TeamRuns
            .Where(run => run.RaceId == raceId)
            .ToListAsync();
    }

    public void Add(TeamRun run)
    {
        _dbContext.TeamRuns.Add(run);
    }
}
