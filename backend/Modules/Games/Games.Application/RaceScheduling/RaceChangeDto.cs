namespace Games.Application.RaceScheduling;

public sealed record RaceChangeDto(string Name, DateTime StartsAt, int DurationInMinutes, int MaxTeams);
