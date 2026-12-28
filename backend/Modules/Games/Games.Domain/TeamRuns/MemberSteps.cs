namespace Games.Domain.TeamRuns;

// Not stored: how many of the team's steps one member solved.
public sealed record MemberSteps(Guid UserId, int SolvedStepCount);
