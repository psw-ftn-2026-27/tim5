namespace Games.Application.RacePlaying;

// A team's progress along the hunt's steps, without its position.
public sealed record TeamProgressDto(Guid TeamId, string TeamName, int SolvedStepCount, bool HasArrived, bool IsOwnTeam);
