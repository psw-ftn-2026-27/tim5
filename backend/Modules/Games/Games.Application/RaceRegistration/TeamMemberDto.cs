namespace Games.Application.RaceRegistration;

// The username comes from Identity, so the read repository leaves it empty and RaceRegistrationQueries fills it in;
// it stays empty for a user Identity no longer knows.
public sealed record TeamMemberDto(Guid UserId, string? Username, DateTime JoinedAt);
