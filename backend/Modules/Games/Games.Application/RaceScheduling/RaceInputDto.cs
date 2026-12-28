namespace Games.Application.RaceScheduling;

public sealed record RaceInputDto(Guid HuntId, string Name, DateTime StartsAt, int DurationInMinutes, int MaxTeams);
