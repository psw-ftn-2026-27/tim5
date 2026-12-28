using System.Net;
using FluentAssertions;
using Host.Api;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Npgsql;
using Xunit;

namespace Host.Tests.Integration;

public class HealthCheckQueryTests : BaseIntegrationTest
{
    public HealthCheckQueryTests(HostApiFactory factory) : base(factory) { }

    [Fact]
    public async Task Anonymous_caller_sees_only_that_the_backend_is_healthy()
    {
        var client = Factory.CreateClient();

        var response = await client.GetAsync("/api/health");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        (await response.Content.ReadAsStringAsync()).Should().Be("Healthy");
    }

    // The host cannot start without its database, so the check is called directly, pointed at a
    // database that does not exist on the test server.
    [Fact]
    public async Task Backend_is_unhealthy_when_it_cannot_reach_the_database()
    {
        var connection = new NpgsqlConnectionStringBuilder(
            Factory.Services.GetRequiredService<IConfiguration>().GetConnectionString("Database"))
        {
            Database = "explorer-test-host-missing"
        };
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?> { ["ConnectionStrings:Database"] = connection.ConnectionString })
            .Build();
        var healthCheck = new DatabaseHealthCheck(configuration);

        var result = await healthCheck.CheckHealthAsync(new HealthCheckContext());

        result.Status.Should().Be(HealthStatus.Unhealthy);
    }
}
