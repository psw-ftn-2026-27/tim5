using Payment.Domain.Products;
using Shared.Tests;

namespace Games.Tests.Integration.Seeds;

// Payment's products for paid treasure hunts. A free hunt is never listed in Payment.
internal static class HuntProductSeed
{
    public static readonly Product PublishedCityCenterHuntFor300 = new(
        TreasureHuntSeed.PublishedCityCenterHunt.Id,
        TreasureHuntSeed.PublishedCityCenterHunt.Name,
        WellKnownUsers.Administrator,
        new Price(300),
        new DateOnly(2026, 11, 20));

    public static Product[] All => [PublishedCityCenterHuntFor300];
}
