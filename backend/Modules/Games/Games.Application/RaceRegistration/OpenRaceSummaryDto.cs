namespace Games.Application.RaceRegistration;

public sealed record OpenRaceSummaryDto(
    Guid Id,
    string HuntName,
    string Name,
    DateTime StartsAt,
    int DurationInMinutes,
    int MaxTeams,
    double DistanceInMeters);
