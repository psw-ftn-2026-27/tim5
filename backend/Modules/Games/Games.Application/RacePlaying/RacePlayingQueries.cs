using Games.Application.TeamRuns;
using Games.Domain.TeamRuns;
using Identity.Contracts;
using Shared.Domain.Exceptions;

namespace Games.Application.RacePlaying;

public sealed class RacePlayingQueries
{
    private readonly ITeamRunReadRepository _runReadRepository;
    private readonly IIdentityApi _identityApi;

    public RacePlayingQueries(ITeamRunReadRepository runReadRepository, IIdentityApi identityApi)
    {
        _runReadRepository = runReadRepository;
        _identityApi = identityApi;
    }

    // Only for a member of a team that takes part, in any status of the race, so the page stays reachable once it finishes.
    public async Task<RacePlayDto> GetRacePlayAsync(Guid userId, Guid raceId)
    {
        var play = await _runReadRepository.GetPlayAsync(raceId, userId);
        if (play is null)
        {
            throw new NotFoundException("Your team does not take part in this race.");
        }

        return play;
    }

    // Only the race's participants see its results, and only once it has finished. The statistics come from the
    // domain's RaceStatistics, so the read side does not repeat them in SQL.
    public async Task<RaceResultsDto> GetRaceResultsAsync(Guid userId, Guid raceId)
    {
        var race = await _runReadRepository.GetFinishedRunsAsync(raceId, userId);
        if (race is null)
        {
            throw new NotFoundException("You have no results of this race.");
        }

        var teams = race.Teams
            .Select(team => new TeamSteps(
                team.TeamId,
                team.Place,
                team.ArrivedAt,
                team.MemberIds,
                team.Steps.Select(step => new SolvedStep(step.StepNumber, step.UserId, step.SolvedAt)).ToList()))
            .ToList();
        var statistics = RaceStatistics.Compute(race.StartsAt, teams);

        var userIds = race.Teams.SelectMany(team => team.MemberIds).Distinct().ToList();
        var users = await _identityApi.GetByIdsAsync(userIds);
        var usernamesById = users.ToDictionary(user => user.UserId, user => user.Username);
        var teamNamesById = race.Teams.ToDictionary(team => team.TeamId, team => team.TeamName);

        var results = statistics.Teams
            .Select(team => new TeamResultDto(
                team.TeamId,
                teamNamesById[team.TeamId],
                team.Place,
                team.ArrivedAt,
                team.SolvedStepCount,
                team.AverageStepTime?.TotalMinutes,
                team.GapToWinner?.TotalMinutes,
                team.StepsByMember
                    .Select(member => new MemberStepsDto(
                        member.UserId, usernamesById.GetValueOrDefault(member.UserId), member.SolvedStepCount))
                    .ToList()))
            .ToList();
        var fastest = statistics.FastestStep;
        var fastestStep = fastest is null
            ? null
            : new FastestStepDto(
                fastest.TeamId,
                teamNamesById[fastest.TeamId],
                fastest.UserId,
                usernamesById.GetValueOrDefault(fastest.UserId),
                fastest.StepNumber,
                fastest.Duration.TotalMinutes);

        return new RaceResultsDto(raceId, race.RaceName, race.HuntName, results, fastestStep);
    }
}
