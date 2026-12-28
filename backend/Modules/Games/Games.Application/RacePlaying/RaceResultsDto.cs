namespace Games.Application.RacePlaying;

// The teams in the order of their places. FastestStep is empty when no team solved a step.
public sealed record RaceResultsDto(
    Guid RaceId,
    string RaceName,
    string HuntName,
    List<TeamResultDto> Teams,
    FastestStepDto? FastestStep);
