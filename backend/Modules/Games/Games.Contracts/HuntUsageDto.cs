namespace Games.Contracts;

// One user who started a hunt, alone or with a team in a race, and whether they completed it.
public sealed record HuntUsageDto(Guid HuntId, Guid UserId, bool Completed);
