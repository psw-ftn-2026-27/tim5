namespace Games.Domain.PlayerProgresses;

// A fulfilled or expired goal no longer changes.
public enum GoalStatus
{
    Active,
    Fulfilled,
    Expired
}
