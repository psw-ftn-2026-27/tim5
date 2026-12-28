namespace Games.Domain.TeamRuns;

// StepNumber 1 is the hunt's quiz; step n + 1 is the location challenge with order number n.
public sealed record SolvedStep
{
    public int StepNumber { get; private init; }
    public Guid UserId { get; private init; }
    public DateTime SolvedAt { get; private init; }

    private SolvedStep() { }

    public SolvedStep(int stepNumber, Guid userId, DateTime solvedAt)
    {
        StepNumber = stepNumber;
        UserId = userId;
        SolvedAt = solvedAt;
    }
}
