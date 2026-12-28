namespace Games.Application.RaceRegistration;

// Only the race's ID, so the client knows which race's page to open.
public sealed record JoinedRaceDto(Guid RaceId);
