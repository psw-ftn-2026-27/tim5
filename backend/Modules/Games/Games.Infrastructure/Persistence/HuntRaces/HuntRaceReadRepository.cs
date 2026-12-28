using Games.Application.HuntRaces;
using Games.Application.Quizzes;
using Games.Application.RaceRegistration;
using Games.Application.RaceScheduling;
using Games.Domain.HuntRaces;
using Games.Domain.TreasureHuntAttempts;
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

    // The code of a team leaves the database only for the team the player is in.
    public Task<OpenRaceDto?> GetOpenAsync(Guid id, Guid userId)
    {
        return _dbContext.HuntRaces
            .Where(race => race.Id == id)
            .Select(race => new OpenRaceDto(
                race.Id,
                _dbContext.TreasureHunts
                    .Where(hunt => hunt.Id == race.HuntId)
                    .Select(hunt => hunt.Name)
                    .FirstOrDefault()!,
                race.Name,
                race.Schedule.StartsAt,
                race.Schedule.DurationInMinutes,
                race.MaxTeams,
                race.Status,
                race.Teams
                    .OrderBy(team => team.Name)
                    .Select(team => new RaceTeamDto(
                        team.Id,
                        team.Name,
                        team.Members.Any(member => member.UserId == userId) ? team.Code : null,
                        team.CaptainId,
                        team.IsExcluded,
                        team.Members
                            .OrderBy(member => member.JoinedAt)
                            .Select(member => new TeamMemberDto(member.UserId, null, member.JoinedAt))
                            .ToList()))
                    .ToList()))
            .FirstOrDefaultAsync();
    }

    // A race the player could enter is scheduled, on a hunt whose treasure the player has not reached,
    // and has room for a new team or for one more member in a team.
    public Task<List<JoinableRaceDto>> GetJoinableAsync(Guid userId, DateTime startsFrom, DateTime startsTo)
    {
        return _dbContext.HuntRaces
            .Where(race => race.Status == RaceStatus.Scheduled
                && race.Schedule.StartsAt >= startsFrom
                && race.Schedule.StartsAt <= startsTo)
            .Where(race => race.Teams.Count < race.MaxTeams
                || race.Teams.Any(team => team.Members.Count < RaceTeam.MaxMembers))
            .Where(race => !_dbContext.TreasureHuntAttempts.Any(attempt =>
                attempt.HuntId == race.HuntId && attempt.UserId == userId && attempt.Status == AttemptStatus.Completed))
            .Join(
                _dbContext.TreasureHunts.Where(hunt => hunt.Quiz != null),
                race => race.HuntId,
                hunt => hunt.Id,
                (race, hunt) => new JoinableRaceDto(
                    race.Id,
                    hunt.Name,
                    race.Name,
                    race.Schedule.StartsAt,
                    race.Schedule.DurationInMinutes,
                    race.MaxTeams,
                    new LocationDto(hunt.Quiz!.Location.Latitude, hunt.Quiz.Location.Longitude)))
            .ToListAsync();
    }

    // The races of the teams the player is in, so a member can find a race again once it is running.
    public Task<List<MyRaceDto>> GetMineAsync(Guid userId)
    {
        return _dbContext.HuntRaces
            .Where(race => race.Status != RaceStatus.Cancelled
                && race.Teams.Any(team => team.Members.Any(member => member.UserId == userId)))
            .OrderByDescending(race => race.Schedule.StartsAt)
            .Select(race => new MyRaceDto(
                race.Id,
                _dbContext.TreasureHunts
                    .Where(hunt => hunt.Id == race.HuntId)
                    .Select(hunt => hunt.Name)
                    .FirstOrDefault()!,
                race.Name,
                race.Schedule.StartsAt,
                race.Status))
            .ToListAsync();
    }
}
