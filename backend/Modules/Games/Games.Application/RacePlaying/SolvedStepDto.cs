namespace Games.Application.RacePlaying;

public sealed record SolvedStepDto(int StepNumber, Guid UserId, DateTime SolvedAt);
