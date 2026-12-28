namespace Games.Application.RacePlaying;

// The username is filled from Identity.
public sealed record MemberStepsDto(Guid UserId, string? Username, int SolvedStepCount);
