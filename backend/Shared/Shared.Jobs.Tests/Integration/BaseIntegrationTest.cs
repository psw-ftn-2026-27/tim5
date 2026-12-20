using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Shared.Jobs.Contracts;
using Shared.Jobs.Infrastructure.Persistence;
using Shared.Jobs.Tests.Integration.Seeds;
using Shared.Tests;
using Xunit;

namespace Shared.Jobs.Tests.Integration;

public sealed class JobsApiFactory : ExplorerApiFactory
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        base.ConfigureWebHost(builder);
        builder.ConfigureTestServices(services =>
        {
            services.AddSingleton<RecordedJobCalls>();
            services.AddScoped<IJobHandler, RecordingJobHandler>();
        });
    }
}

[CollectionDefinition("Integration")]
public sealed class IntegrationCollection : ICollectionFixture<JobsApiFactory>;

[Collection("Integration")]
public abstract class BaseIntegrationTest
{
    protected static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() }
    };

    protected readonly JobsApiFactory Factory;

    protected BaseIntegrationTest(JobsApiFactory factory)
    {
        Factory = factory;
        Factory.Reseed<JobsDbContext>(JobsSeed.All);
        Factory.Services.GetRequiredService<RecordedJobCalls>().SubjectIds.Clear();
    }
}
