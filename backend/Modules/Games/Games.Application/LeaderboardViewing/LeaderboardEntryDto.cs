namespace Games.Application.LeaderboardViewing;

// One completed attempt on a hunt's leaderboard. The username comes from Identity, so the read repository leaves it
// empty and LeaderboardViewingQueries fills it in; it stays empty for a user Identity no longer knows.
public sealed record LeaderboardEntryDto(Guid UserId, string? Username, double DurationInMinutes, DateTime CompletedAt);
