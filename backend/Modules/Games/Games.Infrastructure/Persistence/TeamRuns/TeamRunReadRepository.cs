using Games.Application.Quizzes;
using Games.Application.RacePlaying;
using Games.Application.TeamRuns;
using Games.Application.TreasureHunts;
using Games.Application.UploadedImages;
using Games.Contracts;
using Games.Domain.HuntRaces;
using Microsoft.EntityFrameworkCore;

namespace Games.Infrastructure.Persistence.TeamRuns;

internal sealed class TeamRunReadRepository : ITeamRunReadRepository
{
    private readonly GamesDbContext _dbContext;

    public TeamRunReadRepository(GamesDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    // Null when the player's team has no run in the race. The other teams carry only their progress along the
    // hunt's steps, never a position. The quiz's questions carry only the answer texts, and the active location
    // challenge only the photos of its hidden points, never their locations.
    public async Task<RacePlayDto?> GetPlayAsync(Guid raceId, Guid userId)
    {
        var ownRun = await _dbContext.TeamRuns
            .Where(run => run.RaceId == raceId && run.MemberIds.Contains(userId))
            .Select(run => new { run.Id, run.SolvedChallengeCount, run.AreaRadius, run.DiscoveredPointIds, run.ArrivedAt })
            .FirstOrDefaultAsync();
        if (ownRun is null)
        {
            return null;
        }

        var race = await _dbContext.HuntRaces
            .Where(race => race.Id == raceId)
            .Select(race => new
            {
                race.Name,
                race.HuntId,
                race.Status,
                race.Schedule.StartsAt,
                race.Schedule.DurationInMinutes,
                Teams = race.Teams.Select(team => new { team.Id, team.Name }).ToList()
            })
            .FirstAsync();

        var hunt = await _dbContext.TreasureHunts
            .Where(hunt => hunt.Id == race.HuntId)
            .Select(hunt => new
            {
                hunt.Name,
                ChallengeCount = hunt.LocationChallenges.Count,
                Quiz = new ActiveHuntQuizDto(
                    hunt.Quiz!.Name,
                    hunt.Quiz.Instructions,
                    new LocationDto(hunt.Quiz.Location.Latitude, hunt.Quiz.Location.Longitude),
                    hunt.Quiz.Questions
                        .Select(question => new HuntQuizQuestionDto(
                            question.Text,
                            question.Answers.Select(answer => answer.Text).ToList()))
                        .ToList()),
                LocationChallenge = hunt.LocationChallenges
                    .Where(challenge => challenge.OrderNumber == ownRun.SolvedChallengeCount)
                    .Select(challenge => new ActiveHuntLocationChallengeDto(
                        challenge.Name,
                        challenge.OrderNumber,
                        hunt.LocationChallenges.Count,
                        new LocationDto(challenge.StartLocation.Latitude, challenge.StartLocation.Longitude),
                        ownRun.AreaRadius ?? 0,
                        challenge.HiddenPoints
                            .Select(point => new HuntHiddenPointPhotoDto(
                                ImageAddress.For(point.ImageId),
                                ownRun.DiscoveredPointIds.Contains(point.Id)))
                            .ToList()))
                    .FirstOrDefault()
            })
            .FirstAsync();

        var runs = await _dbContext.TeamRuns
            .Where(run => run.RaceId == raceId)
            .Select(run => new { run.Id, run.TeamId, StepCount = run.Steps.Count, run.ArrivedAt })
            .ToListAsync();

        var teams = runs
            .Select(run => new TeamProgressDto(
                run.TeamId,
                race.Teams.First(team => team.Id == run.TeamId).Name,
                run.StepCount,
                run.ArrivedAt is not null,
                run.Id == ownRun.Id))
            .OrderBy(team => team.TeamName)
            .ToList();
        // The teams that reached the treasure are placed by their arrival, as RaceFinisher ranks them.
        int? place = ownRun.ArrivedAt is null
            ? null
            : runs.Count(run => run.ArrivedAt < ownRun.ArrivedAt) + 1;
        var isPlaying = race.Status == RaceStatus.Running && ownRun.ArrivedAt is null;

        return new RacePlayDto(
            raceId,
            race.Name,
            hunt.Name,
            race.Status,
            race.StartsAt,
            race.DurationInMinutes,
            hunt.ChallengeCount + 1,
            teams,
            isPlaying && ownRun.SolvedChallengeCount == 0 ? hunt.Quiz : null,
            isPlaying ? hunt.LocationChallenge : null,
            ownRun.ArrivedAt,
            place);
    }

    // Null unless the race has finished and the player was a member of one of its teams.
    public async Task<RaceRunsDto?> GetFinishedRunsAsync(Guid raceId, Guid userId)
    {
        var race = await _dbContext.HuntRaces
            .Where(race => race.Id == raceId && race.Status == RaceStatus.Finished)
            .Where(race => _dbContext.TeamRuns.Any(run => run.RaceId == race.Id && run.MemberIds.Contains(userId)))
            .Join(
                _dbContext.TreasureHunts,
                race => race.HuntId,
                hunt => hunt.Id,
                (race, hunt) => new
                {
                    race.Name,
                    HuntName = hunt.Name,
                    race.Schedule.StartsAt,
                    Teams = race.Teams.Select(team => new { team.Id, team.Name }).ToList()
                })
            .FirstOrDefaultAsync();
        if (race is null)
        {
            return null;
        }

        var runs = await _dbContext.TeamRuns
            .Where(run => run.RaceId == raceId)
            .Select(run => new
            {
                run.TeamId,
                Place = run.Place!.Value,
                run.ArrivedAt,
                run.MemberIds,
                Steps = run.Steps
                    .Select(step => new SolvedStepDto(step.StepNumber, step.UserId, step.SolvedAt))
                    .ToList()
            })
            .ToListAsync();

        var teams = runs
            .Select(run => new TeamRunDto(
                run.TeamId,
                race.Teams.First(team => team.Id == run.TeamId).Name,
                run.Place,
                run.ArrivedAt,
                run.MemberIds.ToList(),
                run.Steps))
            .ToList();
        return new RaceRunsDto(race.Name, race.HuntName, race.StartsAt, teams);
    }

    // A team's run exists from the start of the race, so every member started the hunt; the hunt is
    // completed for every member only when the team reached the treasure, whether or not the race finished.
    public async Task<List<HuntUsageDto>> GetUsageAsync(IReadOnlyCollection<Guid> huntIds)
    {
        var runs = await _dbContext.TeamRuns
            .Where(run => huntIds.Contains(run.HuntId))
            .Select(run => new { run.HuntId, run.MemberIds, ReachedTheTreasure = run.ArrivedAt != null })
            .ToListAsync();

        return runs
            .SelectMany(run => run.MemberIds.Select(memberId => new HuntUsageDto(run.HuntId, memberId, run.ReachedTheTreasure)))
            .ToList();
    }
}
