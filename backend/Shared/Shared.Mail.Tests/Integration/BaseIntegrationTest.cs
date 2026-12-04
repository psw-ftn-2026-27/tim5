using Hangfire;
using Identity.Infrastructure;
using Identity.Tests.Integration.Seeds;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Shared.Mail.Core.MailDelivery;
using Shared.Tests;
using Xunit;

namespace Shared.Mail.Tests.Integration;

public sealed class MailApiFactory : ExplorerApiFactory
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        base.ConfigureWebHost(builder);
        builder.ConfigureTestServices(services =>
        {
            services.AddSingleton<RecordedMails>();
            services.AddScoped<IMailServer, RecordingMailServer>();
        });
    }
}

[CollectionDefinition("Integration")]
public sealed class IntegrationCollection : ICollectionFixture<MailApiFactory>;

[Collection("Integration")]
public abstract class BaseIntegrationTest
{
    protected readonly MailApiFactory Factory;

    protected BaseIntegrationTest(MailApiFactory factory)
    {
        Factory = factory;
        Factory.Reseed<IdentityModuleDbContext>(IdentitySeed.All);
        Factory.Services.GetRequiredService<RecordedMails>().Sent.Clear();
    }

    // Mail is not stored by the platform; a handed-over delivery is observed in Hangfire's storage,
    // where it waits because the Hangfire server is off in every test host.
    protected List<EnqueuedDelivery> GetEnqueuedDeliveries()
    {
        var monitoring = Factory.Services.GetRequiredService<JobStorage>().GetMonitoringApi();
        return monitoring.EnqueuedJobs("default", 0, int.MaxValue)
            .Select(job => job.Value.Job)
            .Where(job => job.Type == typeof(MailDeliveryService))
            .Select(job => new EnqueuedDelivery((Guid)job.Args[0], (string)job.Args[1], (string)job.Args[2]))
            .ToList();
    }
}

public sealed record EnqueuedDelivery(Guid RecipientId, string Subject, string Body);
