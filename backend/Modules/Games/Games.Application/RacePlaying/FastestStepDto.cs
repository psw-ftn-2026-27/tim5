namespace Games.Application.RacePlaying;

// StepNumber 1 is the quiz; step n + 1 is the location challenge with order number n.
public sealed record FastestStepDto(Guid TeamId, string TeamName, Guid UserId, string? Username, int StepNumber, double DurationInMinutes);
