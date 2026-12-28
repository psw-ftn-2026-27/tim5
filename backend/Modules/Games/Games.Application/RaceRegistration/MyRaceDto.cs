using Games.Domain.HuntRaces;

namespace Games.Application.RaceRegistration;

public sealed record MyRaceDto(
    Guid Id,
    string HuntName,
    string Name,
    DateTime StartsAt,
    RaceStatus Status);
