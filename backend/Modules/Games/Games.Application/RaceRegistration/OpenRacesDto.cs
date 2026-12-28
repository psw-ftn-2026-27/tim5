using Games.Application.Quizzes;

namespace Games.Application.RaceRegistration;

// Position is null when the player has not set one yet; the list is then empty, because no distance can be computed.
public sealed record OpenRacesDto(
    LocationDto? Position,
    List<OpenRaceSummaryDto> Races);
