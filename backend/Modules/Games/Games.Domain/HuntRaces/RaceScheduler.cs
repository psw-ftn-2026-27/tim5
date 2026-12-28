using Games.Domain.SocialChallenges;
using Games.Domain.TreasureHunts;
using Shared.Domain.Exceptions;

namespace Games.Domain.HuntRaces;

public static class RaceScheduler
{
    public static HuntRace Schedule(
        TreasureHunt hunt,
        IReadOnlyList<HuntRace> racesOfHunt,
        string name,
        RaceSchedule schedule,
        int maxTeams,
        DateTime now)
    {
        if (hunt.Status != ChallengeStatus.Published)
        {
            throw new DomainException("A race can be scheduled only on a published treasure hunt.");
        }
        if (schedule.StartsAt <= now)
        {
            throw new DomainException("A race must start in the future.");
        }
        EnsureNoOverlap(racesOfHunt, schedule);

        return new HuntRace(hunt.Id, name, schedule, maxTeams);
    }

    // The race itself is among the races of its hunt, so it is left out of the overlap check.
    public static void Reschedule(
        HuntRace race,
        IReadOnlyList<HuntRace> racesOfHunt,
        string name,
        RaceSchedule schedule,
        int maxTeams,
        DateTime now)
    {
        EnsureNoOverlap(racesOfHunt.Where(other => other.Id != race.Id), schedule);

        race.Change(name, schedule, maxTeams, now);
    }

    // A cancelled race no longer takes up its time, so only scheduled and running races count.
    private static void EnsureNoOverlap(IEnumerable<HuntRace> races, RaceSchedule schedule)
    {
        if (races.Any(other =>
                (other.Status == RaceStatus.Scheduled || other.Status == RaceStatus.Running)
                && other.Schedule.Overlaps(schedule)))
        {
            throw new DomainException("The race overlaps another race of the same treasure hunt.");
        }
    }
}
