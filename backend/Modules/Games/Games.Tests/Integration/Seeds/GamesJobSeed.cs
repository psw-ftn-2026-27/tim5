using Games.Application.TreasureHuntPlaying;
using Shared.Domain.Jobs;

namespace Games.Tests.Integration.Seeds;

// The expiry jobs that starting the seeded attempts scheduled, each for the attempt's deadline.
internal static class GamesJobSeed
{
    public static readonly ScheduledJob StartedCityCenterAttemptExpiry = new(
        TreasureHuntAttemptExpiryJobHandler.AttemptExpiryKind,
        TreasureHuntAttemptSeed.PlayerWithAStartedCityCenterAttempt.Id,
        TreasureHuntAttemptSeed.PlayerWithAStartedCityCenterAttempt.ExpiresAt,
        "920001");

    public static readonly ScheduledJob CityCenterAttemptPastItsDeadlineExpiry = new(
        TreasureHuntAttemptExpiryJobHandler.AttemptExpiryKind,
        TreasureHuntAttemptSeed.PlayerWithAStartedCityCenterAttemptPastItsDeadline.Id,
        TreasureHuntAttemptSeed.PlayerWithAStartedCityCenterAttemptPastItsDeadline.ExpiresAt,
        "920002");

    public static ScheduledJob[] All => [StartedCityCenterAttemptExpiry, CityCenterAttemptPastItsDeadlineExpiry];
}
