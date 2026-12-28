using System.Text.Json;
using System.Text.Json.Serialization;
using Exploration.Infrastructure.Persistence;
using Exploration.Tests.Integration.Seeds;
using Games.Infrastructure.Persistence;
using Games.Tests.Integration.Seeds;
using Identity.Infrastructure;
using Identity.Tests.Integration.Seeds;
using Notifications.Infrastructure.Persistence;
using Payment.Infrastructure.Persistence;
using Shared.Tests;
using Xunit;

namespace Games.Tests.Integration;

public sealed class GamesApiFactory : ExplorerApiFactory;

[CollectionDefinition("Integration")]
public sealed class IntegrationCollection : ICollectionFixture<GamesApiFactory>;

[Collection("Integration")]
public abstract class BaseIntegrationTest
{
    protected static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() }
    };

    protected readonly GamesApiFactory Factory;

    protected BaseIntegrationTest(GamesApiFactory factory)
    {
        Factory = factory;
        Factory.Reseed<GamesDbContext>(GamesSeed.All);
        Factory.Reseed<ExplorationDbContext>(ExplorationSeed.All);
        // Payment holds the seeded paid hunt and its purchases; a product that publishing lists is gone before the next test.
        Factory.Reseed<PaymentDbContext>([.. HuntProductSeed.All, .. HuntPurchaseSeed.All]);
        // Identity holds the usernames shown on a hunt's leaderboard.
        Factory.Reseed<IdentityModuleDbContext>(IdentitySeed.All);
        // Notifications holds the notifications the hunt commands send; none is seeded, so no test sees another's.
        Factory.Reseed<NotificationsDbContext>([]);
        Factory.ReseedJobs(GamesJobSeed.All);
    }
}
