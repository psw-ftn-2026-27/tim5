namespace Exploration.Domain.TourExecutions;

// From the last activity before the execution was abandoned to the moment it was continued.
public sealed record Pause
{
    public DateTime From { get; private init; }
    public DateTime To { get; private init; }

    private Pause() { }

    public Pause(DateTime from, DateTime to)
    {
        From = from;
        To = to;
    }
}
