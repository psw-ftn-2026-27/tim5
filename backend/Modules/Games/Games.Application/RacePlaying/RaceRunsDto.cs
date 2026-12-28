namespace Games.Application.RacePlaying;

// What RaceStatistics computes the results from, read without loading the teams' runs.
public sealed record RaceRunsDto(string RaceName, string HuntName, DateTime StartsAt, List<TeamRunDto> Teams);
