using Games.Domain.HuntRaces;

namespace Games.Application.RaceRegistration;

public sealed record OpenRaceDto(
    Guid Id,
    string HuntName,
    string Name,
    DateTime StartsAt,
    int DurationInMinutes,
    int MaxTeams,
    RaceStatus Status,
    List<RaceTeamDto> Teams);
