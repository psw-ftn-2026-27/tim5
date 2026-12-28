using Games.Application.TreasureHunts;
using Games.Domain.HuntRaces;

namespace Games.Application.RacePlaying;

// The player's team's active step is set only while the race runs and the team has not reached the treasure:
// then exactly one of Quiz and LocationChallenge is set. StepCount is the quiz and the hunt's location challenges.
// Place is the team's place among the teams that have reached the treasure, empty until it reaches it.
public sealed record RacePlayDto(
    Guid RaceId,
    string RaceName,
    string HuntName,
    RaceStatus Status,
    DateTime StartsAt,
    int DurationInMinutes,
    int StepCount,
    List<TeamProgressDto> Teams,
    ActiveHuntQuizDto? Quiz,
    ActiveHuntLocationChallengeDto? LocationChallenge,
    DateTime? ArrivedAt,
    int? Place);
