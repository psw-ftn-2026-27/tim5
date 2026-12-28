using Exploration.Contracts;
using Games.Application.HuntRaces;
using Games.Application.Quizzes;
using Games.Domain.Quizzes;
using Identity.Contracts;
using Shared.Domain.Exceptions;

namespace Games.Application.RaceRegistration;

public sealed class RaceRegistrationQueries
{
    private readonly IHuntRaceReadRepository _raceReadRepository;
    private readonly IIdentityApi _identityApi;
    private readonly IExplorationApi _explorationApi;

    public RaceRegistrationQueries(
        IHuntRaceReadRepository raceReadRepository,
        IIdentityApi identityApi,
        IExplorationApi explorationApi)
    {
        _raceReadRepository = raceReadRepository;
        _identityApi = identityApi;
        _explorationApi = explorationApi;
    }

    // The distance comes from the domain's Location, so the read side does not repeat the formula in SQL.
    public async Task<OpenRacesDto> SearchRacesAsync(Guid userId, RaceSearchDto search)
    {
        var position = await _explorationApi.GetCurrentPositionAsync(userId);
        if (position is null)
        {
            return new OpenRacesDto(null, []);
        }

        var userLocation = new Location(position.Latitude, position.Longitude);
        var races = await _raceReadRepository.GetJoinableAsync(userId, search.StartsFrom, search.StartsTo);

        var nearby = races
            .Select(race => ToOpenRace(race, userLocation))
            .Where(race => race.DistanceInMeters <= search.MaxDistanceInMeters);
        var sorted = search.SortBy == RaceSortOrder.Distance
            ? nearby.OrderBy(race => race.DistanceInMeters)
            : nearby.OrderBy(race => race.StartsAt);
        return new OpenRacesDto(new LocationDto(position.Latitude, position.Longitude), sorted.ToList());
    }

    // A race in any status, so the page stays reachable once the race runs.
    public async Task<OpenRaceDto> GetOpenRaceAsync(Guid userId, Guid raceId)
    {
        var race = await _raceReadRepository.GetOpenAsync(raceId, userId);
        if (race is null)
        {
            throw new NotFoundException("The race no longer exists.");
        }

        var userIds = race.Teams.SelectMany(team => team.Members).Select(member => member.UserId).Distinct().ToList();
        var users = await _identityApi.GetByIdsAsync(userIds);
        var usernamesById = users.ToDictionary(user => user.UserId, user => user.Username);

        var teams = race.Teams
            .Select(team => team with
            {
                Members = team.Members
                    .Select(member => member with { Username = usernamesById.GetValueOrDefault(member.UserId) })
                    .ToList()
            })
            .ToList();
        return race with { Teams = teams };
    }

    // Scheduled, running and finished races of the player's teams, the latest start first.
    public Task<List<MyRaceDto>> GetMyRacesAsync(Guid userId)
    {
        return _raceReadRepository.GetMineAsync(userId);
    }

    private static OpenRaceSummaryDto ToOpenRace(JoinableRaceDto race, Location userLocation)
    {
        var startLocation = new Location(race.StartLocation.Latitude, race.StartLocation.Longitude);

        return new OpenRaceSummaryDto(
            race.Id,
            race.HuntName,
            race.Name,
            race.StartsAt,
            race.DurationInMinutes,
            race.MaxTeams,
            userLocation.DistanceTo(startLocation));
    }
}
