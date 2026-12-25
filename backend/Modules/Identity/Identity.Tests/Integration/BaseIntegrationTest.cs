using Identity.Infrastructure;
using Identity.Tests.Integration.Seeds;
using Microsoft.AspNetCore.Hosting;
using Shared.Tests;
using Xunit;

namespace Identity.Tests.Integration;

public sealed class IdentityApiFactory : ExplorerApiFactory
{
    /// <summary>
    /// Starts the application once more, in the Production environment and with the given
    /// settings, on this factory's database, and stops it again. Starting runs the module
    /// initializers, so this is the action of the Identity initializer's tests; a failing start throws.
    /// </summary>
    public void StartInProduction(Dictionary<string, string?> settings)
    {
        using var production = WithWebHostBuilder(builder =>
        {
            builder.UseEnvironment("Production");
            foreach (var (key, value) in settings)
            {
                builder.UseSetting(key, value);
            }
        });
        _ = production.Services;
    }
}

[CollectionDefinition("Integration")]
public sealed class IntegrationCollection : ICollectionFixture<IdentityApiFactory>;

[Collection("Integration")]
public abstract class BaseIntegrationTest
{
    protected readonly IdentityApiFactory Factory;

    protected BaseIntegrationTest(IdentityApiFactory factory)
    {
        Factory = factory;
        Factory.Reseed<IdentityModuleDbContext>(IdentitySeed.All);
    }
}
