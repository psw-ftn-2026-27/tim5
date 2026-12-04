using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Notifications.Application;
using Notifications.Infrastructure.Persistence;
using Notifications.Tests.Integration.Seeds;
using Shared.Tests;
using Xunit;

namespace Notifications.Tests.Integration;

public sealed class NotificationsApiFactory : ExplorerApiFactory
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        base.ConfigureWebHost(builder);
        builder.ConfigureTestServices(services =>
        {
            services.AddSingleton<NotifiedRecipients>();
            services.AddScoped<IRecipientNotifier, RecordingRecipientNotifier>();
        });
    }
}

[CollectionDefinition("Integration")]
public sealed class IntegrationCollection : ICollectionFixture<NotificationsApiFactory>;

[Collection("Integration")]
public abstract class BaseIntegrationTest
{
    protected static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() }
    };

    protected readonly NotificationsApiFactory Factory;

    protected BaseIntegrationTest(NotificationsApiFactory factory)
    {
        Factory = factory;
        Factory.Reseed<NotificationsDbContext>(NotificationsSeed.All);
        Factory.Services.GetRequiredService<NotifiedRecipients>().Ids.Clear();
    }
}
