namespace Games.Domain.TeamRuns;

// Not stored. A step's duration runs from the team's previous solved step, or from the race's start for the first one.
public sealed record FastestStep(Guid TeamId, Guid UserId, int StepNumber, TimeSpan Duration);
