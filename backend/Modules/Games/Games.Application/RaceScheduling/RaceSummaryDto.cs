using Games.Domain.HuntRaces;

namespace Games.Application.RaceScheduling;

public sealed record RaceSummaryDto(
    Guid Id,
    Guid HuntId,
    string HuntName,
    string Name,
    DateTime StartsAt,
    int DurationInMinutes,
    int MaxTeams,
    RaceStatus Status);
