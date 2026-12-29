using Games.Domain.LocationChallenges;
using Games.Domain.PlayerProgresses;
using Games.Domain.Quizzes;
using Shared.Domain.Exceptions;

namespace Games.Domain.LocationChallengeActivations;

public static class LocationChecker
{
    public const string XpSource = "location challenge";

    private const double DiscoveryDistanceInMeters = 5;

    // Any undiscovered point can be discovered, in any order.
    // When the discovery completes the challenge, the player's progress earns the challenge's XP at the same moment.
    // Returns what that XP changed in the progress; the change is empty while the challenge is not completed.
    public static ProgressChange Check(
        LocationChallenge challenge,
        LocationChallengeActivation activation,
        PlayerProgress progress,
        Location position,
        DateTime now)
    {
        var discoveredPoint = challenge.HiddenPoints.FirstOrDefault(point =>
            !activation.DiscoveredPointIds.Contains(point.Id)
            && position.DistanceTo(point.Location) <= DiscoveryDistanceInMeters);
        if (discoveredPoint is null)
        {
            throw new DomainException("You are not at a hidden location of this challenge.");
        }

        activation.Discover(discoveredPoint.Id, challenge.HiddenPoints.Count, challenge.Xp, now);
        if (activation.Completion is null)
        {
            return ProgressChange.Empty(progress.UserId);
        }

        return progress.EarnXp(XpSource, challenge.Id, activation.Completion.Xp, now);
    }
}
