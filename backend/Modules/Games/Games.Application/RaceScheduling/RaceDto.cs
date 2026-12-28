using Games.Domain.HuntRaces;

namespace Games.Application.RaceScheduling;

public sealed record RaceDto(
    Guid Id,
    Guid HuntId,
    string Name,
    DateTime StartsAt,
    int DurationInMinutes,
    int MaxTeams,
    RaceStatus Status);
