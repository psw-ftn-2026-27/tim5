using Games.Application.Quizzes;

namespace Games.Application.RaceRegistration;

// A scheduled race the player could still enter, before the distance from the player is known.
public sealed record JoinableRaceDto(
    Guid Id,
    string HuntName,
    string Name,
    DateTime StartsAt,
    int DurationInMinutes,
    int MaxTeams,
    LocationDto StartLocation);
