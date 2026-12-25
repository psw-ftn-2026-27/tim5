using Shared.Tests;
using Xunit;

namespace Host.Tests.Integration;

public sealed class HostApiFactory : ExplorerApiFactory;

[CollectionDefinition("Integration")]
public sealed class IntegrationCollection : ICollectionFixture<HostApiFactory>;

[Collection("Integration")]
public abstract class BaseIntegrationTest
{
    protected readonly HostApiFactory Factory;

    protected BaseIntegrationTest(HostApiFactory factory)
    {
        Factory = factory;
    }
}
